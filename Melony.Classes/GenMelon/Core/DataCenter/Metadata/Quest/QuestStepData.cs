using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest;

public class QuestStepData {
	public System.Int32 id { get; init; }
	public System.Int32 questId { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 dialogId { get; init; }
	public System.Int32 optimalLevel { get; init; }
	public System.Double duration { get; init; }
	public List<System.UInt32> objectiveIds { get; init; }
	public List<System.UInt32> rewardsIds { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Quest.QuestObjectiveData> m_questObjectives { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Npc.NpcMessageData m_dialog { get; init; }
}
