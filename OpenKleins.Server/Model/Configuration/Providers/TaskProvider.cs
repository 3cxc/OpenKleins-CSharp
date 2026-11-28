using OpenKleins.Model.DataStructures;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 任务类型和任务列表
    /// </summary>
    internal sealed class TaskProvider
    {
        private readonly ProviderContext context;

        public TaskProvider(ProviderContext context)
        {
            this.context = context;
        }

        public GetTaskTypesResponsePacket BuildTaskTypes()
        {
            return new GetTaskTypesResponsePacket
            {
                Types = new[] { BuildTaskType(1, 0), BuildTaskType(2, 0) }
            };
        }

        public GetTaskListResponsePacket BuildTaskList(uint taskType, uint param)
        {
            return new GetTaskListResponsePacket
            {
                Type = BuildTaskType(taskType, param)
            };
        }

        private TaskTypeSummary BuildTaskType(uint taskType, uint param)
        {
            var type = new TaskTypeSummary { TaskType = taskType };
            if (taskType == 8)
            {
                BuildActivityTasks(type, param);
                return type;
            }

            if (taskType != 1)
            {
                return type;
            }

            var steps = context.Resources.GetRows("dataconfig_new_hand_task");
            var stepRow = default(ConfigRow);
            var step = 0;
            for (var i = 0; i < steps.Length; i++)
            {
                var candidate = steps[i].GetInt("step", 0);
                if (candidate > 0 && (step == 0 || candidate < step))
                {
                    step = candidate;
                    stepRow = steps[i];
                }
            }

            if (stepRow == null)
            {
                return type;
            }

            type.Step = (uint)step;
            var ids = ConfigReader.GetIntArray(stepRow, "taskList");
            var tasks = new List<TaskSummary>();
            for (var i = 0; i < ids.Length; i++)
            {
                var id = ids[i];
                if (id <= 0)
                {
                    continue;
                }

                var taskRow = default(ConfigRow);
                var rows = context.Resources.GetRows("dataconfig_task_base");
                for (var r = 0; r < rows.Length; r++)
                {
                    if (rows[r].GetInt("id", 0) == id)
                    {
                        taskRow = rows[r];
                        break;
                    }
                }

                if (taskRow == null || taskRow.GetInt("disable", 0) != 0)
                {
                    continue;
                }

                tasks.Add(new TaskSummary
                {
                    Id = (uint)id,
                    TaskType = 1,
                    AwardFlag = 0,
                    Count = 0,
                    FinishCount = (uint)Math.Max(1, taskRow.GetInt("finish_total", 1))
                });
            }

            type.Tasks = tasks.ToArray();
            return type;
        }

        private void BuildActivityTasks(TaskTypeSummary type, uint param)
        {
            var activities = context.Resources.GetRows("dataconfig_activity");
            var activity = default(ConfigRow);
            for (var i = 0; i < activities.Length; i++)
            {
                var candidate = activities[i];
                if (candidate.GetInt("tag", 0) == (int)param || candidate.GetInt("id", 0) == (int)param)
                {
                    activity = candidate;
                    break;
                }
            }

            if (activity == null)
            {
                return;
            }

            type.ActivityTag = (uint)Math.Max(Math.Max(0, activity.GetInt("tag", 0)), (int)param);
            type.ActivityAwardFlag = 2;
            var taskIds = ConfigReader.GetIntArray(activity, "task_list");
            var taskRows = context.Resources.GetRows("dataconfig_task_base");
            var tasks = new List<TaskSummary>();
            for (var i = 0; i < taskIds.Length; i++)
            {
                var taskId = taskIds[i];
                if (taskId <= 0)
                {
                    continue;
                }

                var found = false;
                for (var r = 0; r < taskRows.Length; r++)
                {
                    if (taskRows[r].GetInt("id", 0) != taskId || taskRows[r].GetInt("disable", 0) != 0)
                    {
                        continue;
                    }

                    var total = Math.Max(1, taskRows[r].GetInt("finish_total", 1));
                    tasks.Add(new TaskSummary
                    {
                        Id = (uint)taskId,
                        TaskType = 8,
                        AwardFlag = 2,
                        Count = (uint)total,
                        FinishCount = (uint)total
                    });
                    found = true;
                    break;
                }

                if (!found)
                {
                    tasks.Add(new TaskSummary
                    {
                        Id = (uint)taskId,
                        TaskType = 8,
                        AwardFlag = 2,
                        Count = 1,
                        FinishCount = 1
                    });
                }
            }

            type.Tasks = tasks.ToArray();
        }
    }
}

