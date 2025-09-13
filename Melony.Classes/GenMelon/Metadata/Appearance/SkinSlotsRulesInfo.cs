using UnityEngine;

namespace GenMelon.Metadata.Appearance;

public class SkinSlotsRulesInfo {
	public GenMelon.Metadata.Enums.SkinSlotRuleType slotRuleType { get; init; }
	public System.Int32 slotRuleInfo { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Appearance.SlotRule> slotsRules { get; init; }
}
