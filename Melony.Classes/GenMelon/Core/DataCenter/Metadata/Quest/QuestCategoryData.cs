using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Quest;

public class QuestCategoryData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 order { get; init; }
	public List<System.UInt32> questIds { get; init; }
	public System.String m_name { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Quest.QuestData> m_quests { get; init; }
}
