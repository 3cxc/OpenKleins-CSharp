using MessagePack;
using OpenKleins.Model.Packets.Client;
using OpenKleins.Model.Packets.Server;

namespace OpenKleins.Model.Packets.Abstract
{
    /// <summary>
    /// 所有数据包的基类
    /// </summary>
    [Union(0, typeof(HelloRequestPacket))]
    [Union(1, typeof(HelloResponsePacket))]
    [Union(2, typeof(LoginRequestPacket))]
    [Union(3, typeof(LoginResponsePacket))]
    [Union(4, typeof(GetRolesRequestPacket))]
    [Union(5, typeof(GetRolesResponsePacket))]
    [Union(6, typeof(GetTeamsRequestPacket))]
    [Union(7, typeof(GetTeamsResponsePacket))]
    [Union(8, typeof(GetStagesRequestPacket))]
    [Union(9, typeof(GetStagesResponsePacket))]
    [Union(10, typeof(StageStartRequestPacket))]
    [Union(11, typeof(StageStartResponsePacket))]
    [Union(12, typeof(StageFinishRequestPacket))]
    [Union(13, typeof(StageFinishResponsePacket))]
    [Union(14, typeof(RecruitInfoRequestPacket))]
    [Union(15, typeof(RecruitInfoResponsePacket))]
    [Union(16, typeof(ConfigSnapshotPacket))]
    [Union(17, typeof(ErrorPacket))]
    [Union(18, typeof(GetStoreRequestPacket))]
    [Union(19, typeof(GetStoreResponsePacket))]
    [Union(20, typeof(GetModuleUnlockRequestPacket))]
    [Union(21, typeof(GetModuleUnlockResponsePacket))]
    [Union(22, typeof(RoleLevelUpRequestPacket))]
    [Union(23, typeof(RoleLevelUpResponsePacket))]
    [Union(24, typeof(ModifyTeamRequestPacket))]
    [Union(25, typeof(ShortcutTeamRequestPacket))]
    [Union(26, typeof(RenameTeamRequestPacket))]
    [Union(27, typeof(TeamOperationResponsePacket))]
    [Union(28, typeof(GetRoomsRequestPacket))]
    [Union(29, typeof(GetRoomsResponsePacket))]
    [Union(30, typeof(AssignRoomRequestPacket))]
    [Union(31, typeof(AssignRoomResponsePacket))]
    [Union(32, typeof(GetCockpitRequestPacket))]
    [Union(33, typeof(GetCockpitResponsePacket))]
    [Union(34, typeof(SetCockpitRequestPacket))]
    [Union(35, typeof(SetCockpitResponsePacket))]
    [Union(36, typeof(AskRoomRequestPacket))]
    [Union(37, typeof(AskRoomResponsePacket))]
    [Union(38, typeof(GetSettingsRequestPacket))]
    [Union(39, typeof(GetSettingsResponsePacket))]
    [Union(40, typeof(SetSettingRequestPacket))]
    [Union(41, typeof(SetSettingResponsePacket))]
    [Union(42, typeof(GetTaskTypesRequestPacket))]
    [Union(43, typeof(GetTaskTypesResponsePacket))]
    [Union(44, typeof(GetTaskListRequestPacket))]
    [Union(45, typeof(GetTaskListResponsePacket))]
    [Union(46, typeof(GetActivityTimesRequestPacket))]
    [Union(47, typeof(GetActivityTimesResponsePacket))]
    [Union(48, typeof(HeroBuyRequestPacket))]
    [Union(49, typeof(HeroBuyResponsePacket))]
    [Union(50, typeof(GetMailsRequestPacket))]
    [Union(51, typeof(GetMailsResponsePacket))]
    [Union(52, typeof(GetLimitActivityTimesRequestPacket))]
    [Union(53, typeof(GetLimitActivityTimesResponsePacket))]
    [Union(54, typeof(GetPublicRecruitInfoRequestPacket))]
    [Union(55, typeof(GetPublicRecruitInfoResponsePacket))]
    [Union(56, typeof(GetPlayerCenterDataRequestPacket))]
    [Union(57, typeof(GetPlayerCenterDataResponsePacket))]
    [MessagePackObject]
    public abstract partial class Packet
    {

    }
}

