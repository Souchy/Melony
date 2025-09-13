using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Npc;

public class NpcData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedIntList> dialogMessages { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedIntList> dialogReplies { get; init; }
	public List<System.UInt32> actions { get; init; }
	public System.Int32 gender { get; init; }
	public System.String look { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Npc.AnimFunNpcData> animFunList { get; init; }
	public System.Boolean fastAnimsFun { get; init; }
	public System.Boolean tooltipVisible { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Npc.NpcDialogData> dialogData { get; init; }
	public System.Int32 defaultSkinId { get; init; }
	public System.String m_name { get; init; }
}
