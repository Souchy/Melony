using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Spell;

public class PreviewSpellZoneDescr {
	public System.UInt32 id { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Spell.SpellZoneDescr displayZoneDescr { get; init; }
	public System.Boolean isPreviewZoneHidden { get; init; }
	public System.String casterMask { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Spell.SpellZoneDescr activationZoneDescr { get; init; }
	public System.String activationMask { get; init; }
}
