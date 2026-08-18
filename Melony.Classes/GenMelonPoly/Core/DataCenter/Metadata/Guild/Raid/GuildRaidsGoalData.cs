using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Guild.Raid;

public class GuildRaidsGoalData {
	public System.Int32 id { get; init; }
	public System.Int32 raidId { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 value { get; init; }
	public List<System.Int32> requisiteForDisplay { get; init; }
	public System.Boolean impactProgress { get; init; }
	public System.Int32 score { get; init; }
	public System.String m_name { get; init; }
}
