using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest;

public class AchievementCategoryData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 parentId { get; init; }
	public System.String icon { get; init; }
	public System.Int32 order { get; init; }
	public System.String color { get; init; }
	public List<System.UInt32> achievementIds { get; init; }
	public System.String visibilityCriterion { get; init; }
	public System.String m_name { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Quest.AchievementData> m_achievements { get; init; }
}
