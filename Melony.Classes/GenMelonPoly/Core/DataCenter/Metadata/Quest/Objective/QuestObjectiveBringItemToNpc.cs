using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Quest.Objective;

public class QuestObjectiveBringItemToNpc : GenMelonPoly.Core.DataCenter.Metadata.Quest.QuestObjectives
{
	public object m_npc { get; init; }
	public object m_item { get; init; }
}
