# Unity xLua 客户端基础框架与联机交互系统

> **实机演示视频（B 站，64s）**：[点击观看演示视频](https://www.bilibili.com/video/BV1Y2m1zsEfZ/)

基于 **Unity + xLua + Protobuf** 实现的轻量化客户端业务框架 Demo，涵盖 Lua 面向对象基础、数据驱动场景交互物、UGUI 通用组件与优化、TCP 粘包/拆包及本地模拟服务端联机闭环。

## 目录结构

```text
├── Assets/
│   ├── LuaScripts/
│   │   ├── Core/                  # Class.lua、EventCenter.lua、ReadOnly.lua、RedDotManager.lua、UI(UIBase/UIManager)
│   │   ├── Config/                # CSV 工具导出的只读 Lua 配置表（InteractConfig / ItemConfig）
│   │   ├── Modules/
│   │   │   ├── Interact/          # InteractManager、InteractableBase(FSM)、宝箱/联动机关/冷却晶石、世界坐标气泡
│   │   │   └── Bag/               # BagModel(MVC)、BagPanel、ItemDetailPopup
│   │   └── main.lua               # Lua 总入口与生命周期管理
│   └── Scripts/CSharp/
│       ├── Core/                  # GameMain.cs（单例 LuaEnv、CustomLoader、Tick、安全 Dispose）
│       ├── Bridge/                # LuaBridge.cs、InteractTriggerProxy.cs、LuaBridgeBenchmark.cs
│       ├── UI/                    # UIReferenceCollector.cs、LoopGridScrollRect.cs
│       ├── Network/               # PacketBuffer.cs、NetworkClient.cs、NetBridge.cs、Proto/GameProtocol.cs
│       └── Editor/                # XLuaConfig.cs、ProjectToolsWindow.cs（CSV 校验导 Lua 表）
├── Protocols/                     # GameProtocol.proto 协议定义
└── MockServer/                    # 本地 C# TCP 模拟服务端（权威状态校验、心跳、快照同步）
```

## 核心模块

1. **Lua 基础框架与跨语言优化**
   - 基于元表（`__index` / `__newindex`）手写单继承 `Class`、只读配置表与事件总线；
   - `GameMain` 管理单例 `LuaEnv`、热更目录优先的 `CustomLoader`、周期 `Tick()` 与退出前安全释放；
   - 通过 `[LuaCallCSharp]` 静态 Wrap 与拆分基础值类型参数，减少跨语言反射与装箱 GC。
2. **数据驱动交互物与世界坐标提示**
   - C# 侧仅负责触发代理与屏幕投影（含背面剔除与距离平方选优）；
   - Lua 侧以 5 状态 FSM 派生宝箱、联动机关与冷却采集物，支持表驱动扩展与多目标世界跟随气泡。
3. **UGUI 模块与性能优化**
   - Lua 侧 MVC 界面栈管理与序列化控件引用绑定（关闭自动解绑按钮与事件防泄漏）；
   - C# 底层对象池无限循环网格列表（`LoopGridScrollRect`）+ Lua 前缀树事件驱动红点；
   - 结合 `SpriteAtlas` 图集合批、`RectMask2D` 与动静 Canvas 拆分降低渲染与重建开销。
4. **基础通讯协议与导表工具**
   - 定义模块化 Protobuf 协议（Req/Rsp/Ntf 与统一错误码）；
   - 手写「4B 大端包长 + 2B 大端消息 ID + Protobuf 包体」TCP 粘包/拆包缓冲区与 `ConcurrentQueue` 主线程派发；
   - 联调 `MockServer` 跑通防连点请求锁、服务端权威校验、心跳及重连全量快照恢复；
   - 简易 Unity Editor 工具支持 CSV 配置校验并自动导出 Lua 表。

## 实测数据（Unity Profiler / Frame Debugger）

| 测试项 | 优化前 | 优化后 | 改善效果 |
| :--- | :--- | :--- | :--- |
| 500 物品背包格子节点数 | 500 | 35 | -93.0% |
| 纯 UI DrawCall（Canvas.RenderOverlays） | 14 | 6 | -57.1% |
| 滑动期 UI 重建耗时（SendWillRenderCanvases） | 2.93 ms | 0.19 ms（单帧 0 GC） | -93.5% |
| 1000 次/帧跨语言位置更新（GC / 耗时） | 85.9 KB / 5.40 ms | 0 B / 0.25 ms | 0 GC / -95.4% |
| 50 道具 + 4 交互物状态快照包体（JSON vs Protobuf） | 1842 B | 396 B | -78.5% |

## 运行方式

1. 启动本地模拟服务端：在 `MockServer/` 目录执行 `dotnet run`（默认监听 `127.0.0.1:9000`）。
2. 使用 Unity 打开本工程并运行主场景，按 `F` 交互、按 `B` 打开/关闭背包、`ESC` 关闭顶层弹窗。
