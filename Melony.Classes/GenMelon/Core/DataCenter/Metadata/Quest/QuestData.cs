using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest;

public class QuestData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 categoryId { get; init; }
	public System.Int32 repeatType { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Quest.QuestType type { get; init; }
	public System.Int32 repeatLimit { get; init; }
	public System.Boolean isDungeonQuest { get; init; }
	public System.Int32 levelMin { get; init; }
	public System.Int32 levelMax { get; init; }
	public List<System.UInt32> stepIds { get; init; }
	public System.Boolean isPartyQuest { get; init; }
	public System.String startCriterion { get; init; }
	public System.Boolean followable { get; init; }
	public System.Boolean isEvent { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Quest.NpcMapIdPairData> startPosition { get; init; }
	public System.String m_name { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Quest.QuestStepData> m_steps { get; init; }
}
