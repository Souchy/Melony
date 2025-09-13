using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Appearance;

public class SkinPositions {
	public System.Int32 id { get; init; }
	public List<object> transformation { get; init; }
	public List<System.String> clip { get; init; }
	public List<System.UInt32> skin { get; init; }
}
