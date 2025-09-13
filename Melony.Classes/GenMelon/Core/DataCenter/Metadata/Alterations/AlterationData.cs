using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Alterations;

public class AlterationData {
	public System.UInt32 id { get; init; }
	public System.UInt32 nameId { get; init; }
	public System.UInt32 descriptionId { get; init; }
	public System.UInt32 categoryId { get; init; }
	public System.UInt32 iconId { get; init; }
	public System.Boolean isVisible { get; init; }
	public System.String criterions { get; init; }
	public System.Boolean isWebDisplay { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Effect.EffectInstanceData> possibleEffects { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Alterations.AlterationCategoryData m_category { get; init; }
}
