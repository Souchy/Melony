using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Document;

public class DocumentData {
	public System.Int32 id { get; init; }
	public System.Int32 typeId { get; init; }
	public System.Boolean showTitle { get; init; }
	public System.Boolean showBackgroundImage { get; init; }
	public System.String titleId { get; init; }
	public System.String authorId { get; init; }
	public System.String subTitleId { get; init; }
	public System.String contentId { get; init; }
	public System.String contentCSS { get; init; }
	public System.String clientProperties { get; init; }
	public System.String m_title { get; init; }
	public System.String m_author { get; init; }
	public System.String m_subTitle { get; init; }
	public System.String m_content { get; init; }
	public System.String[] m_pages { get; init; }
}
