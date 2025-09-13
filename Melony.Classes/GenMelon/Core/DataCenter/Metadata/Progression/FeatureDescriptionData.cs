using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Progression;

public class FeatureDescriptionData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 priority { get; init; }
	public System.Int32 parentId { get; init; }
	public List<System.Int32> children { get; init; }
	public System.String criterion { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Progression.FeatureImage> images { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
	public System.Boolean m_canBeDisplayed { get; init; }
}
