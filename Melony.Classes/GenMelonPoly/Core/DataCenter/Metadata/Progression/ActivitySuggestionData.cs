using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Progression;

public class ActivitySuggestionData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 categoryId { get; init; }
	public System.UInt32 level { get; init; }
	public System.Int32 mapId { get; init; }
	public System.Boolean isLarge { get; init; }
	public System.Double startDate { get; init; }
	public System.Double endDate { get; init; }
	public System.String icon { get; init; }
	public System.Int32 iconCategoryId { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
}
