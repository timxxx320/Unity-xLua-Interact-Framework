using System;
using Google.Protobuf;

public class PacketBuffer
{
    public const int HeaderSize = 6;
    public const int MaxBodySize = 1024 * 1024;

    private byte[] _buffer;
    private int _readPos;
    private int _writePos;

    public int ReadableBytes => _writePos - _readPos;

    public PacketBuffer(int initialCapacity = 4096)
    {
        _buffer = new byte[initialCapacity];
    }
    
    // 封包：[4B 大端 bodyLen][2B 大端 msgId][body]
    public static byte[] Pack(ushort msgId, IMessage msg)
    {
        byte[] body = msg != null ? msg.ToByteArray() : Array.Empty<byte>();

        int bodyLen = body.Length;

        byte[] packet = new byte[HeaderSize + bodyLen];

        packet[0] = (byte)(bodyLen >> 24);
        packet[1] = (byte)(bodyLen >> 16);
        packet[2] = (byte)(bodyLen >> 8);
        packet[3] = (byte)(bodyLen);

        packet[4] = (byte)(msgId >> 8);
        packet[5] = (byte)(msgId);

        if (bodyLen > 0)
        {
            Buffer.BlockCopy(body,0,packet, HeaderSize,bodyLen);
            
        }

        return packet;
        
    }
    
    // 把 TCP 收到的字节追加进缓冲区（空间不足时：先压缩搬移，还不够再倍增扩容）
    public void Append(byte[] data, int offset, int count)
    {
        if (data == null || count <= 0) return;

        // 1. 尾部空位不够 → 先把未读数据搬回头部，回收 [0.._readPos) 废空间
        if (_buffer.Length - _writePos < count && _readPos > 0)
        {
            int readable = ReadableBytes;
            if (readable > 0)
            {
                Buffer.BlockCopy(_buffer, _readPos, _buffer, 0, readable);
            }

            _readPos = 0;
            _writePos = readable;
        }
        
        // 2. 压缩后依然放不下 → 倍增扩容
        if (_buffer.Length - _writePos < count)
        {
            int newCap = Math.Max(_buffer.Length * 2, _writePos + count);
            byte[] newBuf = new byte[newCap];

            int readable = ReadableBytes;
            
            if (ReadableBytes > 0)
            {
                Buffer.BlockCopy(_buffer,_readPos,newBuf,0,readable);
            }

            _readPos = 0;
            _writePos = readable;
            _buffer = newBuf;
        }
        
        
        Buffer.BlockCopy(data,offset,_buffer,_writePos,count);
        _writePos += count;
    }
    
    // 尝试拆出一个完整包；不够则返回 false 等待后续字节（外层 while 循环可处理粘包）
    public bool TryUnpack(out ushort msgId, out byte[] payload)
    {
        msgId = 0;
        payload = null;

        if (ReadableBytes < HeaderSize) return false;

        
        // 2. 偷看前 4 字节（大端）得到包体长度，并防恶意脏包
        int bodyLen = (_buffer[_readPos] << 24)
                      | (_buffer[_readPos + 1] << 16)
                      | (_buffer[_readPos + 2] << 8)
                      | _buffer[_readPos + 3];

        if (bodyLen < 0 || bodyLen > MaxBodySize)
        {
            throw new InvalidOperationException($"[PacketBuffer] 非法包体长度: {bodyLen}");
        }

        if (ReadableBytes < HeaderSize + bodyLen) return false;

        msgId = (ushort)((_buffer[_readPos + 4] << 8 | _buffer[_readPos + 5]));

        if (bodyLen > 0)
        {
            payload = new byte[bodyLen];
            Buffer.BlockCopy(_buffer, _readPos + HeaderSize, payload , 0 , bodyLen);
        }
        else
        {
            payload = Array.Empty<byte>();
        }


        _readPos += HeaderSize + bodyLen;

        if (_readPos == _writePos)
        {
            _readPos = 0;
            _writePos = 0;
        }

        return true;



    }

    public void Reset()
    {
        _readPos = 0;
        _writePos = 0;
    }
    
    



}