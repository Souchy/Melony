using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Appearance;

public class SkinSlotRuleData {
	public System.Int32 skinId { get; init; }
	public List<GenMelon.Metadata.Appearance.SkinSlotsRulesInfoData> slotRulesList { get; init; }
}
