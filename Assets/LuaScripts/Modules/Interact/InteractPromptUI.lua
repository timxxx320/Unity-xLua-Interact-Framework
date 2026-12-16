local InteractPromptUI = {}

-- 偏移以配置值为基准，避开机关灯和晶石顶端，只影响气泡位置。
local extraHeight = { Chest = 0.18, Switch = 0.4, Crystal = 0.6 }

-- 冷却中的晶石不是可交互目标。只读当前范围，兼容重连时已在冷却的晶石。
local function coolingCrystal(manager)
    if not manager then return end
    for id in pairs(manager.inRangeIds) do
        local entity = manager.entities[id]
        if entity and (entity.cdTimer or 0) > 0 then
            return entity
        end
    end
end

function InteractPromptUI:Init(bridge)
    self.bridge = bridge
    self.canvasRect = bridge.hudCanvasRect
    self.promptRect = bridge.interactPromptRect
    self.promptText = bridge.interactPromptText
    self.promptObject = self.promptRect.gameObject
    local key = self.promptRect:Find("Key")
    self.keyText = key and key.gameObject:GetComponent(typeof(CS.UnityEngine.UI.Text))

    -- 管理器先加载 UI，再调用 Init。此时读取已加载的实例，避免相互 require。
    self.manager = package.loaded["Modules.Interact.InteractManager"]
    self.lastSeconds = nil
    self.lastTargetId = nil
    self.targetTransform = nil
    self.isVisible = self.promptObject.activeSelf
    self:Hide()
end 

function InteractPromptUI:Show()
    if self.isVisible then return end
    
    self.promptObject:SetActive(true)
    self.isVisible = true
end

function InteractPromptUI:Hide()
    if not self.isVisible then return end

    self.promptObject:SetActive(false)
    self.isVisible = false
end


function InteractPromptUI:Update(best)
    local target = best or coolingCrystal(self.manager)
    if not target then
        self.lastTargetId = nil
        self.targetTransform = nil
        self:Hide()
        return
    end

    local cfg = target.cfg
    local seconds = not best and math.ceil(target.cdTimer) or nil
    if self.lastTargetId ~= target.entityId or self.lastSeconds ~= seconds then
        local label = seconds and "晶石冷却中" or cfg.promptText
        local key = seconds and (seconds .. "s") or "F"
        if self.keyText then
            self.bridge:SetPromptText(self.keyText, key)
        else
            label = seconds and (label .. " " .. key) or ("[F] " .. label)
        end
        self.bridge:SetPromptText(self.promptText, label)
        self.targetTransform = target.proxy.transform
        self.lastTargetId = target.entityId
        self.lastSeconds = seconds
    end

    local offset = cfg.offsetY + (extraHeight[cfg.type] or 0)
    local projected = self.bridge:UpdateWorldPromptPos(self.targetTransform, offset, self.canvasRect, self.promptRect)

    if projected then
        self:Show()
    else
        self:Hide()
    end
    
end


return InteractPromptUI
