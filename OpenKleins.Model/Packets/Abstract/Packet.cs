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
    [Union(31, typeof(PongResponsePacket))]
    [Union(32, typeof(GetStoreRequestPacket))]
    [Union(33, typeof(GetStoreResponsePacket))]
    [Union(34, typeof(GetModuleUnlockRequestPacket))]
    [Union(35, typeof(GetModuleUnlockResponsePacket))]
    [Union(36, typeof(RoleLevelUpRequestPacket))]
    [Union(37, typeof(RoleLevelUpResponsePacket))]
    [Union(38, typeof(ModifyTeamRequestPacket))]
    [Union(39, typeof(ShortcutTeamRequestPacket))]
    [Union(40, typeof(RenameTeamRequestPacket))]
    [Union(41, typeof(TeamOperationResponsePacket))]
    [Union(42, typeof(GetRoomsRequestPacket))]
    [Union(43, typeof(GetRoomsResponsePacket))]
    [Union(44, typeof(AssignRoomRequestPacket))]
    [Union(45, typeof(AssignRoomResponsePacket))]
    [Union(46, typeof(GetCockpitRequestPacket))]
    [Union(47, typeof(GetCockpitResponsePacket))]
    [Union(48, typeof(SetCockpitRequestPacket))]
    [Union(49, typeof(SetCockpitResponsePacket))]
    [Union(50, typeof(AskRoomRequestPacket))]
    [Union(51, typeof(AskRoomResponsePacket))]
    [Union(52, typeof(GetSettingsRequestPacket))]
    [Union(53, typeof(GetSettingsResponsePacket))]
    [Union(54, typeof(SetSettingRequestPacket))]
    [Union(55, typeof(SetSettingResponsePacket))]
    [Union(56, typeof(GetTaskTypesRequestPacket))]
    [Union(57, typeof(GetTaskTypesResponsePacket))]
    [Union(58, typeof(GetTaskListRequestPacket))]
    [Union(59, typeof(GetTaskListResponsePacket))]
    [Union(60, typeof(SignInfoRequestPacket))]
    [Union(61, typeof(SignInfoResponsePacket))]
    [Union(62, typeof(SignRequestPacket))]
    [Union(63, typeof(SignResponsePacket))]
    [Union(64, typeof(GetActivityTimesRequestPacket))]
    [Union(65, typeof(GetActivityTimesResponsePacket))]
    [Union(66, typeof(HeroBuyRequestPacket))]
    [Union(67, typeof(HeroBuyResponsePacket))]
    [Union(68, typeof(GetMailsRequestPacket))]
    [Union(69, typeof(GetMailsResponsePacket))]
    [Union(70, typeof(GetLimitActivityTimesRequestPacket))]
    [Union(71, typeof(GetLimitActivityTimesResponsePacket))]
    [Union(72, typeof(GetPublicRecruitInfoRequestPacket))]
    [Union(73, typeof(GetPublicRecruitInfoResponsePacket))]
    [Union(74, typeof(GetPlayerCenterDataRequestPacket))]
    [Union(75, typeof(GetPlayerCenterDataResponsePacket))]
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

