using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest;

public class AchievementRewardData {
	public System.Int32 id { get; init; }
	public System.Int32 achievementId { get; init; }
	public System.String criterions { get; init; }
	public System.Double kamasRatio { get; init; }
	public System.Double experienceRatio { get; init; }
	public System.Boolean kamasScaleWithPlayerLevel { get; init; }
	public List<System.Int32> itemsReward { get; init; }
	public List<System.UInt32> itemsQuantityReward { get; init; }
	public List<System.Int32> emotesReward { get; init; }
	public List<System.UInt32> spellsReward { get; init; }
	public List<System.UInt32> titlesReward { get; init; }
	public List<System.UInt32> ornamentsReward { get; init; }
	public List<System.UInt32> alterationsReward { get; init; }
	public System.Int64 guildPoints { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Quest.AchievementData m_achievement { get; init; }
}
