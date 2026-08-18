using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Spell;

public class SpellZoneParamOrder {
	public List<SpellZoneParameter> slots { get; init; }
	public System.Byte slotsCount { get; init; }
	public System.Byte defaultParam2 { get; init; }
	public System.Boolean isCustom { get; init; }
	public System.Boolean isPoint { get; init; }
}
