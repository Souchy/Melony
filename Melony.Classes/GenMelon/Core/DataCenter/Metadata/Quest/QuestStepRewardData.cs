using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest;

public class QuestStepRewardData {
	public System.Int32 id { get; init; }
	public System.Int32 stepId { get; init; }
	public System.Int32 levelMin { get; init; }
	public System.Int32 levelMax { get; init; }
	public System.Double kamasRatio { get; init; }
	public System.Double experienceRatio { get; init; }
	public System.Boolean kamasScaleWithPlayerLevel { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedUintList> itemsReward { get; init; }
	public List<System.UInt32> emotesReward { get; init; }
	public List<System.UInt32> jobsReward { get; init; }
	public List<System.UInt32> spellsReward { get; init; }
	public List<System.UInt32> titlesReward { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Quest.QuestStepData m_questStep { get; init; }
}
