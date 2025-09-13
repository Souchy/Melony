using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Mount;

public class MountData {
	public System.Int32 id { get; init; }
	public System.Int32 familyId { get; init; }
	public System.Int32 nameId { get; init; }
	public System.String look { get; init; }
	public System.Int32 certificateId { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Effect.EffectInstanceData> effects { get; init; }
	public System.String m_name { get; init; }
}
