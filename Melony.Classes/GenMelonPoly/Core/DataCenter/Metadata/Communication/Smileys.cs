using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Communication;

public class Smileys {
	public System.Int16 id { get; init; }
	public System.Int32 order { get; init; }
	public System.String gfxId { get; init; }
	public System.Boolean forPlayers { get; init; }
	public List<System.String> triggers { get; init; }
	public System.Int32 referenceId { get; init; }
	public System.Int32 categoryId { get; init; }
}
