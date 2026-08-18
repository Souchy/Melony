using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Lobby;

public class LobbyTypeData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public List<System.Int32> tags { get; init; }
	public System.Int32 minMember { get; init; }
	public System.Int32 maxMember { get; init; }
	public System.String m_name { get; init; }
}
