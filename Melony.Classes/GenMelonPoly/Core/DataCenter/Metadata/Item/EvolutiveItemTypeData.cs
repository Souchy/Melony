using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Item;

public class EvolutiveItemTypeData {
	public System.Int32 id { get; init; }
	public System.Int32 maxLevel { get; init; }
	public System.Double experienceBoost { get; init; }
	public List<System.Int32> experienceByLevel { get; init; }
}
