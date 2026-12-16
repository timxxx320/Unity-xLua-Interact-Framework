local function runCtors(cls,obj,...)
    if cls.super then
        runCtors(cls.super, obj,...)
    end

    local ctor = rawget(cls,"ctor")
    if(ctor) then
        ctor(obj,...)
    end

end


local function Class(className, super)
    local cls = {}
    cls.className = className

    if super then
        cls.super = super
        setmetatable(cls, {__index = super})
    end
    
    function cls.New(...)
        local obj = {}
        setmetatable(obj, {__index = cls})
        runCtors(cls,obj,...)
        return obj
    end

    return cls
end

return Class