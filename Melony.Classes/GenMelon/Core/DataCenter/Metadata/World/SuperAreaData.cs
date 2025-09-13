using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.World;

public class SuperAreaData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 worldmapId { get; init; }
	public System.Boolean hasWorldMap { get; init; }
	public System.String m_name { get; init; }
	public System.String m_unDiacriticalName { get; init; }
	public GenMelon.Core.DataCenter.Metadata.World.WorldMapData m_worldMap { get; init; }
}
