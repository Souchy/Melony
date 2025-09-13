using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Item;

public class MemoizedValues {
	public System.String name { get; init; }
	public System.String undiacriticalName { get; init; }
	public System.String description { get; init; }
	public System.UInt32 weight { get; init; }
	public object type { get; init; }
}
