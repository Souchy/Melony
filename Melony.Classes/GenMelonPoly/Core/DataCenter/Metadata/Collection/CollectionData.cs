using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Collection;

public class CollectionData {
	public System.Int32 typeId { get; init; }
	public System.String name { get; init; }
	public System.String criterion { get; init; }
	public List<object> collectables { get; init; }
}
