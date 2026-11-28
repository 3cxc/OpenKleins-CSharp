-- Show the built-in disabled message for the storage entry.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "store_disabled",
    marker = "__openkleins_store_disabled",
    apply = function(self)
        local home = self:home()
        if home == nil or type(home.ClickStore) ~= "function" then
            return "not ready"
        end

        self:disableClick("ClickStore", function()
            self:showDisabledTip()
        end)

        return "applied"
    end
})

