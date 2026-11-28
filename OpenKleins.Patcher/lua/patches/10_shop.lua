-- Home shop button: show the built-in disabled message instead of opening the shop.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "shop",
    marker = "__openkleins_shop_patch",
    apply = function(self)
        local home = self:home()
        if home == nil or type(home.ClickBtnShop) ~= "function" then
            return "not ready"
        end

        self:disableClick("ClickBtnShop", function()
            self:showDisabledTip({
                dialog = true,
                title = "提示",
                text = "该功能已禁用",
                close = true
            })
        end)

        return "applied"
    end
})

