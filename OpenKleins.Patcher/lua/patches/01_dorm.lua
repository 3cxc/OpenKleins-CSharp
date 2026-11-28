-- Dorm entry: Steam is treated as "other platform" by the game.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "dorm",
    marker = "__openkleins_dorm_patch",
    apply = function(self)
        local dataCenter = self:require("logic/framework/lua_data_center", "lua_data_center")
        if type(dataCenter) ~= "table" or type(dataCenter.IsOtherPlat) ~= "function" then
            return "not ready"
        end

        dataCenter.IsOtherPlat = function()
            return false
        end

        return "applied"
    end
})

