using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Item;

public class ItemData {
	public GenMelon.Core.DataCenter.Metadata.Item.ItemFlags m_flags { get; init; }
	public System.Int32 id { get; init; }
	public System.UInt32 nameId { get; init; }
	public System.UInt16 typeId { get; init; }
	public System.UInt32 descriptionId { get; init; }
	public System.Int32 iconId { get; init; }
	public System.Byte level { get; init; }
	public System.UInt16 realWeight { get; init; }
	public System.Single price { get; init; }
	public System.Int16 itemSetId { get; init; }
	public System.String criterions { get; init; }
	public System.String criterionsTarget { get; init; }
	public System.UInt16 appearanceId { get; init; }
	public System.Boolean isColorable { get; init; }
	public System.Byte recipeSlots { get; init; }
	public List<System.UInt16> recipeIds { get; init; }
	public List<System.UInt16> dropMonsterIds { get; init; }
	public List<System.UInt16> dropTemporisMonsterIds { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Effect.EffectInstanceData> possibleEffects { get; init; }
	public List<System.UInt16> evolutiveEffectIds { get; init; }
	public List<System.UInt16> favoriteSubAreas { get; init; }
	public System.UInt16 favoriteSubAreasBonus { get; init; }
	public System.Int16 craftXpRatio { get; init; }
	public System.String craftVisibleCriterion { get; init; }
	public System.String craftConditionalCriterion { get; init; }
	public System.String craftFeasibleCriterion { get; init; }
	public System.String visibilityCriterion { get; init; }
	public System.Double recyclingNuggets { get; init; }
	public List<System.Int32> favoriteRecyclingSubareas { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedIntList> resourcesBySubarea { get; init; }
	public System.String importantNoticeId { get; init; }
	public MemoizedValues m_memoizedValues { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Item.ItemSetData m_data { get; init; }
}
