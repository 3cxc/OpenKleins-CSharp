-- Show the built-in "function not open" message when the trade entry is used.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "trade_disabled",
    marker = "__openkleins_trade_disabled",
    apply = function(self)
        local home = self:home()
        if home == nil or type(home.ClickMaoYiBtn) ~= "function" then
            return "not ready"
        end

        self:disableClick("ClickMaoYiBtn", function()
            self:showDisabledTip()
        end)

        return "applied"
    end
})

