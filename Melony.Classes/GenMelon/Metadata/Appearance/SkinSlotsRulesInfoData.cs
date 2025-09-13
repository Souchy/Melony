using UnityEngine;

namespace GenMelon.Metadata.Appearance;

public class SkinSlotsRulesInfoData {
	public GenMelon.Metadata.Enums.SkinSlotRuleType slotRuleType { get; init; }
	public System.Int32 slotRuleInfo { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Appearance.SlotRuleData> slotsRules { get; init; }
}
