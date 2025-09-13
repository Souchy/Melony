using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Monster;

public class MonsterRaceData {
	public System.Int32 id { get; init; }
	public System.Int32 superRaceId { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 aggressiveZoneSize { get; init; }
	public System.Int32 aggressiveLevelDiff { get; init; }
	public System.String aggressiveImmunityCriterion { get; init; }
	public System.Int32 aggressiveAttackDelay { get; init; }
	public List<System.UInt32> monsters { get; init; }
	public System.String m_name { get; init; }
	public System.String m_unDiacriticalName { get; init; }
}
