-- Disable the dining area and tactical review entries on the home screen.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "home_entries",
    marker = "__openkleins_home_entries_patch",
    apply = function(self)
        local home = self:home()
        if home == nil or
            type(home.ClickKitchenBtn) ~= "function" or
            type(home.ClickGetExpBtn) ~= "function" then
            return "not ready"
        end

        local function showTip()
            self:showDisabledTip()
        end

        self:disableClick("ClickKitchenBtn", showTip)
        self:disableClick("ClickGetExpBtn", showTip)
        return "applied"
    end
})

