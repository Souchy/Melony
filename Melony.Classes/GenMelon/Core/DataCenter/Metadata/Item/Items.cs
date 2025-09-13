using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Item;

public class Items {
	public GenMelon.Core.DataCenter.Metadata.Item.ItemFlags m_flags { get; init; }
	public System.UInt16 id { get; init; }
	public System.UInt32 nameId { get; init; }
	public System.UInt16 typeId { get; init; }
	public System.UInt32 descriptionId { get; init; }
	public System.Int32 iconId { get; init; }
	public System.Byte level { get; init; }
	public System.UInt16 realWeight { get; init; }
	public System.SByte useAnimationId { get; init; }
	public System.Single price { get; init; }
	public System.Int16 itemSetId { get; init; }
	public System.String criteria { get; init; }
	public System.String criteriaTarget { get; init; }
	public System.UInt16 appearanceId { get; init; }
	public System.Boolean isColorable { get; init; }
	public System.Byte recipeSlots { get; init; }
	public List<System.UInt16> recipeIds { get; init; }
	public List<System.UInt16> dropMonsterIds { get; init; }
	public List<System.UInt16> dropTemporisMonsterIds { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Effect.EffectInstance> possibleEffects { get; init; }
	public List<System.UInt16> evolutiveEffectIds { get; init; }
	public List<System.UInt16> favoriteSubAreas { get; init; }
	public System.UInt16 favoriteSubAreasBonus { get; init; }
	public System.Int16 craftXpRatio { get; init; }
	public System.String craftVisible { get; init; }
	public System.String craftConditional { get; init; }
	public System.String craftFeasible { get; init; }
	public System.String visibility { get; init; }
	public System.Single recyclingNuggets { get; init; }
	public List<System.Int32> favoriteRecyclingSubareas { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedIntList> resourcesBySubarea { get; init; }
	public System.String importantNoticeId { get; init; }
	public System.String changeVersion { get; init; }
	public System.Double tooltipExpirationDate { get; init; }
	public MemoizedValues m_memoizedValues { get; init; }
}
