-- 由 ItemConfig.csv 自动生成，请修改 CSV 后重新导出。
local ReadOnly = require("Core.ReadOnly")

return ReadOnly({
    [101] = {
        id = 101,
        name = "金币",
        desc = "通用货币",
        icon = "icon_gold",
        maxStack = 9999,
    },
    [102] = {
        id = 102,
        name = "灵石",
        desc = "蕴含能量的晶石",
        icon = "icon_crystal",
        maxStack = 99,
    },
    [103] = {
        id = 103,
        name = "生命药水",
        desc = "恢复少量生命值",
        icon = "icon_hp_potion",
        maxStack = 20,
    },
    [104] = {
        id = 104,
        name = "魔法药水",
        desc = "恢复少量魔法值",
        icon = "icon_mp_potion",
        maxStack = 20,
    },
    [105] = {
        id = 105,
        name = "铁矿石",
        desc = "用于装备锻造的材料",
        icon = "icon_iron",
        maxStack = 99,
    },
    [106] = {
        id = 106,
        name = "旅行背包",
        desc = "冒险者使用的背包",
        icon = "icon_bag",
        maxStack = 1,
    },
    [107] = {
        id = 107,
        name = "布甲",
        desc = "基础防御装备",
        icon = "icon_armor",
        maxStack = 1,
    },
})
