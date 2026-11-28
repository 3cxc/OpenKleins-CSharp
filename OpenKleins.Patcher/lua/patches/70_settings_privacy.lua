-- Hide privacy and account rows from Settings.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "settings_privacy",
    marker = "__openkleins_settings_privacy_patch_v2",
    apply = function(self)
        local account = self:require("logic/setting_ui/view_setting_account_ui", "view_setting_account_ui")
        if type(account) ~= "table" or
            type(account.Init) ~= "function" or
            type(account.InitData) ~= "function" then
            return "not ready"
        end

        local accountView = nil

        local hiddenRows = {
            "ShowGameSecret",
            "ShowCertify",
            "ShowUserSecret",
            "CancelAccount",
            "CustomerService",
            "UpLog",
            "CDK"
        }

        local function hideSettingsRows()
            if accountView == nil or accountView.transform == nil then
                return
            end

            local root = accountView.transform

            for i = 1, #hiddenRows do
                local node = K.findDeep(root, hiddenRows[i])
                if node ~= nil then
                    self:hideNode(node)
                end
            end
        end

        self:replace(account, "Init", function(original)
            return function(root, data, ...)
                local result = original(root, data, ...)
                if type(data) == "table" then
                    accountView = data
                end
                hideSettingsRows()
                return result
            end
        end, self:key("init"))

        self:wrapAfter(account, "InitData", hideSettingsRows)
        if type(account.UnInit) == "function" then
            self:wrapAfter(account, "UnInit", function()
                accountView = nil
            end)
        end

        return "applied"
    end
})

