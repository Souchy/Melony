using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Ride;

public class PaddockGaugesData {
	public System.Int32 id { get; init; }
	public System.String name { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Ride.PaddockTierData> tierMaxValues { get; init; }
	public Dictionary<System.Int32, System.Int32> m_tierMaxValuesDictionary { get; init; }
}
