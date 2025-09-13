using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest.Objective;

public class QuestObjectiveFightMonstersOnMap : GenMelon.Core.DataCenter.Metadata.Quest.QuestObjectives
{
	public GenMelon.Core.DataCenter.Metadata.Monster.Monsters m_monster { get; init; }
	public System.String m_mapDescriptionText { get; init; }
}
