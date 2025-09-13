using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Bonus;

public class BonusData {
	public System.Int32 id { get; init; }
	public GenMelonPoly.Core.DataCenter.Metadata.Bonus.BonusType type { get; init; }
	public System.Int32 amount { get; init; }
	public List<System.Int32> criterionsIds { get; init; }
}
