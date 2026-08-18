using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Guild.Raid;

public class GuildRaidsReward {
	public System.Int32 id { get; init; }
	public System.Int32 raidId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 kamas { get; init; }
	public System.Int32 experience { get; init; }
	public System.Int32 score { get; init; }
	public System.Int32 order { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Guild.Raid.GuildRaidsRewardsItemData> rewards { get; init; }
	public System.String m_description { get; init; }
}
