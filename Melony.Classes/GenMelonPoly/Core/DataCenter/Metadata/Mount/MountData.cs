using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Mount;

public class MountData {
	public System.Int32 id { get; init; }
	public System.Int32 familyId { get; init; }
	public System.Int32 nameId { get; init; }
	public System.String look { get; init; }
	public System.Int32 certificateId { get; init; }
	public List<object> effects { get; init; }
	public System.String m_name { get; init; }
}
