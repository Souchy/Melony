using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Item;

public class RandomDropGroupData {
	public System.Int32 id { get; init; }
	public List<object> randomDropItems { get; init; }
	public System.Boolean displayChances { get; init; }
	public System.UInt32 m_groupWeight { get; init; }
}
