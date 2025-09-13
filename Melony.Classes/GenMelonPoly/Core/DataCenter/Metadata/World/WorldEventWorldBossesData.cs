using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.World;

public class WorldEventWorldBossesData {
	public List<System.Int32> monsterList { get; init; }
	public System.String criterion { get; init; }
	public List<System.Int32> mapList { get; init; }
	public List<System.Int32> subareaList { get; init; }
	public List<System.Int32> areaList { get; init; }
	public System.Boolean scoreGroupShared { get; init; }
	public System.Boolean scorePerDamage { get; init; }
	public System.Int32 scoreTotal { get; init; }
	public System.Int32 scoreRatio { get; init; }
	public System.Int32 scoreDayCount { get; init; }
	public System.Int32 id { get; init; }
	public System.Int32 worldEventId { get; init; }
	public System.String scoreCriterion { get; init; }
}
