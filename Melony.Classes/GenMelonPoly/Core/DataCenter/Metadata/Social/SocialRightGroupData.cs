using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Social;

public class SocialRightGroupData {
	public System.Int32 id { get; init; }
	public System.UInt32 nameId { get; init; }
	public System.Int32 order { get; init; }
	public List<object> rights { get; init; }
	public System.String m_name { get; init; }
	public List<object> m_sortedRightsByOrder { get; init; }
}
