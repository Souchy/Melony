using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Item;

public class RandomDropGroupData {
	public System.Int32 id { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Item.RandomDropItemData> randomDropItems { get; init; }
	public System.Boolean displayChances { get; init; }
	public System.UInt32 m_groupWeight { get; init; }
}
