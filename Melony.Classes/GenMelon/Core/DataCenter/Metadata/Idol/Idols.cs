using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Idol;

public class Idols {
	public System.Int32 id { get; init; }
	public System.String description { get; init; }
	public System.Int32 categoryId { get; init; }
	public System.Int32 itemId { get; init; }
	public System.Boolean groupOnly { get; init; }
	public System.Int32 score { get; init; }
	public System.Int32 experienceBonus { get; init; }
	public System.Int32 dropBonus { get; init; }
	public System.Int32 spellPairId { get; init; }
	public List<System.Int32> synergyIdolsIds { get; init; }
	public List<System.Single> synergyIdolsCoeff { get; init; }
	public List<System.Int32> incompatibleMonsters { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Item.Items m_item { get; init; }
	public System.String m_name { get; init; }
}
