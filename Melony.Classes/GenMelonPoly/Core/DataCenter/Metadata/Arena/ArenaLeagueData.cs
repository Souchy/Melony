using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Arena;

public class ArenaLeagueData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 ornamentId { get; init; }
	public System.String icon { get; init; }
	public System.String illus { get; init; }
	public System.Boolean isLastLeague { get; init; }
	public System.Int32 lowRatingBound { get; init; }
	public System.Int32 highRatingBound { get; init; }
	public System.String m_iconWithExtension { get; init; }
}
