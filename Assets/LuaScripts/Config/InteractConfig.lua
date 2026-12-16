-- 由 InteractConfig.csv 自动生成，请修改 CSV 后重新导出。
local ReadOnly = require("Core.ReadOnly")

return ReadOnly({
    [1001] = {
        id = 1001,
        type = "Chest",
        name = "神秘宝箱",
        promptText = "开启神秘宝箱",
        offsetY = 1.6,
        cooldown = 0.0,
        rewardItemId = 101,
        rewardCount = 100,
    },
    [1002] = {
        id = 1002,
        type = "Chest",
        name = "黄金宝箱",
        promptText = "开启黄金宝箱",
        offsetY = 1.6,
        cooldown = 0.0,
        rewardItemId = 101,
        rewardCount = 500,
    },
    [2001] = {
        id = 2001,
        type = "Switch",
        name = "古迹机关",
        promptText = "拉动古迹机关",
        offsetY = 1.5,
        cooldown = 0.0,
        rewardItemId = 0,
        rewardCount = 0,
    },
    [3001] = {
        id = 3001,
        type = "Crystal",
        name = "灵能晶石",
        promptText = "采集灵能晶石",
        offsetY = 1.4,
        cooldown = 5.0,
        rewardItemId = 102,
        rewardCount = 1,
    },
})
