using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest.Objective;

public class QuestObjectiveFightMonstersOnMapData : GenMelon.Core.DataCenter.Metadata.Quest.QuestObjectiveData
{
	public GenMelon.Core.DataCenter.Metadata.Monster.MonsterData m_monster { get; init; }
	public System.String m_mapDescriptionText { get; init; }
}
