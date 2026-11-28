-- Skip all novice guide starts on the private server.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "skip_guide",
    marker = "__openkleins_skip_guide",
    apply = function(self)
        local guide = self:require("logic/guide/guide_mgr", "guide_mgr")
        if type(guide) ~= "table" then
            return "not ready"
        end

        local function skip()
        end

        guide.StartGuide = skip
        guide.StartFreeGuide = skip
        guide.DoFreeGuide = skip
        guide.StarMinStep = skip
        guide.StarFreeMinStep = skip

        local proc = self:require("logic/common/proc_mgr", "proc_mgr")
        if type(proc) == "table" then
            proc.StartGuideCo = skip
            if type(proc.procFun) == "table" then
                proc.procFun[2] = skip
            end
        end

        return "applied"
    end
})

