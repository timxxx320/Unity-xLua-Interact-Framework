using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Game.Proto;
using Google.Protobuf;

namespace MockServer
{
    internal class EntityRecord
    {
        public int EntityId;
        public string Type;         // "Chest" / "Switch" / "Crystal"
        public string Name;
        public int State;           // 1=Idle(未开/关门), 4=Cooldown, 5=Completed(已开/开门)
        public float CooldownSec;
        public long CdEndUtcMs;
        public int RewardItemId;
        public int RewardCount;
    }

    internal static class Program
    {
        private const string Host = "127.0.0.1";
        private const int Port = 9000;

        // 权威内存表（跨重连持久保存，直到关闭 MockServer）
        private static readonly object StateLock = new object();
        private static readonly Dictionary<int, EntityRecord> Entities = new Dictionary<int, EntityRecord>
        {
            [1001] = new EntityRecord { EntityId = 1001, Type = "Chest",   Name = "神秘宝箱", State = 1, CooldownSec = 0f, RewardItemId = 101, RewardCount = 100 },
            [1002] = new EntityRecord { EntityId = 1002, Type = "Chest",   Name = "黄金宝箱", State = 1, CooldownSec = 0f, RewardItemId = 101, RewardCount = 500 },
            [2001] = new EntityRecord { EntityId = 2001, Type = "Switch",  Name = "古迹机关", State = 1, CooldownSec = 0f, RewardItemId = 0,   RewardCount = 0   },
            [3001] = new EntityRecord { EntityId = 3001, Type = "Crystal", Name = "灵能晶石", State = 1, CooldownSec = 5f, RewardItemId = 102, RewardCount = 1   },
        };
        private static readonly Dictionary<int, int> PlayerBag = new Dictionary<int, int>();

        private static long NowMs() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        private static async Task Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var listener = new TcpListener(IPAddress.Parse(Host), Port);
            listener.Start();
            Console.WriteLine($"MockServer listening on {Host}:{Port}");
            Console.WriteLine("按 Ctrl+C 退出服务器。保持运行状态下重启 Unity Play 可验证断线重连快照恢复。");

