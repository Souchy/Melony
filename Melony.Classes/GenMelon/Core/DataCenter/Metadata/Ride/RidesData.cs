using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Ride;

public class RidesData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 colorId { get; init; }
	public System.Int32 speciesId { get; init; }
	public System.Int32 generation { get; init; }
	public System.Int32 geneticWeight { get; init; }
	public System.Int32 linkedItemGid { get; init; }
	public System.Int32 extractionRewardQuantity { get; init; }
	public System.Int32 senileExtractionRewardQuantity { get; init; }
	public System.Int32 breedingTokenRewardQuantity { get; init; }
	public System.Int32 breedingExperienceRewardQuantity { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Ride.ParentsRelationData> parents { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Ride.BreedingRelationData> children { get; init; }
}
