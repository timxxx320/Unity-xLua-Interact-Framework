local Class = require("Core.Class")
local EventCenter = require("Core.EventCenter")
local ItemConfig = require("Config.ItemConfig")
local InteractableBase = require("Modules.Interact.InteractableBase")
local InteractState = InteractableBase.State
local UE = CS.UnityEngine

local CollectCrystal = Class("CollectCrystal", InteractableBase)

function CollectCrystal:ctor(entityId, proxy)
    self.cdTimer = 0
end

function CollectCrystal:ApplyServerState(serverState, cdRemain)
    if serverState == InteractState.Cooldown and cdRemain > 0 then
        self.cdTimer = cdRemain
        if self.proxy then
            self.proxy:SetVisualActive(false)
        end
        self:ChangeState(InteractState.Cooldown)
    else
        self.cdTimer = 0
        if self.proxy then
            self.proxy:SetVisualActive(true)
        end
        self:ChangeState(self.isPlayerInRange and InteractState.CanInteract or InteractState.Idle)
    end
end 


function CollectCrystal:OnUpdate(dt)
    if self.state ~= InteractState.Cooldown then
        return
    end
    
    self.cdTimer = self.cdTimer - dt
    if self.cdTimer <= 0 then
        self.cdTimer = 0
        if self.proxy then
            self.proxy:SetVisualActive(true)
        end

        if self.isPlayerInRange then
            self:ChangeState(InteractState.CanInteract)
        else
            self:ChangeState(InteractState.Idle)
        end
        
    end
    
end 

return CollectCrystal
