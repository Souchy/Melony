using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.House;

public class HavenbagFurnitureData {
	public System.Int32 typeId { get; init; }
	public System.Int32 themeId { get; init; }
	public System.Int32 elementId { get; init; }
	public System.Int32 color { get; init; }
	public System.Int32 skillId { get; init; }
	public System.Int32 layerId { get; init; }
	public System.Boolean blocksMovement { get; init; }
	public System.Boolean isStackable { get; init; }
	public System.UInt32 cellsWidth { get; init; }
	public System.UInt32 cellsHeight { get; init; }
	public System.UInt32 order { get; init; }
	public System.Int32 gfxId { get; init; }
	public System.UInt32 height { get; init; }
	public System.Boolean horizontalSymmetry { get; init; }
	public UnityEngine.Vector2Int origin { get; init; }
	public UnityEngine.Vector2Int size { get; init; }
}
