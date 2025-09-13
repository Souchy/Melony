using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest.Objective;

public class QuestObjectiveBringItemToNpc : GenMelon.Core.DataCenter.Metadata.Quest.QuestObjectives
{
	public GenMelon.Core.DataCenter.Metadata.Npc.Npcs m_npc { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Item.Items m_item { get; init; }
}
