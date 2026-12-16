local Class = require("Core.Class")
local InteractableBase = require("Modules.Interact.InteractableBase")
local InteractState = InteractableBase.State
local UE = CS.UnityEngine

local MechanismSwitch = Class("MechanismSwitch", InteractableBase)

function MechanismSwitch:ctor(entityId, proxy)
    self.isOn = false
    if self.proxy then
        self.proxy:SetVisualColor(0.9,0.2,0.2)  --初始红色
    end
end


function MechanismSwitch:ApplyServerState(serverState, cdRemain)
    self.isOn = (serverState == InteractState.Completed) -- 服务端约定：5=开启/门升起, 1=关闭/门降下
    if self.proxy then
        if self.isOn then
            self.proxy:SetVisualColor(0.2, 0.9, 0.2)
            self.proxy:SetLinkedTargetOffsetY(3.0)
        else
            self.proxy:SetVisualColor(0.9, 0.2, 0.2)
            self.proxy:SetLinkedTargetOffsetY(0.0)
        end
    end
    -- 机关允许反复切换，同步完表现后解锁状态机
    self:ChangeState(self.isPlayerInRange and InteractState.CanInteract or InteractState.Idle)
end

return MechanismSwitch