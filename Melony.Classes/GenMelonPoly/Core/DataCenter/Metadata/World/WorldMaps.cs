using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.World;

public class WorldMaps {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 origineX { get; init; }
	public System.Int32 origineY { get; init; }
	public System.Single mapWidth { get; init; }
	public System.Single mapHeight { get; init; }
	public System.Boolean viewableEverywhere { get; init; }
	public System.Single minScale { get; init; }
	public System.Single maxScale { get; init; }
	public System.Single startScale { get; init; }
	public System.Int32 totalWidth { get; init; }
	public System.Int32 totalHeight { get; init; }
	public List<System.Single> zoom { get; init; }
	public System.Boolean visibleOnMap { get; init; }
}
