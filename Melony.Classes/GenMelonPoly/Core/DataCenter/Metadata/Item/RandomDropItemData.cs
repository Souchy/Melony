using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Item;

public class RandomDropItemData {
	public System.Int32 id { get; init; }
	public System.Int32 itemId { get; init; }
	public System.Double probability { get; init; }
	public System.Int32 minQuantity { get; init; }
	public System.Int32 maxQuantity { get; init; }
}
