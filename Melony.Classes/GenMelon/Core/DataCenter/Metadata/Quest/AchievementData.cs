using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest;

public class AchievementData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 categoryId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 iconId { get; init; }
	public System.Int32 points { get; init; }
	public System.Int32 level { get; init; }
	public System.Int32 order { get; init; }
	public System.Boolean accountLinked { get; init; }
	public List<System.Int32> objectiveIds { get; init; }
	public List<System.Int32> rewardIds { get; init; }
	public System.String m_name { get; init; }
	public System.String m_flatName { get; init; }
	public System.String m_description { get; init; }
	public System.String m_flatDescription { get; init; }
	public System.String m_challengeRegex { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Quest.AchievementCategoryData m_category { get; init; }
}
