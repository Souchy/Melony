using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Quest.Objective;

public class QuestObjectiveBringSoulToNpcData : GenMelonPoly.Core.DataCenter.Metadata.Quest.QuestObjectiveData
{
	public object m_npc { get; init; }
	public object m_monster { get; init; }
}
