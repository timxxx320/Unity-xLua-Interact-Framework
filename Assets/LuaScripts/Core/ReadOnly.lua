local function ReadOnly(value)
    if type(value) ~= "table" then
        return value
    end
    
    local data = {}
    for key, child in pairs(value) do
        data[key] = ReadOnly(child)
    end
    
    return setmetatable({}, {
        __index = data,
        __newindex = function()
            error("Attempt to modify read-only config!" , 2)
        end
    })
    
end


return ReadOnly