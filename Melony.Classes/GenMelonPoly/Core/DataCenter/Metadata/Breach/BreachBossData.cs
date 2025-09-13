using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Breach;

public class BreachBossData {
	public System.Int32 id { get; init; }
	public System.Int32 monsterId { get; init; }
	public System.Int32 category { get; init; }
	public System.String apparitionCriterion { get; init; }
	public System.String accessCriterion { get; init; }
	public List<System.Int32> incompatibleBosses { get; init; }
	public System.Int32 rewardId { get; init; }
}
