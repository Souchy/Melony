using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Item;

public class ItemSetData {
	public System.Int32 id { get; init; }
	public List<System.UInt32> items { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Boolean bonusIsSecret { get; init; }
	public System.Boolean isCosmetic { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedEffectInstanceList> effects { get; init; }
	public System.String m_name { get; init; }
	public System.String m_undiacriticalName { get; init; }
}
