using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Lobby;

public class LobbyTagData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public List<System.Int32> concurrentTags { get; init; }
	public System.String m_name { get; init; }
}
