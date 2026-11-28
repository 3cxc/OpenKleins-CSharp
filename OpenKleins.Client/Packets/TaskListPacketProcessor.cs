using OpenKleins.Client.Mapping;
using OpenKleins.Client.Packets.Abstract;
using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Packets
{
    /// <summary>
    /// 处理任务列表请求，返回服务端任务数据
    /// </summary>
    [GameCommand(1062)]
    internal sealed class TaskListPacketProcessor : ClientPacketProcessor
    {
        internal TaskListPacketProcessor(ClientPacketSession session) : base(session) { }

        internal override async Task<byte[]> HandleAsync(GameCommandPacket packet, CancellationToken token)
        {
            var fields = ProtoReader.ReadFields(packet.Body);
            var taskType = (uint)ProtoReader.GetVarint(fields, 1, 0);
            var param = (uint)ProtoReader.GetVarint(fields, 2, 0);
            var result = await Session.RequestAsync<GetTaskListResponsePacket>(
                new GetTaskListRequestPacket { TaskType = taskType, Param = param },
                token).ConfigureAwait(false);
            return TaskResponseMapper.BuildList(result);
        }
    }
}
