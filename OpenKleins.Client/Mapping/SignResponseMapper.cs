using OpenKleins.Client.Serialization;

namespace OpenKleins.Client.Mapping
{
    /// <summary>
    /// 签到响应映射, 负责签到信息查询与签到结果两类回包
    /// </summary>
    internal static class SignResponseMapper
    {
        /// <summary>
        /// 生成签到信息响应, 返回当月签到进度与每日签到状态
        /// </summary>
        internal static byte[] BuildInfo(SignInfoResponsePacket info)
        {
            var body = new ProtoWriter();
            body.WriteMessage(1, WriteData(info));
            return body.ToArray();
        }

        /// <summary>
        /// 生成签到结果响应, 返回本次获得的奖励与签到后的状态
        /// </summary>
        internal static byte[] BuildSignResult(SignResponsePacket response)
        {
            var body = new ProtoWriter();

            if (response.ItemId != 0 && response.ItemCount != 0)
            {
                var item = new ProtoWriter();
                item.WriteVarint(1, response.ItemId);
                item.WriteVarint(2, response.ItemCount);
                body.WriteMessage(1, item);
            }

            body.WriteMessage(2, WriteData(response.Info));
            return body.ToArray();
        }

        private static ProtoWriter WriteData(SignInfoResponsePacket info)
        {
            var body = new ProtoWriter();
            body.WriteVarint(1, info.TodaySigned);

            var date = new ProtoWriter();
            date.WriteVarint(2, info.Month);
            date.WriteVarint(3, info.Times);
            body.WriteMessage(2, date);

            if (info.Days != null)
            {
                for (var i = 0; i < info.Days.Length; i++)
                {
                    var day = new ProtoWriter();
                    day.WriteVarint(1, info.Days[i].Day);
                    day.WriteVarint(2, info.Days[i].Signed);

                    if (info.Days[i].ItemId != 0 && info.Days[i].ItemCount != 0)
                    {
                        var item = new ProtoWriter();
                        item.WriteVarint(1, info.Days[i].ItemId);
                        item.WriteVarint(2, info.Days[i].ItemCount);
                        day.WriteMessage(7, item);
                    }

                    body.WriteMessage(3, day);
                }
            }

            return body;
        }
    }
}
