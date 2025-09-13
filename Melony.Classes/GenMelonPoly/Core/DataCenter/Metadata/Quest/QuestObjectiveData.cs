using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Quest;

public class QuestObjectiveData {
	public System.Int32 id { get; init; }
	public System.Int32 stepId { get; init; }
	public System.Int32 typeId { get; init; }
	public System.Int32 dialogId { get; init; }
	public object parameters { get; init; }
	public object coords { get; init; }
	public System.Int32 mapId { get; init; }
	public object m_questStep { get; init; }
	public object m_questObjectiveType { get; init; }
	public System.String m_text { get; init; }
	public System.String m_dialog { get; init; }
}
