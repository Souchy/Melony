using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Characteristic;

public class CharacteristicCategoryData {
	public System.Int16 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 order { get; init; }
	public List<System.UInt32> characteristicIds { get; init; }
	public System.String m_name { get; init; }
}
