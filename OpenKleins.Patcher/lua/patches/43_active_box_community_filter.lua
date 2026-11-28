-- Hide only the community/web-follow activity.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "active_box_community_filter",
    marker = "__openkleins_active_box_community_filter",
    apply = function(self)
        local config = self:require("logic/active_box_ui/active_box_config", "active_box_config")
        if type(config) ~= "table" or type(config.Active) ~= "table" then
            return "not ready"
        end

        local community = config.Active.view_active_community
        if type(community) == "table" then
            community.IsCanShow = function()
                return false
            end
        end

        local model = rawget(_G, "model_active_box_data")
        if type(model) == "table" and type(model.PrepareActiveBoxData) == "function" then
            pcall(model.PrepareActiveBoxData)
        end

        return "applied"
    end
})

