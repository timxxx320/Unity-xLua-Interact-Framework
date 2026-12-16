local Class = require("Core.Class")
local UIBase = require("Core.UI.UIBase")
local BagModel = require("Modules.Bag.BagModel")
local ItemConfig = require("Config.ItemConfig")
local RedDotManager = require("Core.RedDotManager")
local UE = CS.UnityEngine

local BagPanel = Class("BagPanel", UIBase)


function BagPanel:OnInit()
    self.btnClose = self.collector:GetButton("BtnClose")
    self.loopGrid = self.collector:GetLoopGridScrollRect("LoopGrid")
    self._itemList = {}
    self._cellCache = {}
end 


function BagPanel:OnOpen(args)
    self:BindClick(self.btnClose, self.CloseSelf)
    self:ListenEvent("OnBagDataChanged", self.RefreshList)
    
    self.loopGrid:Init(function(dataIndex, collector)
        self:OnRefreshCell(dataIndex,collector)
    end)
    
    self:RefreshList()
    RedDotManager:SetLeafValue("Main/Bag/NewItem", 0)
end 


function BagPanel:OnClose()
    if self.loopGrid and not self.loopGrid:Equals(nil) then
        self.loopGrid:Clear()
    end
    
    self._cellCache = {}
    self._itemList = {}
end 

function BagPanel:RefreshList()
    self._itemList = BagModel:GetItemList()
    self.loopGrid:SetTotalCount(#self._itemList)
end

function BagPanel:GetOrCreateCellCache(collector)
    local cache = self._cellCache[collector]
    
    if cache then return cache end
    
    cache = {
        imgIcon = collector:GetImage("ImgIcon"),
        txtCount = collector:GetText("TxtCount"),
        itemData = nil,
    }
    
    self._cellCache[collector] = cache
    
    local btnCell = collector:GetButton("BtnCell")
    self:BindClick(btnCell, function()
        if cache.itemData then
            self.uiManager:Open("ItemDetailPopup", "Popup", cache.itemData)
        end
    end)
    
    return cache
end


function BagPanel:OnRefreshCell(dataIndex, collector)
    local itemData = self._itemList[dataIndex]
    if not itemData then return end

    local cache = self:GetOrCreateCellCache(collector)
    cache.itemData = itemData

    local cfg = ItemConfig[itemData.itemId]
    if cfg and cache.imgIcon then
        CS.LuaBridge.SetImageSprite(cache.imgIcon, cfg.icon)
    end
    if cache.txtCount then
        cache.txtCount.text = tostring(itemData.count)
    end
end

return BagPanel