using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Breach;

public class BreachDungeonModificatorData {
	public System.Int32 id { get; init; }
	public System.Int32 modificatorId { get; init; }
	public System.String criterion { get; init; }
	public System.Double additionalRewardPercent { get; init; }
	public System.Double score { get; init; }
	public System.Boolean isPositiveForPlayers { get; init; }
	public System.String tooltipBaseline { get; init; }
}
