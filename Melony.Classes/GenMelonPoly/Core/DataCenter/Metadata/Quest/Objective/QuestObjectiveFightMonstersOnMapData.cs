using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Quest.Objective;

public class QuestObjectiveFightMonstersOnMapData : GenMelonPoly.Core.DataCenter.Metadata.Quest.QuestObjectiveData
{
	public object m_monster { get; init; }
	public System.String m_mapDescriptionText { get; init; }
}
