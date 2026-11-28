-- Prefetch public recruit data and guard the first frame before data arrives.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "free_recruit_prefetch",
    marker = "__openkleins_free_recruit_prefetch",
    apply = function(self)
        local recruit = self:require("logic/recruit_ui/logic_recruit", "logic_recruit")
        if type(recruit) ~= "table" or type(recruit.SendPublicRecruitInfoReq) ~= "function" then
            return "not ready"
        end

        pcall(recruit.SendPublicRecruitInfoReq)

        local ui = self:require("logic/recruit_ui/view_recruit_free_ui", "view_recruit_free_ui")
        if type(ui) == "table" and type(ui.UpdatePlanFrame) == "function" then
            self:replace(ui, "UpdatePlanFrame", function(original)
                return function(...)
                    local got, data = pcall(recruit.GetublicRecruitInfo)
                    if not got or type(data) ~= "table" or type(data.Plans) ~= "table" then
                        return
                    end

                    return original(...)
                end
            end, self:key("plan_frame"))
        end

        return "applied"
    end
})

