local Class = require("Core.Class")
local UIBase = require("Core.UI.UIBase")
local BagModel = require("Modules.Bag.BagModel")
local ItemConfig = require("Config.ItemConfig")

local ItemDetailPopup = Class("ItemDetailPopup", UIBase)

function ItemDetailPopup:OnInit()
    self.imgIcon  = self.collector:GetImage("ImgIcon")
    self.txtName  = self.collector:GetText("TxtName")
    self.txtDesc  = self.collector:GetText("TxtDesc")
    self.txtCount = self.collector:GetText("TxtCount")
    self.btnUse   = self.collector:GetButton("BtnUse")
    self.btnClose = self.collector:GetButton("BtnClose")
end

function ItemDetailPopup:OnOpen(itemData)
    self.itemId = itemData and itemData.itemId or nil
    self:BindClick(self.btnClose, self.CloseSelf)
    self:BindClick(self.btnUse, self.OnClickUse)
    self:ListenEvent("OnBagDataChanged", self.RefreshView)
    self:RefreshView()
end


function ItemDetailPopup:RefreshView()
    local count = BagModel:GetItemCount(self.itemId)
    if count <= 0 then
        self:CloseSelf()
        return
    end

    local cfg = ItemConfig[self.itemId]
    if cfg then
        if self.imgIcon then CS.LuaBridge.SetImageSprite(self.imgIcon, cfg.icon) end
        if self.txtName then self.txtName.text = cfg.name end
        if self.txtDesc then self.txtDesc.text = cfg.desc end
    end
    if self.txtCount then
        self.txtCount.text = "数量: " .. tostring(count)
    end
end

function ItemDetailPopup:OnClickUse()
    local net = CS.NetBridge.Instance
    if self.itemId and net then
        net:SendUseItem(self.itemId, 1)
    end
end




return ItemDetailPopup