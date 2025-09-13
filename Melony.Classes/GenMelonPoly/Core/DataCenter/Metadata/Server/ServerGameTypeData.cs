using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Server;

public class ServerGameTypeData {
	public System.Int32 id { get; init; }
	public System.Boolean selectableByPlayer { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 rulesId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.String m_name { get; init; }
}
