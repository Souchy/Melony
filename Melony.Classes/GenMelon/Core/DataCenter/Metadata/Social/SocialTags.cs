using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Social;

public class SocialTags {
	public System.Int32 id { get; init; }
	public System.Int32 typeId { get; init; }
	public System.UInt32 nameId { get; init; }
	public System.Int32 order { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Social.SocialTagsTypes m_type { get; init; }
	public System.String m_name { get; init; }
}
