-- Shared runtime helpers for OpenKleins Lua patches.
local K = rawget(_G, "OpenKleins")
if type(K) == "table" and type(K.Patch) == "table" then
    return "already applied"
end

if type(K) ~= "table" then
    K = {}
    rawset(_G, "OpenKleins", K)
end

function K.log(message)
    pcall(print, "[OpenKleins] " .. tostring(message))
end

function K.safeRequire(name, globalName)
    if type(globalName) == "string" then
        local current = rawget(_G, globalName)
        if type(current) == "table" then
            return current
        end
    end

    local ok, module = pcall(require, name)
    if ok and type(module) == "table" then
        return module
    end

    if type(globalName) == "string" then
        local current = rawget(_G, globalName)
        if type(current) == "table" then
            return current
        end
    end

    return nil
end

function K.loadHome()
    return K.safeRequire("logic/home_ui/view_home_ui", "view_home_ui")
end

function K.findDeep(node, name)
    if node == nil then
        return nil
    end

    if node.name == name then
        return node
    end

    for i = 0, node.childCount - 1 do
        local found = K.findDeep(node:GetChild(i), name)
        if found ~= nil then
            return found
        end
    end

    return nil
end

function K.hideNode(node)
    if node ~= nil and node.gameObject ~= nil then
        pcall(node.gameObject.SetActive, node.gameObject, false)
        return true
    end

    return false
end

function K.find(name, root)
    local home = K.loadHome()
    if home == nil then
        return nil
    end

    local start = root
    if start == nil then
        start = home.transform
    end

    if start == nil then
        return nil
    end

    return K.findDeep(start, name)
end

function K.hide(name, root)
    return K.hideNode(K.find(name, root))
end

function K.showDisabledTip(options)
    options = options or {}
    local language = rawget(_G, "LanguageNameConfig")
    local text = options.text
    if text == nil then
        text = language ~= nil and language.FunctionNotOpen or "功能未开启"
    end

    local title = options.title or "提示"
    local confirm = options.confirm or "确定"
    local dialog = rawget(_G, "dialog")
    local ui = rawget(_G, "uimgr")

    local function close(current)
        local uiSystem = rawget(_G, "UISys")
        if type(uiSystem) == "table" and
            uiSystem.Instance ~= nil and
            type(uiSystem.Instance.CancelDialog) == "function" then
            pcall(uiSystem.Instance.CancelDialog, uiSystem.Instance, current)
        end
    end

    if options.dialog and
        type(dialog) == "table" and
        type(dialog.ShowMessage1BtnNoExit) == "function" then
        local priority = rawget(_G, "PriorityLevel")
        pcall(
            dialog.ShowMessage1BtnNoExit,
            title,
            text,
            confirm,
            options.close and close or nil,
            priority ~= nil and priority.System or nil
        )
        return true
    end

    if type(ui) == "table" and type(ui.ShowMessageTip) == "function" then
        pcall(ui.ShowMessageTip, text)
        return true
    end

    if type(dialog) == "table" and type(dialog.ShowMessage1BtnNoExit) == "function" then
        local priority = rawget(_G, "PriorityLevel")
        pcall(
            dialog.ShowMessage1BtnNoExit,
            title,
            text,
            confirm,
            options.close and close or nil,
            priority ~= nil and priority.System or nil
        )
        return true
    end

    return false
end

function K.begin(marker)
    if type(marker) ~= "string" or marker == "" then
        return false
    end

    return rawget(_G, marker) ~= true
end

function K.finish(marker)
    if type(marker) == "string" and marker ~= "" then
        rawset(_G, marker, true)
    end
end

local hooks = setmetatable({}, { __mode = "k" })
local replacements = setmetatable({}, { __mode = "k" })

local function tableHooks(target)
    local value = hooks[target]
    if value == nil then
        value = {}
        hooks[target] = value
    end

    return value
end

function K.hook(target, method, key, callback)
    if type(target) ~= "table" or
        type(method) ~= "string" or
        type(callback) ~= "function" then
        return false
    end

    local targetHooks = tableHooks(target)
    local entry = targetHooks[method]
    if entry == nil then
        local original = target[method]
        if type(original) ~= "function" then
            return false
        end

        entry = {
            order = {},
            callbacks = {}
        }
        entry.wrapper = function(...)
            local result = original(...)
            for i = 1, #entry.order do
                local current = entry.callbacks[entry.order[i]]
                if current ~= nil then
                    pcall(current, ...)
                end
            end
            return result
        end
        targetHooks[method] = entry
        target[method] = entry.wrapper
    elseif target[method] ~= entry.wrapper then
        local original = target[method]
        if type(original) ~= "function" then
            return false
        end

        entry.wrapper = function(...)
            local result = original(...)
            for i = 1, #entry.order do
                local current = entry.callbacks[entry.order[i]]
                if current ~= nil then
                    pcall(current, ...)
                end
            end
            return result
        end
        target[method] = entry.wrapper
    end

    local callbackKey = key or callback
    if entry.callbacks[callbackKey] == nil then
        entry.order[#entry.order + 1] = callbackKey
    end
    entry.callbacks[callbackKey] = callback
    return true
end

function K.replace(target, method, key, factory)
    if type(target) ~= "table" or
        type(method) ~= "string" or
        type(factory) ~= "function" then
        return false
    end

    local targetReplacements = replacements[target]
    if targetReplacements == nil then
        targetReplacements = {}
        replacements[target] = targetReplacements
    end

    local entry = targetReplacements[method]
    if entry ~= nil and entry.key == key and target[method] == entry.replacement then
        return true
    end

    local original = target[method]
    if type(original) ~= "function" then
        return false
    end

    local replacement = factory(original)
    if type(replacement) ~= "function" then
        return false
    end

    target[method] = replacement
    targetReplacements[method] = {
        key = key,
        replacement = replacement
    }
    return true
end

function K.guard(target, method, key)
    return K.replace(target, method, key or method, function(original)
        return function(...)
            local ok, result = pcall(original, ...)
            if not ok then
                return nil
            end

            return result
        end
    end)
end

function K.whenReady(predicate, callback, options)
    options = options or {}
    local timeout = options.timeout or 10
    local interval = options.interval or 0.1
    local start = Time ~= nil and Time.realtimeSinceStartup or os.time()
    local timer = nil

    local function now()
        return Time ~= nil and Time.realtimeSinceStartup or os.time()
    end

    local function stop()
        if timer ~= nil then
            pcall(timer.Stop, timer)
            timer = nil
        end
    end

    local function tick()
        local ok, ready = pcall(predicate)
        if ok and ready then
            stop()
            callback(true)
            return
        end

        if now() - start >= timeout then
            stop()
            callback(false)
        end
    end

    local ok, ready = pcall(predicate)
    if ok and ready then
        callback(true)
        return true
    end

    if type(Timer) ~= "table" or type(Timer.New) ~= "function" then
        callback(false)
        return false
    end

    timer = Timer.New(tick, interval, -1)
    if timer == nil then
        callback(false)
        return false
    end

    pcall(timer.Start, timer)
    return true
end

function K.home()
    local home = K.loadHome()
    if home ~= nil and type(K.installHomeHooks) == "function" then
        K.installHomeHooks()
    end

    return home
end

rawset(_G, "OpenKleins", K)
return "applied"

