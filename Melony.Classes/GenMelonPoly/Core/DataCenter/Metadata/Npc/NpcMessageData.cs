using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Npc;

public class NpcMessageData {
	public System.Int32 id { get; init; }
	public System.String messageId { get; init; }
	public List<System.String> messageParams { get; init; }
	public System.Int32 messageSkinId { get; init; }
	public System.Int32 messageBubblePosition { get; init; }
	public System.Int32 messageNpcMoodId { get; init; }
	public System.String m_message { get; init; }
}
