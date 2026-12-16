local Class = require("Core.Class")
local EventCenter = require("Core.EventCenter")
local ItemConfig = require("Config.ItemConfig")
local InteractableBase = require("Modules.Interact.InteractableBase")
local InteractState = InteractableBase.State
local UE = CS.UnityEngine

local TreasureChest = Class("TreasureChest", InteractableBase)

function TreasureChest:ApplyServerState(serverState, cdRemain)
    if serverState == InteractState.Completed then
        if self.proxy then
            self.proxy:SetVisualColor(0.4,0.4,0.4)
        end
        self:ChangeState(InteractState.Completed)
    else
        self:ChangeState(self.isPlayerInRange and InteractState.CanInteract or InteractState.Idle)
    end
    
end



return TreasureChest