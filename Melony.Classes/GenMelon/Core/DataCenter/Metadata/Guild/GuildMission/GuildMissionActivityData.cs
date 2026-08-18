using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Guild.GuildMission;

public class GuildMissionActivityData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 level { get; init; }
	public System.Int32 recommendedPlayers { get; init; }
	public System.Int32 rerollCost { get; init; }
	public List<System.Int32> milestonesIds { get; init; }
	public System.String m_name { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Guild.GuildMission.GuildMissionMilestoneData> m_milestones { get; init; }
}
