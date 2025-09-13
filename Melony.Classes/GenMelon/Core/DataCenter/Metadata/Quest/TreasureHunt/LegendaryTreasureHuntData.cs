using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest.TreasureHunt;

public class LegendaryTreasureHuntData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 level { get; init; }
	public System.UInt32 chestId { get; init; }
	public System.UInt32 monsterId { get; init; }
	public System.UInt32 mapItemId { get; init; }
	public System.Double xpRatio { get; init; }
	public System.String m_name { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Monster.MonsterData m_monster { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Item.ItemData m_chest { get; init; }
}
