using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.World;

public class WorldEventRewardData {
	public System.Int32 worldEventRewardId { get; init; }
	public System.String objects { get; init; }
	public System.String emotes { get; init; }
	public System.String spells { get; init; }
	public System.String titles { get; init; }
	public System.String ornaments { get; init; }
	public System.String rankingConditions { get; init; }
	public System.String criterions { get; init; }
	public System.Single experience { get; init; }
	public System.Single kamas { get; init; }
	public System.Int32 gameaction { get; init; }
	public System.Int32 guildPoints { get; init; }
	public System.Boolean isForTeam { get; init; }
	public System.Int32 order { get; init; }
	public List<ItemAndQuantity> m_itemsIdsAndQuantities { get; init; }
	public List<System.Int32> m_emotesIds { get; init; }
	public List<System.Int32> m_spellsIds { get; init; }
	public List<System.Int32> m_titlesIds { get; init; }
	public List<System.Int32> m_ornamentsIds { get; init; }
	public List<System.String> m_criterionsIds { get; init; }
}
