local EventCenter = require("Core.EventCenter")
local ItemConfig = require("Config.ItemConfig")
local RedDotManager = require("Core.RedDotManager")
local UE = CS.UnityEngine


local BagModel =
{
    items = {},   --[itemId] = {itemId = id, count = cnt}
    testItems = {},
}

function BagModel:Init()
    self.items = {}
    self.testItems = {}
    EventCenter.AddListener("OnItemGained", self.OnItemGained, self)
end 


function BagModel:Dispose()
    EventCenter.RemoveAllByTarget(self)
    self.items = {}
    self.testItems = {}
end 


function BagModel:OnItemGained(entityId, itemId, count)
    self:AddItem(itemId, count)
end 

function BagModel:AddItem(itemId, count)
    if not itemId or not count or count <= 0 then return end
    
    local entry = self.items[itemId]

    if entry then
        entry.count = entry.count + count
    else
        self.items[itemId] = {itemId = itemId, count = count}
    end
    
    local cfg = ItemConfig[itemId]
    
    local name = cfg and cfg.name or tostring(itemId)
    
    UE.Debug.Log(string.format("[BagModel] 道具入包: %s x%d (当前总数: %d)",
    name, count, self.items[itemId].count))
    
    EventCenter.Dispatch("OnBagDataChanged")
    
    RedDotManager:AddLeafValue("Main/Bag/NewItem", 1)
end 


function BagModel:GetItemCount(itemId)
    local entry = self.items[itemId]
    return entry and entry.count or 0
end

function BagModel:UseItem(itemId, count)
    count = count or 1
    
    local entry = self.items[itemId]

    if not entry or count <= 0 or entry.count < count then
        return false
    end
    
    entry.count = entry.count - count

    if entry.count <= 0 then
        self.items[itemId] = nil
    end
    
    UE.Debug.Log(string.format("[BagModel] 使用道具: itemId=%d x%d", itemId, count))
    EventCenter.Dispatch("OnBagDataChanged")
    return true
    
end


function BagModel:GetItemList()
    local list = {}

    for _, entry in pairs(self.items) do
        table.insert(list, entry)
    end
    
    table.sort(list, function(a,b) 
        return a.itemId < b.itemId
    end)

    for _, entry in ipairs(self.testItems) do
        table.insert(list,entry)
    end
    
    return list
    
end

function BagModel:AddTestItems(count)
    self.testItems = {}
    local sampleIds = { 101, 102, 103, 104, 105, 106, 107 }
    for i = 1, (count or 500) do
        local id = sampleIds[((i - 1) % #sampleIds) + 1]
        table.insert(self.testItems, { itemId = id, count = i })
    end
    EventCenter.Dispatch("OnBagDataChanged")
end

-- 重连/登录拉全量快照前清空本地旧缓存
function BagModel:ClearItems()
    self.items = {}
    EventCenter.Dispatch("OnBagDataChanged")
end

-- 消费服务端全量背包快照（静默恢复，不触发新道具红点）
function BagModel:OnServerBagSnapshot(itemId, count)
    if not itemId or count <= 0 then return end
    self.items[itemId] = { itemId = itemId, count = count }
    EventCenter.Dispatch("OnBagDataChanged")
end

-- 消费服务端增量推送 S2C_BagUpdateNtf（权威最终值覆盖，仅 delta > 0 亮红点）
function BagModel:OnServerBagUpdate(itemId, newCount, delta)
    if newCount <= 0 then
        self.items[itemId] = nil
    else
        self.items[itemId] = { itemId = itemId, count = newCount }
    end

    local cfg = ItemConfig[itemId]
    local name = cfg and cfg.name or tostring(itemId)
    UE.Debug.Log(string.format("[BagModel] 服务端同步道具: %s (delta=%+d, 最新总数=%d)", name, delta, newCount))

    EventCenter.Dispatch("OnBagDataChanged")
    if delta > 0 then
        RedDotManager:AddLeafValue("Main/Bag/NewItem", 1)
    end
end





return BagModel