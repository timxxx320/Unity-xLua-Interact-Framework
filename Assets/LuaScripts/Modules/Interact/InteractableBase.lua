local Class = require("Core.Class")
local UE = CS.UnityEngine

local InteractState =
{
    Idle = 1,
    CanInteract = 2,
    Interacting = 3,
    Cooldown = 4,
    Completed = 5,
}

local StateNames = {
    [1] = "Idle",
    [2] = "CanInteract",
    [3] = "Interacting",
    [4] = "Cooldown",
    [5] = "Completed",
}

local InteractableBase = Class("InteractableBase")

InteractableBase.State = InteractState

function InteractableBase:ctor(entityId, proxy, cfg)
    self.entityId = entityId
    self.proxy = proxy
    self.cfg = cfg
    self.state = InteractState.Idle
    self.isPlayerInRange = false
end 


function InteractableBase:ChangeState(newState)
    if self.state == newState then
        return
    end
    
    local oldName = StateNames[self.state] or tostring(self.state)
    local newName = StateNames[newState] or tostring(newState)
    self.state = newState
    
    UE.Debug.Log(string.format("[FSM] Entity %s: %s -> %s", tostring(self.entityId), oldName,newName))
    
end

function InteractableBase:OnPlayerEnter()
    self.isPlayerInRange = true
    if self.state == InteractState.Idle then
        self:ChangeState(InteractState.CanInteract)
    end
end

function InteractableBase:OnPlayerExit()
    self.isPlayerInRange = false
    if self.state == InteractState.CanInteract then
        self:ChangeState(InteractState.Idle)
    end
end

function InteractableBase:CanInteract()
    return self.state == InteractState.CanInteract
end

function InteractableBase:TryInteract()
    if not self:CanInteract() then
        return false
    end

    -- 切到 Interacting 锁住防连点，等服务端权威回包后再解锁
    self:ChangeState(InteractState.Interacting)
    return true
    
end

-- 子类重写：统一消费服务端权威状态（实时回包与断线重连快照共用）
function InteractableBase:ApplyServerState(serverState, cdRemain)
    if serverState == InteractState.Completed then
        self:ChangeState(InteractState.Completed)
    else
        self:ChangeState(self.isPlayerInRange and InteractState.CanInteract or InteractState.Idle)
    end
    
end





-- 给子类重写的虚方法
function InteractableBase:OnInteract()
    
end

function InteractableBase:OnUpdate(dt)
    
end




return InteractableBase



