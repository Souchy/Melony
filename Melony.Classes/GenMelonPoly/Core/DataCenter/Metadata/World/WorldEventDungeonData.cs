using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.World;

public class WorldEventDungeonData {
	public System.Int32 dungeonId { get; init; }
	public System.Int32 dungeonMapIdTeleport { get; init; }
	public System.Boolean scoreGroupShared { get; init; }
	public System.Boolean scorePerDamage { get; init; }
	public System.Int32 scorePerDungeon { get; init; }
	public System.Int32 id { get; init; }
	public System.Int32 worldEventId { get; init; }
	public System.String scoreCriterion { get; init; }
}
