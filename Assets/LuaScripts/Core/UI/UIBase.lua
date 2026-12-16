local Class = require("Core.Class")
local EventCenter = require("Core.EventCenter")

local UIBase = Class("UIBase")


function UIBase:ctor(panelName, gameObject, collector, uiManager)
    self.panelName = panelName;
    self.gameObject = gameObject;
    self.transform = gameObject and gameObject.transform or nil
    self.collector = collector
    self.uiManager = uiManager
    self._boundButtons = {}
end 


function UIBase:CloseSelf()
    if self.uiManager then
        self.uiManager:Close(self.panelName)
    end
end 


function UIBase:OnInit() end

function UIBase:OnOpen(args) end

function UIBase:OnClose() end

function UIBase:OnDestroy() end

function UIBase:BindClick(btn, func)
    if not btn or not func then return end
    btn.onClick:AddListener(function()
        func(self)
    end)
    table.insert(self._boundButtons, btn)
end


function UIBase:ListenEvent(eventName, func)
    if not eventName or not func then return end
    EventCenter.AddListener(eventName, func, self)
end

function UIBase:InternalClose()
    for _, btn in ipairs(self._boundButtons) do
        if btn  then
            btn.onClick:RemoveAllListeners()
        end
    end
    self._boundButtons = {}
    
    EventCenter.RemoveAllByTarget(self)
    
    self:OnClose()
end




return UIBase