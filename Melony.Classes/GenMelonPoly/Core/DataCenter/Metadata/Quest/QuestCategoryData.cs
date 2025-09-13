using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Quest;

public class QuestCategoryData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 order { get; init; }
	public List<System.UInt32> questIds { get; init; }
	public System.String m_name { get; init; }
	public List<object> m_quests { get; init; }
}
