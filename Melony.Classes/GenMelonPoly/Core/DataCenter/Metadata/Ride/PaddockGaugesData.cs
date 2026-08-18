using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Ride;

public class PaddockGaugesData {
	public System.Int32 id { get; init; }
	public System.String name { get; init; }
	public List<object> tierMaxValues { get; init; }
	public Dictionary<System.Int32, System.Int32> m_tierMaxValuesDictionary { get; init; }
}
