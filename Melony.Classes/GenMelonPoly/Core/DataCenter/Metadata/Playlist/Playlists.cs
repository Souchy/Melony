using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Playlist;

public class Playlists {
	public System.Int32 id { get; init; }
	public System.Int32 type { get; init; }
	public List<object> sounds { get; init; }
	public System.Boolean startRandom { get; init; }
	public System.Boolean startRandomOnce { get; init; }
	public System.Int32 crossfadeDuration { get; init; }
	public System.Boolean random { get; init; }
}
