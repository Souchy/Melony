using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Item;

public class RandomDropGroups {
	public System.Int32 id { get; init; }
	public System.String name { get; init; }
	public System.String description { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Item.RandomDropItem> randomDropItems { get; init; }
	public System.Boolean displayContent { get; init; }
	public System.Boolean displayChances { get; init; }
	public System.UInt32 m_groupWeight { get; init; }
}
