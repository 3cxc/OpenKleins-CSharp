-- Patch registration and lifecycle API for OpenKleins Lua patches.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" then
    return "common not ready"
end

if type(K.Patch) == "table" then
    return "already applied"
end

local homeHooks = {
    InitData = "home_init",
    RefreshActivityState = "home_refresh",
    RefreshUnLockState = "home_unlock_refresh",
    FastShowLater = "home_show",
    MainShow = "home_show"
}

local eventOrder = {}
local eventCallbacks = {}

function K.on(event, key, callback)
    if type(event) ~= "string" or type(callback) ~= "function" then
        return false
    end

    local list = eventCallbacks[event]
    if list == nil then
        list = { order = {}, callbacks = {} }
        eventCallbacks[event] = list
        eventOrder[#eventOrder + 1] = event
    end

    local callbackKey = key or callback
    if list.callbacks[callbackKey] == nil then
        list.order[#list.order + 1] = callbackKey
    end
    list.callbacks[callbackKey] = callback
    return true
end

function K.dispatch(event, ...)
    local list = eventCallbacks[event]
    if list == nil then
        return
    end

    for i = 1, #list.order do
        local callback = list.callbacks[list.order[i]]
        if callback ~= nil then
            local ok, err = pcall(callback, ...)
            if not ok then
                K.log("event " .. event .. " failed: " .. tostring(err))
            end
        end
    end
end

function K.installHomeHooks()
    local home = K.loadHome()
    if home == nil then
        return false
    end

    for method, event in pairs(homeHooks) do
        if type(home[method]) == "function" then
            K.hook(home, method, "__openkleins_event_" .. method, function(...)
                K.dispatch(event, ...)
            end)
        end
    end

    return true
end


local Patch = {}
Patch.__index = Patch
K.Patch = Patch

function Patch.new(definition)
    local self = setmetatable({
        definition = definition,
        id = definition.id,
        marker = definition.marker or ("__openkleins_" .. tostring(definition.id)),
        pending = {},
        running = false,
        applied = false,
        callbackSequence = 0
    }, Patch)

    return self
end

function Patch:key(name)
    return self.marker .. ":" .. tostring(name)
end

function Patch:require(name, globalName)
    return K.safeRequire(name, globalName)
end

function Patch:home()
    return K.home()
end

function Patch:find(name)
    return K.find(name)
end

function Patch:hide(name)
    return K.hide(name)
end

function Patch:hideNode(node)
    return K.hideNode(node)
end

function Patch:showDisabledTip(options)
    return K.showDisabledTip(options)
end

function Patch:on(event, callback)
    if type(event) ~= "string" or type(callback) ~= "function" then
        return false
    end

    self.callbackSequence = self.callbackSequence + 1
    local key = self:key("event:" .. event .. ":" .. tostring(self.callbackSequence))
    if self.running then
        self.pending[#self.pending + 1] = { event = event, key = key, callback = callback }
        return true
    end

    return K.on(event, key, callback)
end

function Patch:replace(target, method, factory, key)
    return K.replace(target, method, key or self:key(method), factory)
end

function Patch:wrapAfter(target, method, callback)
    return K.hook(target, method, self:key(method), callback)
end

function Patch:guard(target, method)
    return K.guard(target, method, self:key(method))
end

function Patch:whenReady(predicate, callback, options)
    return K.whenReady(predicate, callback, options)
end

function Patch:disableClick(name, callback)
    local home = self:home()
    if home == nil or type(home[name]) ~= "function" then
        return false
    end

    home[name] = callback or function()
    end
    return true
end

function Patch:run()
    if rawget(_G, self.marker) == true then
        return "already applied"
    end

    if type(self.definition.apply) ~= "function" then
        return "not ready"
    end

    self.running = true
    self.pending = {}
    local ok, result = pcall(self.definition.apply, self)
    self.running = false

    if not ok then
        self.pending = {}
        K.log("patch " .. tostring(self.id) .. " failed: " .. tostring(result))
        return "error"
    end

    if result == "not ready" or result == false then
        self.pending = {}
        return "not ready"
    end

    for i = 1, #self.pending do
        local item = self.pending[i]
        K.on(item.event, item.key, item.callback)
    end

    self.pending = {}
    rawset(_G, self.marker, true)
    self.applied = true
    K.installHomeHooks()
    return "applied"
end

function K.registerPatch(definition)
    if type(definition) ~= "table" or type(definition.apply) ~= "function" then
        return "not ready"
    end

    return Patch.new(definition):run()
end

rawset(_G, "OpenKleins", K)
return "applied"

