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
    [Union(16, typeof(RecruitDrawRequestPacket))]
    [Union(17, typeof(RecruitDrawResponsePacket))]
    [Union(18, typeof(ShopListRequestPacket))]
    [Union(19, typeof(ShopListResponsePacket))]
    [Union(20, typeof(ShopBuyRequestPacket))]
    [Union(21, typeof(ShopBuyResponsePacket))]
    [Union(22, typeof(SkinInfoRequestPacket))]
    [Union(23, typeof(SkinInfoResponsePacket))]
    [Union(24, typeof(SetSkinRequestPacket))]
    [Union(25, typeof(SetSkinResponsePacket))]
    [Union(26, typeof(AdminRequestPacket))]
    [Union(27, typeof(AdminResponsePacket))]
    [Union(28, typeof(ConfigSnapshotPacket))]
    [Union(29, typeof(PushPacket))]
    [Union(30, typeof(ErrorPacket))]
    [Union(31, typeof(PingRequestPacket))]
    [Union(32, typeof(PongResponsePacket))]
    [Union(33, typeof(GetStoreRequestPacket))]
    [Union(34, typeof(GetStoreResponsePacket))]
    [Union(35, typeof(GetModuleUnlockRequestPacket))]
    [Union(36, typeof(GetModuleUnlockResponsePacket))]
    [Union(37, typeof(RoleLevelUpRequestPacket))]
    [Union(38, typeof(RoleLevelUpResponsePacket))]
    [Union(39, typeof(ModifyTeamRequestPacket))]
    [Union(40, typeof(ShortcutTeamRequestPacket))]
    [Union(41, typeof(RenameTeamRequestPacket))]
    [Union(42, typeof(TeamOperationResponsePacket))]
    [Union(43, typeof(GetRoomsRequestPacket))]
    [Union(44, typeof(GetRoomsResponsePacket))]
    [Union(45, typeof(AssignRoomRequestPacket))]
    [Union(46, typeof(AssignRoomResponsePacket))]
    [Union(47, typeof(GetCockpitRequestPacket))]
    [Union(48, typeof(GetCockpitResponsePacket))]
    [Union(49, typeof(SetCockpitRequestPacket))]
    [Union(50, typeof(SetCockpitResponsePacket))]
    [Union(51, typeof(AskRoomRequestPacket))]
    [Union(52, typeof(AskRoomResponsePacket))]
    [Union(53, typeof(GetSettingsRequestPacket))]
    [Union(54, typeof(GetSettingsResponsePacket))]
    [Union(55, typeof(SetSettingRequestPacket))]
    [Union(56, typeof(SetSettingResponsePacket))]
    [Union(57, typeof(GetTaskTypesRequestPacket))]
    [Union(58, typeof(GetTaskTypesResponsePacket))]
    [Union(59, typeof(GetTaskListRequestPacket))]
    [Union(60, typeof(GetTaskListResponsePacket))]
    [Union(61, typeof(SignInfoRequestPacket))]
    [Union(62, typeof(SignInfoResponsePacket))]
    [Union(63, typeof(SignRequestPacket))]
    [Union(64, typeof(SignResponsePacket))]
    [Union(65, typeof(GetActivityTimesRequestPacket))]
    [Union(66, typeof(GetActivityTimesResponsePacket))]
    [Union(67, typeof(HeroBuyRequestPacket))]
    [Union(68, typeof(HeroBuyResponsePacket))]
    [Union(69, typeof(GetMailsRequestPacket))]
    [Union(70, typeof(GetMailsResponsePacket))]
    [Union(71, typeof(GetLimitActivityTimesRequestPacket))]
    [Union(72, typeof(GetLimitActivityTimesResponsePacket))]
    [Union(73, typeof(GetPublicRecruitInfoRequestPacket))]
    [Union(74, typeof(GetPublicRecruitInfoResponsePacket))]
    [Union(75, typeof(GetPlayerCenterDataRequestPacket))]
    [Union(76, typeof(GetPlayerCenterDataResponsePacket))]
    [MessagePackObject]
    public abstract partial class Packet
    {
        /// <summary>
        /// 数据包类型
        /// </summary>
        [Key(0)]
        public abstract string TypeId { get; set; }

        /// <summary>
        /// 数据包协议版本号
        /// </summary>
        [Key(1)]
        public int Version { get; set; }
    }
}

