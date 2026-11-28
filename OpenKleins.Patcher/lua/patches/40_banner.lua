-- Banner-specific Lua adapter.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "banner",
    marker = "__openkleins_banner_patch_v2",
    apply = function(self)
        local config = self:require("logic/common/config_data_center", "config_data_center")
        if type(config) ~= "table" or type(config.getConfigData) ~= "function" then
            return "not ready"
        end

        local banner = self:require("logic/home_ui/logic_banner", "logic_banner")
        local bannerUi = self:require("logic/home_ui/view_home_banner_ui", "view_home_banner_ui")
        if type(banner) ~= "table" or
            type(banner.GetBannerData) ~= "function" or
            type(bannerUi) ~= "table" or
            type(bannerUi.RefreshCurPoint) ~= "function" then
            return "not ready"
        end

        local fallbackBanner = {
            id = 1,
            image = "banner_buqieryu",
            goto_func = { 4 },
            condition = {}
        }

        local fatal = rawget(_G, "fatal")
        if type(fatal) == "function" then
            self:replace(_G, "fatal", function(original)
                return function(message, ...)
                    if type(message) == "string" and
                        string.find(message, "当前时间无可展示的轮播图", 1, true) then
                        return nil
                    end

                    return original(message, ...)
                end
            end, self:key("fatal"))
        end

        local function fallbackList()
            local ok, configData = pcall(config.getConfigData, "dataconfig_home_banner")
            if ok and type(configData) == "table" then
                for _, row in pairs(configData) do
                    if type(row) == "table" then
                        return { row }
                    end
                end
            end

            return { fallbackBanner }
        end

        if type(config.getConfigDatasByFunc) == "function" then
            self:replace(config, "getConfigDatasByFunc", function(original)
                return function(name, func, ...)
                    local list = original(name, func, ...)
                    if name == "dataconfig_home_banner" and (type(list) ~= "table" or #list == 0) then
                        return fallbackList()
                    end

                    return list
                end
            end, self:key("config"))
        end

        self:replace(banner, "GetBannerData", function(original)
            return function(...)
                local list = original(...)
                if type(list) == "table" and #list > 0 then
                    return list
                end

                return fallbackList()
            end
        end, self:key("data"))

        self:replace(bannerUi, "RefreshCurPoint", function(original)
            return function(index, ...)
                local list = banner.GetBannerData()
                if type(list) ~= "table" or #list == 0 then
                    return nil
                end

                local ok, result = pcall(original, index, ...)
                if not ok then
                    return nil
                end

                return result
            end
        end, self:key("point"))

        return "applied"
    end
})

