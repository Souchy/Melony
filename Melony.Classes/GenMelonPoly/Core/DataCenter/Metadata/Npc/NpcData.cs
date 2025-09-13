using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Npc;

public class NpcData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public List<object> dialogMessages { get; init; }
	public List<object> dialogReplies { get; init; }
	public List<System.UInt32> actions { get; init; }
	public System.Int32 gender { get; init; }
	public System.String look { get; init; }
	public List<object> animFunList { get; init; }
	public System.Boolean fastAnimsFun { get; init; }
	public System.Boolean tooltipVisible { get; init; }
	public List<object> dialogData { get; init; }
	public System.Int32 defaultSkinId { get; init; }
	public System.String m_name { get; init; }
}
