-- Keep the home rebate and novice gift buttons hidden after every scene refresh.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "gift_button_hide",
    marker = "__openkleins_gift_button_hide_v2",
    apply = function(self)
        local home = self:home()
        if home == nil then
            return "not ready"
        end

        local function hide()
            self:hide("RebateBtn")
            self:hide("NewPlayerTaskBtn")
        end

        if type(home.ClickBtnRebate) == "function" then
            self:disableClick("ClickBtnRebate")
        end

        if type(home.ClickBtnNoviceLogin) == "function" then
            self:disableClick("ClickBtnNoviceLogin")
        end

        self:on("home_init", hide)
        self:on("home_refresh", hide)
        self:on("home_unlock_refresh", hide)
        self:on("home_show", hide)
        self:wrapAfter(home, "RebateStateChange", hide)
        self:wrapAfter(home, "NewbieTaskStateChange", hide)

        hide()
        return "applied"
    end
})

