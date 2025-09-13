using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.World;

public class MapsCoordinateData {
	public System.Int32 compressedCoords { get; init; }
	public List<System.Int64> mapIds { get; init; }
	public System.Int64 m_x { get; init; }
	public System.Int64 m_y { get; init; }
	public List<object> m_maps { get; init; }
}
