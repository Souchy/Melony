using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.World;

public class SubAreaData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 areaId { get; init; }
	public List<System.Int32> mapIds { get; init; }
	public GenMelon.Core.DataCenter.Types.Rectangle bounds { get; init; }
	public List<System.Int32> shape { get; init; }
	public System.Int32 customWorldMapId { get; init; }
	public System.UInt32 packId { get; init; }
	public System.UInt32 level { get; init; }
	public System.Boolean isConquestVillage { get; init; }
	public System.Boolean basicAccountAllowed { get; init; }
	public System.Boolean displayOnWorldMap { get; init; }
	public System.Boolean mountAutoTripAllowed { get; init; }
	public System.Boolean psiAllowed { get; init; }
	public List<System.UInt32> monsters { get; init; }
	public List<System.Int32> entranceMapIds { get; init; }
	public List<System.Int32> exitMapIds { get; init; }
	public System.Boolean capturable { get; init; }
	public List<System.UInt32> achievements { get; init; }
	public System.Int32 exploreAchievementId { get; init; }
	public List<System.Int32> harvestables { get; init; }
	public System.Int32 associatedZaapMapId { get; init; }
	public List<System.Int32> neighbors { get; init; }
	public System.Int32 dungeonId { get; init; }
	public System.String m_accentLessName { get; init; }
	public GenMelon.Core.DataCenter.Metadata.World.AreaData m_area { get; init; }
	public GenMelon.Core.DataCenter.Metadata.World.WorldMapData m_worldMap { get; init; }
	public GenMelon.Core.DataCenter.Types.Point m_center { get; init; }
	public System.String m_name { get; init; }
}
