local UE = CS.UnityEngine

local UIManager =
{
    layers = {},
    panelConfigs = {},
    openStack = {},
}

function UIManager:Init()
    local bridge = CS.LuaBridge.Instance

    if not bridge then
        UE.Debug.LogError("[UIManager] LuaBridge.Instance 为空！")
        return
    end
    
    self.layers = {
        Normal = bridge.uiNormalLayer,
        Popup = bridge.uiPopupLayer,
        Tips = bridge.uiTipsLayer,
    }
    
    self.openStack = {}
    
end 


function UIManager:RegisterPanel(panelName, resPath, classPath)
    self.panelConfigs[panelName] = {
        resPath = resPath,
        classPath = classPath,
    }
end 

function UIManager:IsOpen(panelName)
    for _, panel in ipairs(self.openStack) do
        if panel.panelName == panelName then
            return true
        end
    end
    return false
end

function UIManager:Open(panelName, layerName, args)
    local cfg = self.panelConfigs[panelName]
    local parent = self.layers[layerName or "Normal"]
    if not cfg or not parent then
        UE.Debug.LogError("[UIManager] 打开失败，未注册界面或层无效: " .. tostring(panelName))
        return nil
    end

    if self:IsOpen(panelName) then
        self:Close(panelName)
    end
    
    local go = CS.LuaBridge.InstantiateUI(cfg.resPath, parent)
    if not go then return nil end
    
    local collector = go:GetComponent(typeof(CS.UIReferenceCollector))
    local cls = require(cfg.classPath)
    local panel = cls.New(panelName, go, collector, self)
    
    table.insert(self.openStack, panel)
    panel:OnInit()
    panel:OnOpen(args)
    CS.LuaBridge.SetCursorMode(true)
    return panel
    
end

function UIManager:Close(panelName)
    for i = #self.openStack, 1 , -1 do
        local panel = self.openStack[i]
        if panel.panelName == panelName then
            table.remove(self.openStack, i)
            panel:InternalClose()
            panel:OnDestroy()

            if panel.gameObject and not panel.gameObject:Equals(nil) then
                UE.GameObject.Destroy(panel.gameObject)
            end
            break;
        end
    end

    if #self.openStack == 0 then
        CS.LuaBridge.SetCursorMode(false)
    end
    
end


function UIManager:CloseTop()
    local top = self.openStack[#self.openStack]
    if top then
        self:Close(top.panelName)
    end
end

function UIManager:CloseAll()
    while #self.openStack > 0 do
        self:CloseTop()
    end
end



return UIManager