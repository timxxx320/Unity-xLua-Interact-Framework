local InteractPromptUI = {}

function InteractPromptUI:Init(bridge)
    self.bridge = bridge
    self.canvasRect = bridge.hudCanvasRect
    self.promptRect = bridge.interactPromptRect
    self.promptText = bridge.interactPromptText
    self.promptObject = bridge.interactPromptRect.gameObject
    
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
    if not best then
        self.lastTargetId = nil
        self.targetTransform = nil
        self:Hide()
        return
    end
    
    local cfg = best.cfg
    if self.lastTargetId ~= best.entityId then
        self.bridge:SetPromptText(self.promptText, "[F] " .. cfg.promptText)
        self.targetTransform = best.proxy.transform
        self.lastTargetId = best.entityId
    end
    
    local projected = self.bridge:UpdateWorldPromptPos(self.targetTransform, cfg.offsetY, self.canvasRect, self.promptRect)

    if projected then
        self:Show()
    else
        self:Hide()
    end
    
end


return InteractPromptUI
