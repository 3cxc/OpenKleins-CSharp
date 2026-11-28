using OpenKleins.Model.DataStructures;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 招募卡池和抽取结果
    /// </summary>
    internal sealed class RecruitProvider
    {
        private readonly ProviderContext context;

        public RecruitProvider(ProviderContext context)
        {
            this.context = context;
        }

        public GetPublicRecruitInfoResponsePacket BuildPublicRecruitInfo()
        {
            var plans = new PublicRecruitPlanSummary[3];
            for (var i = 0; i < plans.Length; i++)
            {
                var index = i + 1;
                plans[i] = new PublicRecruitPlanSummary
                {
                    PlanId = (uint)index,
                    PlanState = 1,
                    PlanType = index == 1 ? 4u : 3u,
                    ExtraInput = 0,
                    RecruitPlaceId = (uint)(100 + index),
                    RecruitPlaceName = "访募点 " + index.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    PoolId = 1
                };
            }

            return new GetPublicRecruitInfoResponsePacket { Plans = plans };
        }

        public HeroBuyResponsePacket DrawRecruit(uint poolId, uint times)
        {
            var pools = BuildRecruitPools();
            RecruitPoolSummary? pool = null;
            for (var i = 0; i < pools.Length; i++)
            {
                if (pools[i].PoolId == (int)poolId)
                {
                    pool = pools[i];
                    break;
                }
            }

            var candidates = pool?.Roles ?? Array.Empty<uint>();
            if (candidates.Length == 0)
            {
                candidates = context.Resources.GetAllRoleIds();
            }

            if (candidates.Length == 0)
            {
                return new HeroBuyResponsePacket { PoolId = poolId };
            }

            var count = (int)Math.Clamp(times, 1u, 10u);
            var results = new List<RecruitRoleSummary>(count);
            var roles = new List<RoleState>(context.Save.Roles);

            for (var i = 0; i < count; i++)
            {
                var roleId = candidates[Random.Shared.Next(candidates.Length)];
                var existing = false;
                for (var r = 0; r < roles.Count; r++)
                {
                    if (roles[r].Id == roleId)
                    {
                        existing = true;
                        break;
                    }
                }

                if (!existing)
                {
                    roles.Add(new RoleState
                    {
                        Id = roleId,
                        Level = 1,
                        Exp = 0,
                        Strength = 0,
                        Potential = 0,
                        Ability = 1,
                        Skin = 0,
                        TalentRanks = new[] { 1 },
                        TalentSteps = new[] { 1 }
                    });
                }

                results.Add(new RecruitRoleSummary
                {
                    RoleId = roleId,
                    GainType = existing ? 1 : 0
                });
            }

            context.Save.Roles = roles.ToArray();
            context.SaveGame();
            return new HeroBuyResponsePacket
            {
                PoolId = poolId,
                Roles = results.ToArray()
            };
        }

        public RecruitPoolSummary[] BuildRecruitPools()
        {
            var pools = context.Resources.GetRows("dataconfig_recruit_pools");
            var poolRoles = context.Resources.GetRows("dataconfig_recruit_pool_role");
            var uiRows = context.Resources.GetRows("dataconfig_recruit_ui_config");
            var result = new List<RecruitPoolSummary>(pools.Length);

            for (var i = 0; i < pools.Length; i++)
            {
                var row = pools[i];
                var poolId = row.GetInt("pool_id", 0);
                if (poolId <= 0)
                {
                    continue;
                }

                // 只返回有对应 UI 配置且面板资源存在的卡池，避免加载不存在的 cardpool_default_*
                var paintType = string.Empty;
                for (var u = 0; u < uiRows.Length; u++)
                {
                    if (uiRows[u].GetInt("pool_id", 0) == poolId)
                    {
                        paintType = uiRows[u].GetString("paint_type", string.Empty);
                        break;
                    }
                }

                var validPaint = false;
                if (paintType.StartsWith("cardpool_default_", StringComparison.Ordinal))
                {
                    var paintSuffix = 0;
                    validPaint = int.TryParse(paintType.Substring("cardpool_default_".Length), out paintSuffix) &&
                                 paintSuffix >= 1 &&
                                 paintSuffix <= 18;
                }
                else if (paintType.StartsWith("cardpool_special_", StringComparison.Ordinal) ||
                         paintType.StartsWith("cardpool_restrict_", StringComparison.Ordinal))
                {
                    validPaint = true;
                }

                if (!validPaint)
                {
                    continue;
                }

                var poolType = row.GetInt("pool_type", 0);
                // 过滤常态联络(Normal=1), 只保留活动/定向等卡池
                if (poolType < 1 || poolType > 3 || poolType == 1)
                {
                    continue;
                }

                var roles = new List<uint>();
                var upRoles = ConfigReader.GetIntArray(row, "up_role");
                for (var r = 0; r < upRoles.Length; r++)
                {
                    if (upRoles[r] > 0)
                    {
                        roles.Add((uint)upRoles[r]);
                    }
                }

                // 合并卡池角色明细，避免卡池里只有一个角色
                for (var r = 0; r < poolRoles.Length; r++)
                {
                    if (poolRoles[r].GetInt("pool_id", 0) != poolId)
                    {
                        continue;
                    }

                    var roleId = poolRoles[r].GetInt("role_id", 0);
                    if (roleId > 0 && !roles.Contains((uint)roleId))
                    {
                        roles.Add((uint)roleId);
                    }
                }

                result.Add(new RecruitPoolSummary
                {
                    PoolType = poolType,
                    PoolId = poolId,
                    PoolName = row.GetString("pool_name", string.Empty),
                    StartTime = 0,
                    EndTime = 0,
                    Roles = roles.ToArray()
                });
            }

            return result.ToArray();
        }
    }
}

