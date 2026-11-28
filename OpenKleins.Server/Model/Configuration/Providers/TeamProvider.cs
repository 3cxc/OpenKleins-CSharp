using OpenKleins.Model.DataStructures;

namespace OpenKleins.Server.Model.Configuration.Providers
{
    /// <summary>
    /// 编队数据和编队操作
    /// </summary>
    internal sealed class TeamProvider
    {
        private readonly ProviderContext context;
        private readonly RoleProvider roles;

        public TeamProvider(ProviderContext context, RoleProvider roles)
        {
            this.context = context;
            this.roles = roles;
        }

        public RoleSummary[] BuildTeamRoles(int groupIndex)
        {
            var team = FindTeam(groupIndex);
            if (team == null)
            {
                return Array.Empty<RoleSummary>();
            }

            var members = team.Members;
            var result = new RoleSummary[members.Length];
            for (var i = 0; i < members.Length; i++)
            {
                result[i] = roles.FindRole(members[i].RoleId);
            }

            return result;
        }

        public TeamSummary[] BuildTeams()
        {
            var source = context.Save.Teams;
            var teams = new TeamSummary[source.Length];
            for (var i = 0; i < source.Length; i++)
            {
                var members = new TeamMember[source[i].Members.Length];
                for (var m = 0; m < members.Length; m++)
                {
                    members[m] = new TeamMember
                    {
                        RoleId = source[i].Members[m].RoleId,
                        TalentId = source[i].Members[m].TalentId
                    };
                }

                teams[i] = new TeamSummary
                {
                    Index = source[i].Index,
                    Name = source[i].Name,
                    Members = members,
                    MaxMemberCount = 5
                };
            }

            return teams;
        }

        public TeamOperationResponsePacket ModifyTeam(ModifyTeamRequestPacket request)
        {
            var team = FindTeam(request.GroupIndex);
            if (team == null)
            {
                return new TeamOperationResponsePacket();
            }

            var members = new List<TeamMemberState>(team.Members);
            if (request.ModifyType == 0)
            {
                if (request.SlotIndex >= 0 && request.SlotIndex < members.Count)
                {
                    members.RemoveAt(request.SlotIndex);
                }
            }
            else
            {
                while (members.Count <= request.SlotIndex)
                {
                    members.Add(new TeamMemberState());
                }

                members[request.SlotIndex] = new TeamMemberState
                {
                    RoleId = request.HeroId,
                    TalentId = request.TalentId
                };
            }

            team.Members = members.ToArray();
            context.SaveGame();
            return new TeamOperationResponsePacket();
        }

        public TeamOperationResponsePacket ShortcutTeam(ShortcutTeamRequestPacket request)
        {
            var team = FindTeam(request.GroupIndex);
            if (team == null)
            {
                return new TeamOperationResponsePacket();
            }

            var source = request.Members ?? Array.Empty<TeamMember>();
            var members = new TeamMemberState[source.Length];
            for (var i = 0; i < members.Length; i++)
            {
                members[i] = new TeamMemberState
                {
                    RoleId = source[i].RoleId,
                    TalentId = source[i].TalentId
                };
            }

            team.Members = members;
            context.SaveGame();
            return new TeamOperationResponsePacket();
        }

        public TeamOperationResponsePacket RenameTeam(RenameTeamRequestPacket request)
        {
            var team = FindTeam(request.GroupIndex);
            if (team == null)
            {
                return new TeamOperationResponsePacket();
            }

            team.Name = request.Name ?? string.Empty;
            context.SaveGame();
            return new TeamOperationResponsePacket();
        }

        private TeamState? FindTeam(int groupIndex)
        {
            var wanted = groupIndex + 1;
            for (var i = 0; i < context.Save.Teams.Length; i++)
            {
                if (context.Save.Teams[i].Index == wanted)
                {
                    return context.Save.Teams[i];
                }
            }

            return null;
        }
    }
}

