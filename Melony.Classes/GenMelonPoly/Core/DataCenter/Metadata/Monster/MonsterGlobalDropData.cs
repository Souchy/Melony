using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Monster;

public class MonsterGlobalDropData {
	public System.Int32 objectId { get; init; }
	public System.Int32 alterationId { get; init; }
	public System.String receiverCriterion { get; init; }
	public System.Boolean disableDropModificator { get; init; }
	public System.Single minPercentDrop { get; init; }
	public System.Single maxPercentDrop { get; init; }
}
