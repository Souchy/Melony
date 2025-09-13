using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Item;

public class LegendaryPowerCategoryData {
	public System.Int32 id { get; init; }
	public System.String categoryName { get; init; }
	public System.Boolean categoryOverridable { get; init; }
	public List<System.Int32> categorySpells { get; init; }
}
