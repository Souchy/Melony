using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Social;

public class SocialTagData {
	public System.Int32 id { get; init; }
	public System.Int32 typeId { get; init; }
	public System.UInt32 nameId { get; init; }
	public System.Int32 order { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Social.SocialTagTypeData m_type { get; init; }
	public System.String m_name { get; init; }
}
