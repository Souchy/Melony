using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.World;

public class AreaData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 superAreaId { get; init; }
	public System.Boolean containHouses { get; init; }
	public System.Boolean containPaddocks { get; init; }
	public GenMelon.Core.DataCenter.Types.Rectangle bounds { get; init; }
	public System.Int32 worldmapId { get; init; }
	public List<System.Int32> subareaIds { get; init; }
	public System.Boolean hasWorldMap { get; init; }
	public System.Boolean hasSuggestion { get; init; }
	public System.String m_unDiacriticalName { get; init; }
	public System.String m_name { get; init; }
	public GenMelon.Core.DataCenter.Metadata.World.WorldMapData m_worldMap { get; init; }
	public GenMelon.Core.DataCenter.Metadata.World.SuperAreaData m_superArea { get; init; }
}
