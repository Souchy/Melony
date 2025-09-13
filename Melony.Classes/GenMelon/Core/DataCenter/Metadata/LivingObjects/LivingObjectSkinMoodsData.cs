using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.LivingObjects;

public class LivingObjectSkinMoodsData {
	public System.Int32 skinId { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedIntList> moods { get; init; }
}
