using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Guild.GuildMission;

public class GuildMissionData {
	public System.Int32 id { get; init; }
	public System.Int32 categoryId { get; init; }
	public System.Int32 superCategoryId { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 recommendedLevel { get; init; }
	public System.Int32 gradeId { get; init; }
	public System.Int32 activityPoint { get; init; }
	public System.Int32 token { get; init; }
	public List<System.Int32> objectives { get; init; }
	public System.Int32 rankId { get; init; }
	public System.String m_name { get; init; }
}
