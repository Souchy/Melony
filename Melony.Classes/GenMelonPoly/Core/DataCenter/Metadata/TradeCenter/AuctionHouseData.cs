using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.TradeCenter;

public class AuctionHouseData {
	public System.Int32 id { get; init; }
	public System.Int32 typeId { get; init; }
	public List<System.Int32> allowedQuantities { get; init; }
}
