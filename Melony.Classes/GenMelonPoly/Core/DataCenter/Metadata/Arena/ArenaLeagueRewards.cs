using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Arena;

public class ArenaLeagueRewards {
	public System.Int32 id { get; init; }
	public System.Int32 seasonId { get; init; }
	public System.Int32 leagueId { get; init; }
	public List<System.UInt32> titlesRewards { get; init; }
	public System.Boolean endSeasonRewards { get; init; }
}
