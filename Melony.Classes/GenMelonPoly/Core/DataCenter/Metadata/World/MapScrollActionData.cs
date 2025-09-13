using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.World;

public class MapScrollActionData {
	public System.Int32 id { get; init; }
	public System.Boolean rightExists { get; init; }
	public System.Boolean bottomExists { get; init; }
	public System.Boolean leftExists { get; init; }
	public System.Boolean topExists { get; init; }
	public System.Int32 rightMapId { get; init; }
	public System.Int32 bottomMapId { get; init; }
	public System.Int32 leftMapId { get; init; }
	public System.Int32 topMapId { get; init; }
}
