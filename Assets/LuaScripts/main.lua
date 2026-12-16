local EventCenter = require("Core.EventCenter")
local InteractManager = require("Modules.Interact.InteractManager")
local UIManager = require("Core.UI.UIManager")
local BagModel = require("Modules.Bag.BagModel")
local RedDotManager = require("Core.RedDotManager")
local UE = CS.UnityEngine

local ItemConfig = require("Config.ItemConfig")
local InteractConfig = require("Config.InteractConfig")
local chest = InteractConfig[1002]
local item = ItemConfig[chest.rewardItemId]
UE.Debug.Log(string.format("[配置测试] %s → %s x%d", chest.name, item.name, chest.rewardCount))

local chestConfig = InteractConfig[1001]

local ok, err = pcall(function() 
    chestConfig.cooldown = 1
end)

UE.Debug.Log("写入成功了吗？" .. tostring(ok))
UE.Debug.Log("错误信息：" .. tostring(err))
UE.Debug.Log("写入后的 cooldown = " .. tostring(chestConfig.cooldown))

local function logKeyPressed(keyName)
    UE.Debug.Log("[Input] OnKeyPressed: " .. keyName)
    if keyName == "B" then
        if UIManager:IsOpen("BagPanel") then
            UIManager:Close("BagPanel")
        else
            UIManager:Open("BagPanel", "Normal")
        end
    elseif keyName == "Escape" then
        UIManager:CloseTop()
    end
end

local function onItemGained(entityId, itemId, count)
    local itemName = ItemConfig[itemId].name
    UE.Debug.Log(string.format("[奖励监听] 来源=%d，道具ID=%d，获得%s x%d",
            entityId, itemId, itemName, count))
end

function OnCSharpInput(keyName)  
    EventCenter.Dispatch("OnKeyPressed",keyName)
end

function OnInteractTrigger(entityId, isEnter)
    EventCenter.Dispatch("OnInteractTrigger", entityId, isEnter)
end

--  C#按下按键--->Invoke--->lua函数--->派发事件--->执行订阅函数
--  OnTriggerEnter--->Invoke--->lua函数--->派发事件--->

EventCenter.AddListener("OnKeyPressed",logKeyPressed)
EventCenter.AddListener("OnItemGained", onItemGained)

local playerGo = UE.GameObject.FindWithTag("Player")
local playerTransform = playerGo and playerGo.transform or nil
InteractManager:Init(playerTransform)
UIManager:Init()
UIManager:RegisterPanel("BagPanel", "UI/BagPanel", "Modules.Bag.BagPanel")
UIManager:RegisterPanel("ItemDetailPopup", "UI/ItemDetailPopup", "Modules.Bag.ItemDetailPopup")
BagModel:Init()
-- BagModel:AddTestItems(500)
local bagRedDot = CS.LuaBridge.Instance and CS.LuaBridge.Instance.bagRedDotObj or nil
if bagRedDot then
    RedDotManager:Bind("Main/Bag", function(val)
        if bagRedDot and not bagRedDot:Equals(nil) then
            bagRedDot:SetActive(val > 0)
        end
    end)
end

local net = CS.NetBridge.Instance
if net then
    net:BindOnConnected(function()
        UE.Debug.Log("[Lua] 已连接服务器，拉取全量快照 + 首次心跳")
        BagModel:ClearItems()
        net:SendHeartbeat()
        net:SendSyncSnapshot()
    end)
    net:BindOnDisconnected(function(reason)
        UE.Debug.LogWarning("[Lua] 与服务器断开: " .. tostring(reason))
    end)
    net:BindOnInteractRsp(function(code, entityId, newState, cdRemain)
        InteractManager:OnServerInteractRsp(code, entityId, newState, cdRemain)
    end)
    net:BindOnEntitySnapshot(function(entityId, state, cdRemain)
        InteractManager:OnServerEntitySnapshot(entityId, state, cdRemain)
    end)
    net:BindOnBagUpdateNtf(function(itemId, newCount, delta)
        BagModel:OnServerBagUpdate(itemId, newCount, delta)
    end)
    net:BindOnBagSnapshot(function(itemId, count)
        BagModel:OnServerBagSnapshot(itemId, count)
    end)
    net:Connect("127.0.0.1", 9000)
end


function OnLuaUpdate(dt)
    InteractManager:Update(dt)
end

function OnLuaDestroy()
    if net and not net:Equals(nil) then
        net:ClearCallbacks()
        net:Disconnect()
    end
    EventCenter.RemoveListener("OnKeyPressed", logKeyPressed)
    EventCenter.RemoveListener("OnItemGained",onItemGained)
    InteractManager:Dispose()
    UIManager:CloseAll()
    BagModel:Dispose()
    RedDotManager:Reset()
    UE.Debug.Log("Lua 已完成退出清理")
end


