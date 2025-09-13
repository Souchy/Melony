using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Communication;

public class ChatChannels {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.String shortcut { get; init; }
	public System.String shortcutKey { get; init; }
	public System.Boolean isPrivate { get; init; }
	public System.Boolean allowObjects { get; init; }
	public System.String m_name { get; init; }
}
