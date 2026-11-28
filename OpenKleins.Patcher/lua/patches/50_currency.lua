-- Disable the currency "+" buttons that open the recharge screen.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "currency",
    marker = "__openkleins_currency_patch",
    apply = function(self)
        local home = self:home()
        if home == nil or type(home.AddBtnClick) ~= "function" then
            return "not ready"
        end

        self:disableClick("AddBtnClick")
        return "applied"
    end
})

