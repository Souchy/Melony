using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Spell;

public class BoundScriptUsageData {
	public System.Int32 id { get; init; }
	public System.Int32 order { get; init; }
	public System.Int32 scriptId { get; init; }
	public List<System.UInt32> spellLevels { get; init; }
	public System.String criterion { get; init; }
	public System.String casterMask { get; init; }
	public System.String targetMask { get; init; }
	public System.String targetZone { get; init; }
	public System.String activationMask { get; init; }
	public System.String activationZone { get; init; }
	public System.Int32 random { get; init; }
	public System.Int32 randomGroup { get; init; }
	public System.Int32 sequenceGroup { get; init; }
	public System.Boolean isTargetTreatedAsCaster { get; init; }
	public System.Boolean areTargetsAffectedConcurrently { get; init; }
}
