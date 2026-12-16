using System;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Google.Protobuf;
using UnityEngine;

public readonly struct NetPacket
{
    public readonly ushort MsgId;
    public readonly byte[] Payload;

    public NetPacket(ushort msgId, byte[] payload)
    {
        MsgId = msgId;
        Payload = payload;
    }
}

public class NetworkClient : MonoBehaviour
{
    public static NetworkClient Instance { get; private set; }


    // 主线程回调事件
    public event Action<ushort, byte[]> OnPacketReceived;
    public event Action<string> OnDisconnected;
    
    private TcpClient _tcpClient;
    private NetworkStream _stream;
    private CancellationTokenSource _cts;
    private readonly PacketBuffer _packetBuffer = new PacketBuffer();
    private readonly ConcurrentQueue<NetPacket> _recvQueue = new ConcurrentQueue<NetPacket>();
    private readonly ConcurrentQueue<string> _disconnectQueue = new ConcurrentQueue<string>();
    private readonly object _sendLock = new object();
    
    public bool IsConnected => _tcpClient != null && _tcpClient.Connected;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }
    
    
    // Unity 主线程：每帧取出后台线程拆好的所有完整包，安全派发

    private void Update()
    {
        while (_recvQueue.TryDequeue(out NetPacket pkt))
        {
            OnPacketReceived?.Invoke(pkt.MsgId, pkt.Payload);
        }

        while (_disconnectQueue.TryDequeue(out string reason))
        {
            OnDisconnected?.Invoke(reason);
        }
    }


    public bool Connect(string host, int port)
    {
        Disconnect();

        _packetBuffer.Reset();

        while (_recvQueue.TryDequeue(out _))
        {
        }

        while (_disconnectQueue.TryDequeue(out _))
        {
        }

        try
        {
            _tcpClient = new TcpClient { NoDelay = true };
            _tcpClient.Connect(host, port);
            _stream = _tcpClient.GetStream();

            _cts = new CancellationTokenSource();

            var stream = _stream;
            var token = _cts.Token;

            Task.Run(() => ReceiveLoop(stream, token));
            
            
            Debug.Log($"[NetworkClient] 已连接服务器 {host}:{port}");
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"[NetworkClient] 连接失败: {ex.Message}");
            Disconnect();
            return false;
        }
        
    }
    
    // 后台接收循环（生产者）：阻塞读字节流 → 粘包/半包拆解 → 推入线程安全队列
    private void ReceiveLoop(NetworkStream stream, CancellationToken token)
    {
        byte[] tempBuf = new byte[4096];
        try
        {
            while (!token.IsCancellationRequested)
            {
                int bytesRead = stream.Read(tempBuf, 0, tempBuf.Length);

                if (bytesRead <= 0)
                {
                    if(!token.IsCancellationRequested)
                        _disconnectQueue.Enqueue("服务器主动关闭连接");

                    break;
                }
                
                _packetBuffer.Append(tempBuf,0, bytesRead);
                
                while(_packetBuffer.TryUnpack(out ushort msgId, out byte[] payload))
                {
                    _recvQueue.Enqueue(new NetPacket(msgId,payload));
                }
                
                
            }
            
        }
        catch (Exception ex)
        {
            if(!token.IsCancellationRequested)
                _disconnectQueue.Enqueue($"网络读取异常: {ex.Message}");
        }

    }
    
    // 封包并线程安全发送

    public void Send(ushort msgId, IMessage msg)
    {
        
        if (!IsConnected || _stream == null)
        {
            Debug.LogWarning($"[NetworkClient] 未连接服务器，发送失败 msgId={msgId}");
            return;
        }
        
        byte[] packet = PacketBuffer.Pack(msgId, msg);

        try
        {
            lock (_sendLock)
            {
                _stream?.Write(packet,0,packet.Length);
            }
            
        }
        catch (Exception ex)
        {
            Debug.LogError($"[NetworkClient] 发送异常: {ex.Message}");
            Disconnect();
        }
        
        
    }
    
    // 先按取消开关、再关连接，打断阻塞的 stream.Read，防止 Unity 停 Play 时后台线程泄漏
    public void Disconnect()
    {
        try {_cts?.Cancel();} catch{}
        
        try{_cts?.Dispose();} catch{}

        _cts = null;
        
        
        try{_stream?.Close();} catch{}

        _stream = null;
        
        try{_tcpClient?.Close();} catch{}
        _tcpClient = null;

    }
    
    private void OnApplicationQuit() => Disconnect();

    private void OnDestroy()
    {
        Disconnect();
        OnPacketReceived = null;
        OnDisconnected = null;
        if (Instance == this) Instance = null;
    }
    
    
    
}