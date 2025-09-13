using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Effect;

public class EvolutiveEffectData {
	public System.Int32 id { get; init; }
	public System.Int32 actionId { get; init; }
	public System.Int32 targetId { get; init; }
	public List<object> progressionPerLevelRange { get; init; }
}
