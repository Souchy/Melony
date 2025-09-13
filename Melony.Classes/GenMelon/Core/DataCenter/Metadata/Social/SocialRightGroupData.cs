using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Social;

public class SocialRightGroupData {
	public System.Int32 id { get; init; }
	public System.UInt32 nameId { get; init; }
	public System.Int32 order { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Social.SocialRightData> rights { get; init; }
	public System.String m_name { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Social.SocialRightData> m_sortedRightsByOrder { get; init; }
}
