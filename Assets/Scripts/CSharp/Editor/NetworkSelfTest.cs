using System;
using System.IO;
using System.Text;
using Game.Proto;
using Google.Protobuf;
using UnityEditor;
using UnityEngine;

public static class NetworkSelfTest
{
    [MenuItem("Tools/Day9 网络协议与拆包自测")]
    public static void RunAllTests()
    {
        TestFragmentedStickyPackets();
        TestProtobufVsJsonSize();
    }


    private static void TestFragmentedStickyPackets()
    {
        // 1. 造 3 个不同协议包并封包
        var p1 = PacketBuffer.Pack((ushort)MsgId.C2SInteractReq,
            new C2S_InteractReq { EntityId = 1001, SeqId = 7 });

        var rsp = new S2C_InteractRsp
        {
            Code = ErrorCode.Ok, EntityId = 1001,
            NewState = 5, SeqId = 7
        };
        
        rsp.Rewards.Add(new ItemDelta {ItemId = 101, Delta = 100, NewCount = 100});

        var p2 = PacketBuffer.Pack((ushort)MsgId.S2CInteractRsp, rsp);

        var ntf = new S2C_BagUpdateNtf();
        
        ntf.Changes.Add(new ItemDelta{ItemId = 102, Delta = 1, NewCount = 5});

        var p3 = PacketBuffer.Pack((ushort)MsgId.S2CBagUpdateNtf, ntf);
        
        // 2. 拼成一整条连续字节流（模拟 3 个包完全粘在一起）

        byte[] stickyStream;

        using (var ms = new MemoryStream())
        {
            ms.Write(p1,0,p1.Length);
            ms.Write(p2,0,p2.Length);
            ms.Write(p3,0,p3.Length);
            stickyStream = ms.ToArray();
        }
        
        // 3. 故意切成 3/5/7/2/4/6 字节碎片喂给 PacketBuffer（测试极小初始容量 16B，顺便测压缩+扩容！）

        var buffer = new PacketBuffer(initialCapacity: 16);

        int[] chunkSizes = { 3, 5, 7, 2, 4, 6 };

        int offset = 0, chunkIdx = 0, unpackedCount = 0;

        while (offset < stickyStream.Length)
        {
            int len = Mathf.Min(chunkSizes[chunkIdx++ % chunkSizes.Length], stickyStream.Length - offset);
            buffer.Append(stickyStream, offset, len);
            offset += len;

            while (buffer.TryUnpack(out ushort msgId, out byte[] payload))
            {
                unpackedCount++;
                LogDecodedPacket(msgId, payload);
            }
            
            

        }
        
        Debug.Log($"[自测1结果] 总字节={stickyStream.Length}，分 {chunkIdx} 次碎片喂入，解出 {unpackedCount}/3 包，剩余未读={buffer.ReadableBytes}B");
        
    }


    private static void LogDecodedPacket(ushort msgId, byte[] payload)
    {
        switch ((MsgId)msgId)
        {
            case MsgId.C2SInteractReq:
                var req = C2S_InteractReq.Parser.ParseFrom(payload);
                Debug.Log($"[解包成功] MsgId={msgId} C2S_InteractReq: entity={req.EntityId}, seq={req.SeqId}");
                break;
            case MsgId.S2CInteractRsp:
                var rsp = S2C_InteractRsp.Parser.ParseFrom(payload);
                Debug.Log($"[解包成功] MsgId={msgId} S2C_InteractRsp: code={rsp.Code}, state={rsp.NewState}, reward={rsp.Rewards[0].ItemId} (+{rsp.Rewards[0].Delta})");
                break;
            case MsgId.S2CBagUpdateNtf:
                var ntf = S2C_BagUpdateNtf.Parser.ParseFrom(payload);
                Debug.Log($"[解包成功] MsgId={msgId} S2C_BagUpdateNtf: item={ntf.Changes[0].ItemId}, newCount={ntf.Changes[0].NewCount}");
                break;
        }
    }


    private static void TestProtobufVsJsonSize()
    {
        // 1. 构造 4 个场景交互物 + 50 件背包道具的全量快照

        var snapshot = new S2C_SyncSnapshotRsp
        {
            ServerTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };


        int[] entityIds = { 1001, 1002, 2001, 3001 };

        foreach (int id in entityIds)
        {
            snapshot.Entities.Add(new EntityStateInfo{ EntityId = id, State = 1, CdRemain = 0f});
        }

        for (int i = 1; i <= 50; i++)
        {
            snapshot.BagItems.Add(new ItemInfo {ItemId = 100 + i, Count = i * 10});
            
        }
        
        // 2. 分别序列化为 Protobuf 二进制 与 紧凑 UTF-8 JSON

        byte[] protoBytes = snapshot.ToByteArray();
        string jsonStr = JsonFormatter.Default.Format(snapshot);
        byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonStr);

        
        double reducePct = (1.0 - (double)protoBytes.Length / jsonBytes.Length) * 100.0;
        
        
        Debug.Log($"[自测2结果 · 50物品快照] Protobuf={protoBytes.Length}B vs 紧凑JSON={jsonBytes.Length}B，体积减少 {reducePct:F1}%");
        

    }
    
    
    
    
    
}