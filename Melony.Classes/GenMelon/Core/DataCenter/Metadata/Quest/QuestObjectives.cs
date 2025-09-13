using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest;

public class QuestObjectives {
	public System.Int32 id { get; init; }
	public System.Int32 stepId { get; init; }
	public System.Int32 typeId { get; init; }
	public System.Int32 dialogId { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Quest.Objective.QuestObjectiveParameters parameters { get; init; }
	public SerializableNullVector2 coords { get; init; }
	public System.Int32 mapId { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Quest.QuestSteps m_questStep { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Quest.QuestObjectiveTypes m_questObjectiveType { get; init; }
	public System.String m_text { get; init; }
	public System.String m_dialog { get; init; }
}
