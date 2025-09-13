using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.OptionalFeatures;

public class ProgressingAchievementStepData {
	public System.Int32 id { get; init; }
	public System.Int32 progressId { get; init; }
	public System.Int32 score { get; init; }
	public System.Boolean isCosmetic { get; init; }
	public System.Int32 achievementId { get; init; }
	public System.Boolean isBuyable { get; init; }
}
