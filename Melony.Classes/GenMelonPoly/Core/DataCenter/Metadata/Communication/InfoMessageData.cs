using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Communication;

public class InfoMessageData {
	public System.UInt32 typeId { get; init; }
	public System.UInt32 messageId { get; init; }
	public System.UInt32 textId { get; init; }
	public System.String m_text { get; init; }
}
