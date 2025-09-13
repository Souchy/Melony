using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Spell;

public class PreviewSpellZoneDescr {
	public System.UInt32 id { get; init; }
	public object displayZoneDescr { get; init; }
	public System.Boolean isPreviewZoneHidden { get; init; }
	public System.String casterMask { get; init; }
	public object activationZoneDescr { get; init; }
	public System.String activationMask { get; init; }
}
