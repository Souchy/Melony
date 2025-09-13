using UnityEngine;

namespace GenMelonPoly.Metadata.Appearance;

public class SkinSlotsRulesInfoData {
	public GenMelonPoly.Metadata.Enums.SkinSlotRuleType slotRuleType { get; init; }
	public System.Int32 slotRuleInfo { get; init; }
	public List<object> slotsRules { get; init; }
}
