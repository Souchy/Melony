using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Notification;

public class NotificationData {
	public System.Int32 id { get; init; }
	public System.String titleId { get; init; }
	public System.String messageId { get; init; }
	public System.Int32 iconId { get; init; }
	public System.Int32 typeId { get; init; }
	public System.String trigger { get; init; }
	public System.Boolean cantBeClosed { get; init; }
	public System.String m_title { get; init; }
	public System.String m_message { get; init; }
}
