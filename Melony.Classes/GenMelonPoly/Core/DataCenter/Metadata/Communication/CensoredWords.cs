using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Communication;

public class CensoredWords {
	public System.Int32 id { get; init; }
	public System.Int32 listId { get; init; }
	public System.String language { get; init; }
	public System.String word { get; init; }
	public System.Boolean deepLooking { get; init; }
}
