using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Guild.Raid;

public class GuildRaidsLaddersRewardData {
	public System.Int32 id { get; init; }
	public System.Int32 raidId { get; init; }
	public List<System.Int32> position { get; init; }
	public System.Int32 percentage { get; init; }
	public List<System.Int32> ornaments { get; init; }
	public List<System.Int32> titles { get; init; }
	public System.Int32 guildExperience { get; init; }
	public List<object> items { get; init; }
	public System.Int32 order { get; init; }
}
