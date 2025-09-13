using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.ExternalNotification;

public class ExternalNotificationData {
	public System.Int32 id { get; init; }
	public System.Int32 categoryId { get; init; }
	public System.Int32 iconId { get; init; }
	public System.Int32 colorId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Boolean defaultEnable { get; init; }
	public System.Boolean defaultSound { get; init; }
	public System.Boolean defaultMultiAccount { get; init; }
	public System.Boolean defaultNotify { get; init; }
	public System.String name { get; init; }
	public System.String messageId { get; init; }
	public System.String m_message { get; init; }
	public System.String m_description { get; init; }
}
