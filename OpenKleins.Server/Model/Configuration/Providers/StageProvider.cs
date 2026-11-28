using OpenKleins.Model.DataStructures;
using OpenKleins.Server.Model.Logging;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 关卡列表和关卡进度
    /// </summary>
    internal sealed class StageProvider
    {
        private readonly ProviderContext context;

        public StageProvider(ProviderContext context)
        {
            this.context = context;
        }

        public GetStagesResponsePacket BuildStages()
        {
            var scoreByStage = new Dictionary<string, int>(StringComparer.Ordinal);
            for (var i = 0; i < context.Save.Stages.Length; i++)
            {
                var saved = context.Save.Stages[i];
                scoreByStage[StageKey(saved.Type, saved.Chapter, saved.Main, saved.Minor)] = saved.Score;
            }

            var stages = new List<StageSummary>();
            var rows = context.Resources.GetRows("dataconfig_stage_minor");
            for (var i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                var type = row.GetInt("type", 0);
                var chapter = row.GetInt("chapter", 0);
                var main = row.GetInt("main_id", 0);
                var minor = row.GetInt("minor_id", 0);
                if (type <= 0 || chapter <= 0 || main <= 0 || minor <= 0)
                {
                    continue;
                }

                scoreByStage.TryGetValue(StageKey(type, chapter, main, minor), out var score);
                stages.Add(new StageSummary
                {
                    Type = type,
                    Chapter = chapter,
                    Main = main,
                    Minor = minor,
                    Score = score
                });
            }

            if (stages.Count == 0)
            {
                for (var i = 0; i < context.Save.Stages.Length; i++)
                {
                    stages.Add(ToStageSummary(context.Save.Stages[i]));
                }
            }

            if (stages.Count == 0)
            {
                stages.Add(new StageSummary { Type = 1, Chapter = 1000, Main = 1, Minor = 1, Score = 0 });
            }

            stages.Sort(static (a, b) =>
            {
                var compare = a.Type.CompareTo(b.Type);
                if (compare != 0) return compare;
                compare = a.Chapter.CompareTo(b.Chapter);
                if (compare != 0) return compare;
                compare = a.Main.CompareTo(b.Main);
                return compare != 0 ? compare : a.Minor.CompareTo(b.Minor);
            });

            var chapters = new List<ChapterSummary>();
            var seen = new HashSet<long>();
            for (var i = 0; i < stages.Count; i++)
            {
                var key = ((long)stages[i].Type << 32) | (uint)stages[i].Chapter;
                if (!seen.Add(key))
                {
                    continue;
                }

                chapters.Add(new ChapterSummary
                {
                    Type = stages[i].Type,
                    Chapter = stages[i].Chapter,
                    IsOpen = true
                });
            }

            return new GetStagesResponsePacket
            {
                Stages = stages.ToArray(),
                LastStage = stages[stages.Count - 1],
                Chapters = chapters.ToArray()
            };
        }

        public void FinishStage(int type, int chapter, int main, int minor, int score)
        {
            UpsertStage(type, chapter, main, minor, score);
            context.SaveGame();
        }

        public bool UnlockAllStages()
        {
            var stages = new List<StageProgress>(context.Save.Stages);
            var rows = context.Resources.GetRows("dataconfig_stage_minor");
            Log.Print("unlock stages from config: " + rows.Length.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (rows.Length > 0)
            {
                for (var i = 0; i < rows.Length; i++)
                {
                    var row = rows[i];
                    var type = row.GetInt("type", 0);
                    var chapter = row.GetInt("chapter", 0);
                    var main = row.GetInt("main_id", 0);
                    var minor = row.GetInt("minor_id", 0);
                    if (type <= 0 || chapter <= 0 || main <= 0 || minor <= 0)
                    {
                        continue;
                    }

                    if (!ContainsStage(stages, type, chapter, main, minor))
                    {
                        stages.Add(new StageProgress
                        {
                            Type = type,
                            Chapter = chapter,
                            Main = main,
                            Minor = minor,
                            Score = 1
                        });
                    }
                }
            }

            if (stages.Count == 0)
            {
                stages.Add(new StageProgress { Type = 1, Chapter = 1000, Main = 1, Minor = 1, Score = 1 });
            }

            context.Save.Stages = stages.ToArray();
            context.SaveGame();
            return true;
        }

        public static StageSummary ToStageSummary(StageProgress stage)
        {
            return new StageSummary
            {
                Type = stage.Type,
                Chapter = stage.Chapter,
                Main = stage.Main,
                Minor = stage.Minor,
                Score = stage.Score
            };
        }

        private static string StageKey(int type, int chapter, int main, int minor)
        {
            return type.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/"
                + chapter.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/"
                + main.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/"
                + minor.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        private static bool ContainsStage(List<StageProgress> stages, int type, int chapter, int main, int minor)
        {
            for (var i = 0; i < stages.Count; i++)
            {
                var stage = stages[i];
                if (stage.Type == type && stage.Chapter == chapter && stage.Main == main && stage.Minor == minor)
                {
                    return true;
                }
            }

            return false;
        }

        private void UpsertStage(int type, int chapter, int main, int minor, int score)
        {
            var stages = new List<StageProgress>(context.Save.Stages);
            for (var i = 0; i < stages.Count; i++)
            {
                if (stages[i].Type == type && stages[i].Chapter == chapter && stages[i].Main == main && stages[i].Minor == minor)
                {
                    stages[i].Score = Math.Max(stages[i].Score, score);
                    context.Save.Stages = stages.ToArray();
                    return;
                }
            }

            stages.Add(new StageProgress { Type = type, Chapter = chapter, Main = main, Minor = minor, Score = score });
            context.Save.Stages = stages.ToArray();
        }
    }
}

