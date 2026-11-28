-- Hide only the first-charge entry. EventsHall must remain visible.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "first_charge_hide",
    marker = "__openkleins_first_charge_hide",
    apply = function(self)
        local home = self:home()
        if home == nil or type(home.ClickBtnFirstCharge) ~= "function" then
            return "not ready"
        end

        local function hide()
            self:hide("FirstCharge")
        end

        self:disableClick("ClickBtnFirstCharge")
        home.FirstChargeStateChange = hide

        self:on("home_init", hide)
        self:on("home_refresh", hide)
        self:on("home_unlock_refresh", hide)
        self:on("home_show", hide)

        hide()
        return "applied"
    end
})

