using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Social;

public class SocialRightsGroup {
	public System.Int32 id { get; init; }
	public System.UInt32 nameId { get; init; }
	public System.Int32 order { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Social.SocialRights> rights { get; init; }
	public System.String m_name { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Social.SocialRights> m_sortedRightsByOrder { get; init; }
}
