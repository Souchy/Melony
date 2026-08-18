using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Guild.Raid;

public class GuildRaidsGroupData {
	public System.Int32 id { get; init; }
	public System.Int32 raidId { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 minPlayers { get; init; }
	public System.Int32 maxPlayers { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
}
