-- Red-dot calculation must not depend on asynchronous task progress.
local K = rawget(_G, "OpenKleins")
if type(K) ~= "table" or type(K.registerPatch) ~= "function" then
    return "common not ready"
end

return K.registerPatch({
    id = "active_box_task_red_guard",
    marker = "__openkleins_active_box_task_red_guard",
    apply = function(self)
        local task = self:require("logic/active_box_ui/logic_box/logic_box_task", "logic_box_task")
        if type(task) ~= "table" then
            return "not ready"
        end

        if type(task.GetTaskData) == "function" then
            self:replace(task, "GetTaskData", function(original)
                return function(...)
                    local data = original(...)
                    if type(data) ~= "table" then
                        return {}
                    end

                    return data
                end
            end, self:key("task_data"))
        end

        task.GetRedState = function()
            return false
        end
        task.HasTaskAwardCanGet = function()
            return false
        end
        task.GetFinishAllTaskState = function()
            return 0
        end

        return "applied"
    end
})

