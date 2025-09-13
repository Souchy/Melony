using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Item;

public class MemoizedValues {
	public System.String name { get; init; }
	public System.String undiacriticalName { get; init; }
	public System.String description { get; init; }
	public System.UInt32 weight { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Item.ItemTypeData type { get; init; }
}
