-- Guard ChangePool without touching home-screen UI.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "recruit_change_guard",
    marker = "__openkleins_recruit_change_guard",
    apply = function(self)
        local installed = false

        local function install()
            if installed then
                return true
            end

            local view = rawget(_G, "view_recruit_pay_ui")
            if type(view) ~= "table" or type(view.ChangePool) ~= "function" then
                return false
            end

            self:replace(view, "ChangePool", function(original)
                return function(index, ...)
                    local ok, err = pcall(original, index, ...)
                    if ok then
                        return
                    end

                    self:log("ChangePool failed: " .. tostring(err))
                    if index ~= 1 then
                        pcall(original, 1)
                    end
                end
            end, self:key("change_pool"))

            installed = true
            return true
        end

        install()

        local pay = self:require("logic/recruit_pay_ui/logic_recruit_pay", "logic_recruit_pay")
        if type(pay) == "table" and type(pay.SendRecruitInfoReq) == "function" then
            self:replace(pay, "SendRecruitInfoReq", function(original)
                return function(...)
                    install()
                    return original(...)
                end
            end, self:key("send_recruit_info"))
        end

        return "applied"
    end
})

