using System;
using Game.Proto;
using UnityEngine;

[RequireComponent(typeof(NetworkClient))]
public class NetBridge : MonoBehaviour
{
    public static NetBridge Instance { get; private set; }

    [SerializeField] private float heartbeatInterval = 5f;

    private NetworkClient _netClient;
    private float _heartbeatTimer;


    // C# -> Lua 回调委托（必须在 LuaEnv.Dispose 前全部置空！）
    private Action _onConnected;
    private Action<string> _onDisconnected;
    private Action<int, int, int, float> _onInteractRsp; // errorCode, entityId, newState, cdRemain
    private Action<int, int, int> _onBagUpdateNtf; // itemId, newCount, delta
    private Action<int, int, float> _onEntitySnapshot; // entityId, state, cdRemain
    private Action<int, int> _onBagSnapshot; // itemId, count

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        _netClient = GetComponent<NetworkClient>();
        _netClient.OnPacketReceived += HandlePacket;
        _netClient.OnDisconnected += HandleDisconnected;
    }

    private void Update()
    {
        if (_netClient == null || !_netClient.IsConnected) return;

        _heartbeatTimer += Time.unscaledDeltaTime;

        if (_heartbeatTimer >= heartbeatInterval)
        {
            _heartbeatTimer = 0f;
            SendHeartbeat();
        }
    }

    // ==================== 上行发包（Lua -> C# -> Server） ====================

    public bool Connect(string host, int port)
    {
        _heartbeatTimer = 0f;
        bool ok = _netClient.Connect(host, port);
        if (ok)
        {
            _onConnected?.Invoke();
        }

        return ok;
    }

    public void Disconnect() => _netClient.Disconnect();

    public void SendHeartbeat()
    {
        var req = new C2S_HeartbeatReq
        {
            ClientTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };
        _netClient.Send((ushort)MsgId.C2SHeartbeatReq, req);
    }

    public void SendSyncSnapshot()
    {
        _netClient.Send((ushort)MsgId.C2SSyncSnapshotReq, new C2S_SyncSnapshotReq());
    }

    public void SendInteract(int entityId, int seqId)
    {
        var req = new C2S_InteractReq { EntityId = entityId, SeqId = seqId };
        _netClient.Send((ushort)MsgId.C2SInteractReq, req);
    }

    public void SendUseItem(int itemId, int count)
    {
        var req = new C2S_UseItemReq { ItemId = itemId, Count = count };
        _netClient.Send((ushort)MsgId.C2SUseItemReq, req);
    }


    // ==================== Lua 回调注册与清理 ====================

    public void BindOnConnected(Action cb) => _onConnected = cb;
    public void BindOnDisconnected(Action<string> cb) => _onDisconnected = cb;
    public void BindOnInteractRsp(Action<int, int, int, float> cb) => _onInteractRsp = cb;
    public void BindOnBagUpdateNtf(Action<int, int, int> cb) => _onBagUpdateNtf = cb;
    public void BindOnEntitySnapshot(Action<int, int, float> cb) => _onEntitySnapshot = cb;
    public void BindOnBagSnapshot(Action<int, int> cb) => _onBagSnapshot = cb;

    public void ClearCallbacks()
    {
        _onConnected = null;
        _onDisconnected = null;
        _onInteractRsp = null;
        _onBagUpdateNtf = null;
        _onEntitySnapshot = null;
        _onBagSnapshot = null;
    }


    private void OnDestroy()
    {
        if (_netClient != null)
        {
            _netClient.OnPacketReceived -= HandlePacket;
            _netClient.OnDisconnected -= HandleDisconnected;
        }

        ClearCallbacks();
        if (Instance == this) Instance = null;
    }


    // ==================== 下行解包路由（Server -> C# -> Lua） ====================

    private void HandleDisconnected(string reason)
    {
        Debug.LogWarning($"[NetBridge] 网络已断开: {reason}");
        _onDisconnected?.Invoke(reason);
    }

    private void HandlePacket(ushort msgId, byte[] payload)
    {
        switch ((MsgId)msgId)
        {
            case MsgId.S2CHeartbeatRsp:
            {
                var rsp = S2C_HeartbeatRsp.Parser.ParseFrom(payload);
                long rtt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - rsp.ClientTime;
                Debug.Log($"[NetBridge] ♥ Heartbeat RTT = {rtt} ms (serverTime={rsp.ServerTime})");
                break;
            }
            case MsgId.S2CSyncSnapshotRsp:
            {
                var rsp = S2C_SyncSnapshotRsp.Parser.ParseFrom(payload);
                Debug.Log($"[NetBridge] 收到全量快照: entities={rsp.Entities.Count}, bagItems={rsp.BagItems.Count}");
                foreach (var e in rsp.Entities)
                {
                    _onEntitySnapshot?.Invoke(e.EntityId, e.State, e.CdRemain);
                }

                foreach (var item in rsp.BagItems)
                {
                    _onBagSnapshot?.Invoke(item.ItemId, item.Count);
                }

                break;
            }
            case MsgId.S2CInteractRsp:
            {
                var rsp = S2C_InteractRsp.Parser.ParseFrom(payload);
                _onInteractRsp?.Invoke((int)rsp.Code, rsp.EntityId, rsp.NewState, rsp.CdRemain);
                break;
            }

            case MsgId.S2CUseItemRsp:
            {
                var rsp = S2C_UseItemRsp.Parser.ParseFrom(payload);
                if (rsp.Code != ErrorCode.Ok)
                    Debug.LogWarning($"[NetBridge] 使用道具被服务端拒绝: {rsp.Code}");
                break;
            }
            case MsgId.S2CBagUpdateNtf:
            {
                var ntf = S2C_BagUpdateNtf.Parser.ParseFrom(payload);
                foreach (var ch in ntf.Changes)
                    _onBagUpdateNtf?.Invoke(ch.ItemId, ch.NewCount, ch.Delta);
                break;
            }
        }
    }
}