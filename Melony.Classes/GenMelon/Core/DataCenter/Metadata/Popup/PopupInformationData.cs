using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Popup;

public class PopupInformationData {
	public System.Int32 id { get; init; }
	public System.Int32 parentId { get; init; }
	public System.String titleId { get; init; }
	public System.String headerId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.String illuName { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Popup.PopupButtonData> buttons { get; init; }
	public System.String criterion { get; init; }
	public System.Int32 cacheType { get; init; }
	public System.Boolean autoTrigger { get; init; }
	public System.String m_title { get; init; }
	public System.String m_description { get; init; }
}
