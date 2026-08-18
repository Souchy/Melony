using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.World;

public class DungeonData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 optimalPlayerLevel { get; init; }
	public List<System.Int32> mapIds { get; init; }
	public System.Int32 entranceMapId { get; init; }
	public System.Int32 exitMapId { get; init; }
	public System.Int32 minLevel { get; init; }
	public System.Int32 difficulty { get; init; }
	public System.Boolean availableInAutomaticGroupSearch { get; init; }
	public System.Boolean availableInLobby { get; init; }
	public System.Boolean availableOnKeyring { get; init; }
	public List<object> requiredObjects { get; init; }
	public List<System.Int32> achievements { get; init; }
	public List<System.Int32> bosses { get; init; }
	public System.String m_name { get; init; }
}
