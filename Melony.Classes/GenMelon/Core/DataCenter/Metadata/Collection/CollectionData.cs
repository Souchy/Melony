using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Collection;

public class CollectionData {
	public System.Int32 typeId { get; init; }
	public System.String name { get; init; }
	public System.String criterion { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Collection.CollectableData> collectables { get; init; }
}
