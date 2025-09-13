using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest.Objective;

public class QuestObjectiveBringSoulToNpcData : GenMelon.Core.DataCenter.Metadata.Quest.QuestObjectiveData
{
	public GenMelon.Core.DataCenter.Metadata.Npc.NpcData m_npc { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Monster.MonsterData m_monster { get; init; }
}
