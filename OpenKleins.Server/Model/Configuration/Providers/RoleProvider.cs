using OpenKleins.Model.DataStructures;
using OpenKleins.Server.Model.Logging;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 角色资料和皮肤数据
    /// </summary>
    internal sealed class RoleProvider
    {
        private readonly ProviderContext context;

        public RoleProvider(ProviderContext context)
        {
            this.context = context;
        }

        public RoleSummary[] BuildRoles()
        {
            var roles = context.Save.Roles;
            var result = new RoleSummary[roles.Length];
            for (var i = 0; i < roles.Length; i++)
            {
                result[i] = ToRoleSummary(roles[i]);
            }

            return result;
        }

        public RoleSummary FindRole(uint roleId)
        {
            for (var i = 0; i < context.Save.Roles.Length; i++)
            {
                if (context.Save.Roles[i].Id == roleId)
                {
                    return ToRoleSummary(context.Save.Roles[i]);
                }
            }

            return new RoleSummary { Id = roleId };
        }

        public static RoleSummary ToRoleSummary(RoleState role)
        {
            return new RoleSummary
            {
                Id = role.Id,
                Level = role.Level,
                Exp = role.Exp,
                Strength = role.Strength,
                Potential = role.Potential,
                Ability = role.Ability,
                Skin = role.Skin,
                TalentRanks = role.TalentRanks,
                TalentSteps = role.TalentSteps
            };
        }

        public SkinEntry[] BuildSkins()
        {
            if (context.Save.Skins.Length > 0)
            {
                var owned = new SkinEntry[context.Save.Skins.Length];
                for (var i = 0; i < context.Save.Skins.Length; i++)
                {
                    owned[i] = new SkinEntry
                    {
                        RoleId = context.Save.Skins[i].RoleId,
                        SkinId = context.Save.Skins[i].SkinId
                    };
                }

                return owned;
            }

            var fallback = new SkinEntry[context.Save.Roles.Length];
            for (var i = 0; i < context.Save.Roles.Length; i++)
            {
                fallback[i] = new SkinEntry
                {
                    RoleId = context.Save.Roles[i].Id,
                    SkinId = context.Save.Roles[i].Skin
                };
            }

            return fallback;
        }

        public bool SetSkin(uint roleId, uint skinId)
        {
            for (var i = 0; i < context.Save.Roles.Length; i++)
            {
                if (context.Save.Roles[i].Id != roleId)
                {
                    continue;
                }

                context.Save.Roles[i].Skin = skinId;
                UpsertSkin(roleId, skinId);
                context.SaveGame();
                return true;
            }

            return false;
        }

        public RoleLevelUpResponsePacket LevelUpRole(uint roleId, int materialCount)
        {
            for (var i = 0; i < context.Save.Roles.Length; i++)
            {
                if (context.Save.Roles[i].Id != roleId)
                {
                    continue;
                }

                if (context.Save.Roles[i].Level < 40)
                {
                    // 普通升级只消耗少量材料，升 1 级；最高等级按钮会发送大量材料，直接升满
                    context.Save.Roles[i].Level = materialCount >= 10 ? 40 : context.Save.Roles[i].Level + 1;
                    context.Save.Roles[i].Exp = 0;
                    context.SaveGame();
                }

                return new RoleLevelUpResponsePacket
                {
                    Role = ToRoleSummary(context.Save.Roles[i]),
                    Items = Array.Empty<StoreItemSummary>()
                };
            }

            return new RoleLevelUpResponsePacket { Role = new RoleSummary { Id = roleId } };
        }

        public bool UnlockAllRoles()
        {
            var ids = context.Resources.GetAllRoleIds();
            Log.Print("unlock roles from config: " + ids.Length.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (ids.Length == 0)
            {
                ids = new uint[] { 1001, 1002, 1003, 1004, 1005 };
            }

            var roles = new List<RoleState>(context.Save.Roles);
            for (var i = 0; i < ids.Length; i++)
            {
                if (ContainsRole(roles, ids[i]))
                {
                    continue;
                }

                roles.Add(new RoleState
                {
                    Id = ids[i],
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

            for (var i = 0; i < roles.Count; i++)
            {
                if (roles[i].TalentRanks == null || roles[i].TalentRanks.Length == 0)
                {
                    roles[i].TalentRanks = new[] { 1 };
                    roles[i].TalentSteps = new[] { 1 };
                }
            }

            context.Save.Roles = roles.ToArray();
            context.SaveGame();
            return true;
        }

        private void UpsertSkin(uint roleId, uint skinId)
        {
            var skins = new List<SkinState>(context.Save.Skins);
            for (var i = 0; i < skins.Count; i++)
            {
                if (skins[i].RoleId == roleId && skins[i].SkinId == skinId)
                {
                    return;
                }
            }

            skins.Add(new SkinState { RoleId = roleId, SkinId = skinId });
            context.Save.Skins = skins.ToArray();
        }

        private static bool ContainsRole(List<RoleState> roles, uint roleId)
        {
            for (var i = 0; i < roles.Count; i++)
            {
                if (roles[i].Id == roleId)
                {
                    return true;
                }
            }

            return false;
        }
    }
}