            int clientSeq = 0;
            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                client.NoDelay = true;
                int clientId = ++clientSeq;
                Console.WriteLine($"[Client #{clientId}] 已上线 ({client.Client.RemoteEndPoint})");
                _ = Task.Run(() => HandleClient(clientId, client));
            }
        }

        private static void HandleClient(int clientId, TcpClient client)
        {
            var packetBuffer = new PacketBuffer();
            var processedSeqIds = new HashSet<int>();
            byte[] tempBuf = new byte[4096];

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                {
                    while (true)
                    {
                        int bytesRead = stream.Read(tempBuf, 0, tempBuf.Length);
                        if (bytesRead <= 0) break;

                        packetBuffer.Append(tempBuf, 0, bytesRead);
                        while (packetBuffer.TryUnpack(out ushort msgId, out byte[] payload))
                        {
                            DispatchPacket(clientId, stream, (MsgId)msgId, payload, processedSeqIds);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Client #{clientId}] 连接异常结束: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"[Client #{clientId}] 已下线");
            }
        }

        private static void DispatchPacket(int clientId, NetworkStream stream, MsgId msgId, byte[] payload, HashSet<int> processedSeqIds)
        {
            switch (msgId)
            {
                case MsgId.C2SHeartbeatReq:
                    HandleHeartbeat(clientId, stream, C2S_HeartbeatReq.Parser.ParseFrom(payload));
                    break;
                case MsgId.C2SSyncSnapshotReq:
                    HandleSyncSnapshot(clientId, stream);
                    break;
                case MsgId.C2SInteractReq:
                    HandleInteract(clientId, stream, C2S_InteractReq.Parser.ParseFrom(payload), processedSeqIds);
                    break;
                case MsgId.C2SUseItemReq:
                    HandleUseItem(clientId, stream, C2S_UseItemReq.Parser.ParseFrom(payload));
                    break;
                default:
                    Console.WriteLine($"[Client #{clientId}] 未知消息号: {msgId}");
                    break;
            }
        }

        private static void HandleHeartbeat(int clientId, NetworkStream stream, C2S_HeartbeatReq req)
        {
            var rsp = new S2C_HeartbeatRsp
            {
                ClientTime = req.ClientTime,
                ServerTime = NowMs()
            };
            Send(stream, MsgId.S2CHeartbeatRsp, rsp);
            Console.WriteLine($"[Client #{clientId}] ♥ Heartbeat clientTime={req.ClientTime}");
        }

        private static void HandleSyncSnapshot(int clientId, NetworkStream stream)
        {
            var rsp = new S2C_SyncSnapshotRsp { ServerTime = NowMs() };
            long now = NowMs();

            lock (StateLock)
            {
                foreach (var entity in Entities.Values)
                {
                    int curState = entity.State;
                    float cdRemain = 0f;
                    if (entity.Type == "Crystal")
                    {
                        long remainMs = entity.CdEndUtcMs - now;
                        if (remainMs > 0)
                        {
                            curState = 4; // Cooldown
                            cdRemain = remainMs / 1000f;
                        }
                        else
                        {
                            curState = 1; // Idle
                            entity.State = 1;
                        }
                    }

                    rsp.Entities.Add(new EntityStateInfo
                    {
                        EntityId = entity.EntityId,
                        State = curState,
                        CdRemain = cdRemain
                    });
                }

                foreach (var kv in PlayerBag)
                {
                    if (kv.Value > 0)
                    {
                        rsp.BagItems.Add(new ItemInfo { ItemId = kv.Key, Count = kv.Value });
                    }
                }
            }

            Send(stream, MsgId.S2CSyncSnapshotRsp, rsp);
            Console.WriteLine($"[Client #{clientId}] 下发全量快照: entities={rsp.Entities.Count}, bagItems={rsp.BagItems.Count}");
        }

        private static void HandleInteract(int clientId, NetworkStream stream, C2S_InteractReq req, HashSet<int> processedSeqIds)
        {
            // 同连接内 seq_id 幂等防重（仅过滤 >0 的重复序号）
            if (req.SeqId > 0 && !processedSeqIds.Add(req.SeqId))
            {
                Console.WriteLine($"[Client #{clientId}] 忽略重复 seqId={req.SeqId} (entityId={req.EntityId})");
                return;
            }

            var rsp = new S2C_InteractRsp
            {
                EntityId = req.EntityId,
                SeqId = req.SeqId
            };
            S2C_BagUpdateNtf bagNtf = null;

            lock (StateLock)
            {
                if (!Entities.TryGetValue(req.EntityId, out var entity))
                {
                    rsp.Code = ErrorCode.ErrEntityNotFound;
                    Send(stream, MsgId.S2CInteractRsp, rsp);
                    Console.WriteLine($"[Client #{clientId}] 交互失败: 找不到实体 {req.EntityId}");
                    return;
                }

                long now = NowMs();

                if (entity.Type == "Chest")
                {
                    if (entity.State == 5)
                    {
                        rsp.Code = ErrorCode.ErrAlreadyOpened;
                        rsp.NewState = 5;
                        Send(stream, MsgId.S2CInteractRsp, rsp);
                        Console.WriteLine($"[Client #{clientId}] 拦截重复开箱: {entity.Name}({entity.EntityId}) -> ERR_ALREADY_OPENED");
                        return;
                    }

                    entity.State = 5; // Completed
                    rsp.Code = ErrorCode.Ok;
                    rsp.NewState = 5;
                    var delta = AddBagItemLocked(entity.RewardItemId, entity.RewardCount);
                    if (delta != null)
                    {
                        rsp.Rewards.Add(delta);
                        bagNtf = new S2C_BagUpdateNtf();
                        bagNtf.Changes.Add(delta);
                    }
                }
                else if (entity.Type == "Switch")
                {
                    entity.State = entity.State == 5 ? 1 : 5; // 5=开启/门升起, 1=关闭/门降下
                    rsp.Code = ErrorCode.Ok;
                    rsp.NewState = entity.State;
                }
                else if (entity.Type == "Crystal")
                {
                    long remainMs = entity.CdEndUtcMs - now;
                    if (remainMs > 0)
                    {
                        rsp.Code = ErrorCode.ErrInCooldown;
                        rsp.NewState = 4;
                        rsp.CdRemain = remainMs / 1000f;
                        Send(stream, MsgId.S2CInteractRsp, rsp);
                        Console.WriteLine($"[Client #{clientId}] 拦截冷却中采集: {entity.Name} 剩 {rsp.CdRemain:F1}s -> ERR_IN_COOLDOWN");
                        return;
                    }

                    entity.State = 4; // Cooldown
                    entity.CdEndUtcMs = now + (long)(entity.CooldownSec * 1000);
                    rsp.Code = ErrorCode.Ok;
                    rsp.NewState = 4;
                    rsp.CdRemain = entity.CooldownSec;
                    var delta = AddBagItemLocked(entity.RewardItemId, entity.RewardCount);
                    if (delta != null)
                    {
                        rsp.Rewards.Add(delta);
                        bagNtf = new S2C_BagUpdateNtf();
                        bagNtf.Changes.Add(delta);
                    }
                }
            }

            Send(stream, MsgId.S2CInteractRsp, rsp);
            if (bagNtf != null)
            {
                Send(stream, MsgId.S2CBagUpdateNtf, bagNtf);
            }

            Console.WriteLine($"[Client #{clientId}] 交互通过: entity={req.EntityId}, seq={req.SeqId}, newState={rsp.NewState}, cd={rsp.CdRemain:F1}s");
        }

        private static void HandleUseItem(int clientId, NetworkStream stream, C2S_UseItemReq req)
        {
            var rsp = new S2C_UseItemRsp();
            S2C_BagUpdateNtf bagNtf = null;

            lock (StateLock)
            {
                PlayerBag.TryGetValue(req.ItemId, out int curCount);
                if (req.Count <= 0 || curCount < req.Count)
                {
                    rsp.Code = ErrorCode.ErrItemNotEnough;
                    Send(stream, MsgId.S2CUseItemRsp, rsp);
                    Console.WriteLine($"[Client #{clientId}] 拦截道具不足: itemId={req.ItemId}, need={req.Count}, have={curCount} -> ERR_ITEM_NOT_ENOUGH");
                    return;
                }

                int newCount = curCount - req.Count;
                if (newCount <= 0) PlayerBag.Remove(req.ItemId);
                else PlayerBag[req.ItemId] = newCount;

                rsp.Code = ErrorCode.Ok;
                bagNtf = new S2C_BagUpdateNtf();
                bagNtf.Changes.Add(new ItemDelta
                {
                    ItemId = req.ItemId,
                    Delta = -req.Count,
                    NewCount = newCount
                });
            }

            Send(stream, MsgId.S2CUseItemRsp, rsp);
            Send(stream, MsgId.S2CBagUpdateNtf, bagNtf);
            Console.WriteLine($"[Client #{clientId}] 使用道具通过: itemId={req.ItemId}, count={req.Count}, remain={bagNtf.Changes[0].NewCount}");
        }

        private static ItemDelta AddBagItemLocked(int itemId, int delta)
        {
            if (itemId <= 0 || delta <= 0) return null;
            PlayerBag.TryGetValue(itemId, out int cur);
            int newCount = cur + delta;
            PlayerBag[itemId] = newCount;
            return new ItemDelta { ItemId = itemId, Delta = delta, NewCount = newCount };
        }

        private static void Send(NetworkStream stream, MsgId msgId, IMessage msg)
        {
            byte[] packet = PacketBuffer.Pack((ushort)msgId, msg);
            stream.Write(packet, 0, packet.Length);
        }
    }
}
