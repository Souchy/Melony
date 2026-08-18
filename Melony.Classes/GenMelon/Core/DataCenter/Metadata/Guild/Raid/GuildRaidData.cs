using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Guild.Raid;

public class GuildRaidData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 duration { get; init; }
	public System.Int32 playerHealth { get; init; }
	public System.Int32 minPlayers { get; init; }
	public System.Int32 maxPlayers { get; init; }
	public List<System.Int32> groups { get; init; }
	public List<System.Int32> goals { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Guild.Raid.GuildRaidsVariablesData> variables { get; init; }
	public System.Int32 maxScore { get; init; }
	public System.Int32 price { get; init; }
	public System.Boolean canFinish { get; init; }
	public System.Boolean canRestart { get; init; }
	public System.Int32 type { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
}
