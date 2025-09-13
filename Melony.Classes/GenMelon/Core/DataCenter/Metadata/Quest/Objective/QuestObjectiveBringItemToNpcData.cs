using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest.Objective;

public class QuestObjectiveBringItemToNpcData : GenMelon.Core.DataCenter.Metadata.Quest.QuestObjectiveData
{
	public GenMelon.Core.DataCenter.Metadata.Npc.NpcData m_npc { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Item.ItemData m_item { get; init; }
}
