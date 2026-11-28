using OpenKleins.Client.Serialization;
using OpenKleins.Model.DataStructures;

namespace OpenKleins.Client.Mapping
{
    /// <summary>
    /// 任务响应映射, 负责任务类型列表与任务列表两类回包
    /// </summary>
    internal static class TaskResponseMapper
    {
        /// <summary>
        /// 生成任务类型列表响应, 逐个写入任务类型及其下属任务
        /// </summary>
        internal static byte[] BuildTypes(GetTaskTypesResponsePacket response)
        {
            var body = new ProtoWriter();
            if (response?.Types == null)
            {
                return body.ToArray();
            }

            for (var i = 0; i < response.Types.Length; i++)
            {
                body.WriteMessage(1, WriteType(response.Types[i]));
            }

            return body.ToArray();
        }

        /// <summary>
        /// 生成任务列表响应, 只返回本次请求的任务类型
        /// </summary>
        internal static byte[] BuildList(GetTaskListResponsePacket response)
        {
            var body = new ProtoWriter();
            if (response?.Type != null)
            {
                body.WriteMessage(1, WriteType(response.Type));
            }

            return body.ToArray();
        }

        private static ProtoWriter WriteType(TaskTypeSummary type)
        {
            var body = new ProtoWriter();
            body.WriteVarint(1, type.TaskType);

            if (type.Tasks != null)
            {
                for (var i = 0; i < type.Tasks.Length; i++)
                {
                    body.WriteMessage(2, WriteTask(type.Tasks[i]));
                }
            }

            var newHand = new ProtoWriter();
            newHand.WriteVarint(1, type.Step);
            newHand.WriteVarint(2, type.AwardFlag);
            body.WriteMessage(3, newHand);

            if (type.ActivityTag != 0)
            {
                body.WriteVarint(6, type.ActivityTag);
            }

            if (type.ActivityAwardFlag != 0)
            {
                body.WriteVarint(7, type.ActivityAwardFlag);
            }

            if (type.TaskType == 2)
            {
                // 每日任务暂时没有具体数据, 但必须返回 CSTaskDaily 消息
                // 否则每日任务界面访问 AwardList 时会因为 nil 崩溃
                body.WriteMessage(4, new ProtoWriter());
            }

            return body;
        }

        private static ProtoWriter WriteTask(TaskSummary task)
        {
            var body = new ProtoWriter();
            body.WriteVarint(1, task.Id);
            body.WriteVarint(2, task.TaskType);
            body.WriteVarint(3, task.AwardFlag);

            var progress = new ProtoWriter();
            progress.WriteVarint(1, task.Count);
            progress.WriteVarint(2, task.FinishCount);
            body.WriteMessage(5, progress);
            return body;
        }
    }
}
