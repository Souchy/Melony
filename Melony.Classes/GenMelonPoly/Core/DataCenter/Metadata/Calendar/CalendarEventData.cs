using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Calendar;

public class CalendarEventData {
	public System.Int32 id { get; init; }
	public System.Int32 categoryId { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.String criterion { get; init; }
	public System.Int32 recommendedLevel { get; init; }
	public System.String rewards { get; init; }
	public System.Int64 map { get; init; }
	public System.String picture { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
	public List<System.Int32> m_rewardsIds { get; init; }
}
