using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Spell;

public class SpellZoneDescr {
	public List<System.Int32> cellIds { get; init; }
	public GenMelonPoly.Metadata.Enums.SpellZoneShape shape { get; init; }
	public System.Byte param1 { get; init; }
	public System.Byte param2 { get; init; }
	public System.SByte damageDecreaseStepPercent { get; init; }
	public System.SByte maxDamageDecreaseApplyCount { get; init; }
	public System.Boolean isStopAtTarget { get; init; }
	public System.Boolean forcedDirection { get; init; }
	public System.Boolean includeCarried { get; init; }
	public System.Boolean onlyAffectIfInSightLine { get; init; }
}
