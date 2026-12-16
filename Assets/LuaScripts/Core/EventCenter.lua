local EventCenter = {}

local listeners = {}


function EventCenter.AddListener(eventName, callback, target)
    local list = listeners[eventName]

    if list == nil then
        list = {}
        listeners[eventName] = list
    end

    for _,record in ipairs(list) do
        if record.callback == callback and record.target == target then
            return
        end
    end

    table.insert(list, {callback = callback, target = target})

    print(eventName,#list)

end



function EventCenter.Dispatch(eventName,...)
    local list = listeners[eventName]

    if list == nil then
        return
    end

    local snapshot = {}
    for i, record in ipairs(list) do
        snapshot[i] = record
    end

    for _, record in ipairs(snapshot) do
        if record.target ~= nil then
            record.callback(record.target,...)
        else
            record.callback(...)
        end

    end

    
end


function EventCenter.RemoveListener(eventName, callback, target)
    local list = listeners[eventName]

    if list == nil then
        return
    end

    for i, record in ipairs(list) do
        if record.callback == callback and record.target == target then
            table.remove(list,i)
            return
        end
    end
end


function EventCenter.RemoveAllByTarget(target)
    if target == nil then
        return
    end

    for _,list in pairs(listeners) do
        for i = #list, 1 , -1 do
            if list[i].target == target then
                table.remove(list,i)
            end
        end
    end

end


return EventCenter