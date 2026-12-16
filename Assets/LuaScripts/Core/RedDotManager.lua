local RedDotManager =
{
    _nodes = {}, --[path] = {path, value, parent, children, listeners}
}

local function CreateNode(path, parent)
    return
    {
        path = path,
        value = 0,
        parent = parent,
        children = {},
        listeners = {},
    }
end

function RedDotManager:GetOrCreateNode(path)
    
    if self._nodes[path] then return self._nodes[path] end
    
    local parent = nil
    local curPath = ""
    for seg in string.gmatch(path, "[^/]+") do
        curPath = (curPath == "") and seg or (curPath .. "/" .. seg)
        local node = self._nodes[curPath]
        if not node then
            node = CreateNode(curPath, parent)
            self._nodes[curPath] = node
            if parent then parent.children[seg] = node end
        end
        parent = node
    end
    return parent
end

local function NotifyNode(node)
    for _, listener in ipairs(node.listeners) do
        if listener.target then
            listener.callback(listener.target, node.value)
        else
            listener.callback(node.value)
        end
    end
end

function RedDotManager:SetLeafValue(path, newVal)
    newVal = math.max(0, newVal or 0)
    local node = self:GetOrCreateNode(path)
    local diff = newVal - node.value
    if diff == 0 then return end
    
    local cur = node

    while cur do
        cur.value = cur.value + diff
        NotifyNode(cur)
        cur = cur.parent
    end
end

function RedDotManager:AddLeafValue(path, delta)
    local node = self:GetOrCreateNode(path)
    self:SetLeafValue(path, node.value + (delta or 0))
end

function RedDotManager:Bind(path, callback, target)
    if not path or not callback then return end
    
    local node = self:GetOrCreateNode(path)
    table.insert(node.listeners, {callback = callback, target = target})

    if target then
        callback(target, node.value)
    else
        callback(node.value)
    end
    
end


function RedDotManager:UnbindByTarget(target)
    if not target then return end

    for _, node in pairs(self._nodes) do
        for i = #node.listeners, 1 , -1 do
            if node.listeners[i].target == target then
               table.remove(node.listeners,i) 
            end
        end
    end
end

function RedDotManager:Reset()
    self._nodes = {}
end



return RedDotManager
