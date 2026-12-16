local EventCenter = require("Core.EventCenter")
local InteractConfig = require("Config.InteractConfig")
local InteractPromptUI = require("Modules.Interact.InteractPromptUI")
local UE = CS.UnityEngine

local TYPE_CLASS_MAP = {
    Chest = require("Modules.Interact.TreasureChest"),
    Switch = require("Modules.Interact.MechanismSwitch"),
    Crystal = require("Modules.Interact.CollectCrystal"),
}

local InteractManager = {
    entities = {},
    inRangeIds = {},
    playerTransform = nil,
    seqId = 0,
}

function InteractManager:Init(playerTransform)
    self.playerTransform = playerTransform
    self.entities = {}
    self.inRangeIds = {}
    self.seqId = 0

    InteractPromptUI:Init(CS.LuaBridge.Instance)

    local count = CS.LuaBridge.GetInteractProxyCount()
    local created = 0
    for i = 0, count - 1 do
        local proxy = CS.LuaBridge.GetInteractProxyAt(i)

        if proxy then
            local entityId = proxy.entityId
            local cfg = InteractConfig[entityId]
            local cls = cfg and TYPE_CLASS_MAP[cfg.type]

            if not cfg then
                UE.Debug.LogWarning("[InteractManager] 找不到交互配置，entityId=" .. entityId)
            elseif not cls then
                UE.Debug.LogWarning("[InteractManager] 未注册的交互类型：" .. tostring(cfg.type)
                        .. "，entityId=" .. entityId)
            else
                self.entities[entityId] = cls.New(entityId, proxy, cfg)
                created = created + 1
            end

        end
    end

    EventCenter.AddListener("OnKeyPressed", self.OnKeyPressed, self)
    EventCenter.AddListener("OnInteractTrigger", self.OnInteractTrigger, self)

    UE.Debug.Log("[InteractManager] 初始化完成，已创建交互物数量 = " .. tostring(created))


end

function InteractManager:OnInteractTrigger(entityId, isEnter)
    local entity = self.entities[entityId]

    if not entity then
        return
    end

    if isEnter then
        self.inRangeIds[entityId] = true
        entity:OnPlayerEnter()
    else
        self.inRangeIds[entityId] = nil
        entity:OnPlayerExit()
    end

end

function InteractManager:GetBestTarget()
    local bestEntity = nil
    local minDistSqr = math.huge

    for entityId, _ in pairs(self.inRangeIds) do
        local entity = self.entities[entityId]
        if entity and entity:CanInteract() and self.playerTransform and entity.proxy then
            local distSqr = CS.LuaBridge.GetDistanceSqr(self.playerTransform, entity.proxy.transform)
            if distSqr < minDistSqr then
                minDistSqr = distSqr
                bestEntity = entity
            end
        end
    end

    return bestEntity

end

function InteractManager:OnKeyPressed(keyName)
    if keyName ~= "F" then
        return
    end

    local target = self:GetBestTarget()
    if target and target:TryInteract() then
        self.seqId = self.seqId + 1
        local net = CS.NetBridge.Instance
        if net then
            net:SendInteract(target.entityId, self.seqId)
        end
    elseif next(self.inRangeIds) ~= nil then
        UE.Debug.Log("[Interact] 目标已开启、请求中或冷却中，当前不可交互")
    end


end

function InteractManager:OnServerInteractRsp(code, entityId, newState, cdRemain)
    if code ~= 0 then
        UE.Debug.LogWarning(string.format("[InteractManager] 服务端权威拒绝: entityId=%d, errorCode=%d", entityId, code))
    end
    local entity = self.entities[entityId]
    if entity then
        entity:ApplyServerState(newState, cdRemain)
    end
end

function InteractManager:OnServerEntitySnapshot(entityId, state, cdRemain)
    local entity = self.entities[entityId]
    if entity then
        entity:ApplyServerState(state, cdRemain)
    end
end



function InteractManager:Update(dt)
    for _, entity in pairs(self.entities) do
        entity:OnUpdate(dt)
    end

    local best = self:GetBestTarget()
    InteractPromptUI:Update(best)
end

function InteractManager:Dispose()
    EventCenter.RemoveAllByTarget(self)
    self.entities = {}
    self.inRangeIds = {}
    self.playerTransform = nil
end

return InteractManager