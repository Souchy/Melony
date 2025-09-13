using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Monster;

public class CompanionCharacteristicData {
	public System.Int32 id { get; init; }
	public System.Int32 caracId { get; init; }
	public System.Int32 companionId { get; init; }
	public System.Int32 order { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedFloatList> statPerLevelRange { get; init; }
	public System.String m_name { get; init; }
}
