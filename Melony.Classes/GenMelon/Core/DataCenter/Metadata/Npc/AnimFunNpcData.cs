using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Npc;

public class AnimFunNpcData : GenMelon.Core.DataCenter.Types.AnimFunData
{
	public List<GenMelon.Core.DataCenter.Metadata.Npc.NestedAnimFunNpcData> subAnimFunData { get; init; }
}
