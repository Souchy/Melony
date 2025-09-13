using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Item;

public class Weapons : GenMelonPoly.Core.DataCenter.Metadata.Item.Items
{
	public System.Int32 criticalFailureProbability { get; init; }
	public System.Int32 criticalHitBonus { get; init; }
	public System.Int32 minRange { get; init; }
	public System.Int32 criticalHitProbability { get; init; }
	public System.Int32 range { get; init; }
	public System.Boolean castInLine { get; init; }
	public System.Int32 apCost { get; init; }
	public System.Boolean castInDiagonal { get; init; }
	public System.Boolean castTestLos { get; init; }
	public System.Int32 maxCastPerTurn { get; init; }
}
