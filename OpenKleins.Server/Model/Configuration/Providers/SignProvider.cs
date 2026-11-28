using OpenKleins.Model.DataStructures;
using OpenKleins.Server.Model.DataStructures;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 每日签到和签到奖励
    /// </summary>
    internal sealed class SignProvider
    {
        private readonly ProviderContext context;

        public SignProvider(ProviderContext context)
        {
            this.context = context;
        }

        public SignInfoResponsePacket BuildSignInfo()
        {
            var now = DateTime.Now;
            var month = (uint)now.Month;
            var today = (uint)now.Day;
            if (context.Save.Sign == null || context.Save.Sign.Month != now.Month)
            {
                context.Save.Sign = new SignState { Month = now.Month };
            }

            var signedDays = context.Save.Sign.Days ?? Array.Empty<int>();
            var signedToday = context.Save.Sign.Day == now.Day ||
                              Array.IndexOf(signedDays, now.Day) >= 0;

            var rows = context.Resources.GetRows("dataconfig_day_signed");
            var days = new List<SignDaySummary>();
            for (var i = 0; i < rows.Length; i++)
            {
                if (rows[i].GetInt("month", 0) != now.Month)
                {
                    continue;
                }

                var day = (uint)Math.Max(0, rows[i].GetInt("day", 0));
                if (day == 0)
                {
                    continue;
                }

                var itemId = 0L;
                var itemCount = 0L;
                var awards = ConfigReader.GetFieldValue(rows[i], "award_item_list");
                if (awards != null && awards.Kind == (int)ConfigValueKind.Array && awards.Items.Length > 0)
                {
                    itemId = ConfigReader.GetNestedLong(awards.Items[0], "item_id", 0);
                    itemCount = ConfigReader.GetNestedLong(awards.Items[0], "item_count", 0);
                }

                var signed = (day == today && signedToday) ||
                             Array.IndexOf(signedDays, (int)day) >= 0 ? 2u : 0u;
                days.Add(new SignDaySummary
                {
                    Day = day,
                    Signed = signed,
                    ItemId = itemId > 0 ? (uint)itemId : 0,
                    ItemCount = itemCount > 0 ? (uint)itemCount : 0
                });
            }

            days.Sort(static (left, right) => left.Day.CompareTo(right.Day));
            return new SignInfoResponsePacket
            {
                TodaySigned = signedToday ? 1u : 0u,
                Month = month,
                Times = today > 0 ? today - 1 : 0,
                Days = days.ToArray()
            };
        }

        public SignResponsePacket SignToday()
        {
            var now = DateTime.Now;
            var info = BuildSignInfo();
            if (info.TodaySigned != 0)
            {
                return new SignResponsePacket { Info = info };
            }

            var reward = FindSignDay(info, (uint)now.Day);
            var days = new List<int>(context.Save.Sign.Days ?? Array.Empty<int>());
            if (!days.Contains(now.Day))
            {
                days.Add(now.Day);
            }

            context.Save.Sign = new SignState
            {
                Month = now.Month,
                Day = now.Day,
                Days = days.ToArray()
            };
            context.SaveGame();

            return new SignResponsePacket
            {
                ItemId = reward?.ItemId ?? 0,
                ItemCount = reward?.ItemCount ?? 0,
                Info = BuildSignInfo()
            };
        }

        private static SignDaySummary? FindSignDay(SignInfoResponsePacket info, uint day)
        {
            for (var i = 0; i < info.Days.Length; i++)
            {
                if (info.Days[i].Day == day)
                {
                    return info.Days[i];
                }
            }

            return null;
        }
    }
}

