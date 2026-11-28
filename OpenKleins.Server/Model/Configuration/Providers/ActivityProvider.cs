using OpenKleins.Model.DataStructures;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 活动时间和限时活动数据
    /// </summary>
    internal sealed class ActivityProvider
    {
        private readonly ProviderContext context;

        public ActivityProvider(ProviderContext context)
        {
            this.context = context;
        }

        public GetActivityTimesResponsePacket BuildActivityTimes()
        {
            var rows = context.Resources.GetRows("dataconfig_activity_time");
            var times = new List<ActivityTimeSummary>();
            var selected = context.Save.ActiveActivityTimeId;

            for (var i = 0; i < rows.Length; i++)
            {
                var timeId = rows[i].GetInt("time_id", 0);
                if (timeId <= 0)
                {
                    continue;
                }

                times.Add(new ActivityTimeSummary
                {
                    TimeId = (uint)timeId,
                    ActivityType = (uint)Math.Max(0, rows[i].GetInt("activity_type", 0)),
                    State = selected == 0 || selected == timeId ? 0u : 1u
                });
            }

            return new GetActivityTimesResponsePacket { Times = times.ToArray() };
        }

        public GetLimitActivityTimesResponsePacket BuildLimitActivityTimes()
        {
            var rows = context.Resources.GetRows("dataconfig_limited_time");
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var times = new List<LimitActivityTimeSummary>();

            for (var i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                var timeId = row.GetInt("time_id", 0);
                if (timeId <= 0)
                {
                    continue;
                }

                // 将所有限时活动视为已开放
                times.Add(new LimitActivityTimeSummary
                {
                    TimeId = (uint)timeId,
                    State = 1,
                    ActivityType = (uint)Math.Max(0, row.GetInt("activity_type", 0)),
                    PartAStartTime = now - 3600,
                    PartAEndTime = now + 30 * 24 * 3600L,
                    PartBStartTime = now - 3600,
                    PartBEndTime = now + 30 * 24 * 3600L
                });
            }

            return new GetLimitActivityTimesResponsePacket { Times = times.ToArray() };
        }
    }
}

