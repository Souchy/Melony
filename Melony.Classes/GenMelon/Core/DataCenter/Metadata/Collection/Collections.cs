using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Collection;

public class Collections {
	public System.Int32 typeId { get; init; }
	public System.String name { get; init; }
	public System.String criterion { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Collection.Collectables> collectables { get; init; }
}
