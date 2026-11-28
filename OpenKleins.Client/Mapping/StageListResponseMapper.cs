using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Mapping
{
    /// <summary>
    /// 关卡响应映射, 把服务端的关卡进度转换成客户端关卡界面需要的字段
    /// </summary>
    internal static class StageListResponseMapper
    {
        /// <summary>
        /// 生成关卡列表响应, 写入通关记录, 最近关卡和章节开放状态
        /// </summary>
        internal static byte[] Build(GetStagesResponsePacket response)
        {
            var body = new ProtoWriter();
            if (response == null)
            {
                return body.ToArray();
            }

            if (response.Stages != null)
            {
                for (var i = 0; i < response.Stages.Length; i++)
                {
                    var stage = response.Stages[i];
                    var baseStage = new ProtoWriter();
                    baseStage.WriteVarint(1, (ulong)stage.Type);
                    baseStage.WriteVarint(2, (ulong)stage.Chapter);
                    baseStage.WriteVarint(3, (ulong)stage.Main);
                    baseStage.WriteVarint(4, (ulong)stage.Minor);

                    var score = new ProtoWriter();
                    score.WriteMessage(1, baseStage);
                    score.WriteVarint(2, (ulong)stage.Score);
                    body.WriteMessage(1, score);
                }
            }

            if (response.LastStage != null)
            {
                var last = new ProtoWriter();
                last.WriteVarint(1, (ulong)response.LastStage.Type);
                last.WriteVarint(2, (ulong)response.LastStage.Chapter);
                last.WriteVarint(3, (ulong)response.LastStage.Main);
                last.WriteVarint(4, (ulong)response.LastStage.Minor);
                body.WriteMessage(2, last);
            }

            if (response.Chapters != null)
            {
                for (var i = 0; i < response.Chapters.Length; i++)
                {
                    var chapter = new ProtoWriter();
                    chapter.WriteVarint(1, (ulong)response.Chapters[i].Type);
                    chapter.WriteVarint(2, (ulong)response.Chapters[i].Chapter);
                    chapter.WriteBool(3, response.Chapters[i].IsOpen);
                    body.WriteMessage(3, chapter);
                }
            }

            return body.ToArray();
        }
    }
}
