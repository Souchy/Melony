using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest.Objective;

public class QuestObjectiveBringSoulToNpc : GenMelon.Core.DataCenter.Metadata.Quest.QuestObjectives
{
	public GenMelon.Core.DataCenter.Metadata.Npc.Npcs m_npc { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Monster.Monsters m_monster { get; init; }
}
