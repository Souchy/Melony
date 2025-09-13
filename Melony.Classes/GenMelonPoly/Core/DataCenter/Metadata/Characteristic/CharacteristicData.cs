using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Characteristic;

public class CharacteristicData {
	public System.Int32 id { get; init; }
	public System.String keyword { get; init; }
	public System.Int32 nameId { get; init; }
	public System.String asset { get; init; }
	public System.Int32 categoryId { get; init; }
	public System.Boolean visible { get; init; }
	public System.Int32 order { get; init; }
	public System.Int32 scaleFormulaId { get; init; }
	public System.Boolean upgradable { get; init; }
	public System.String m_name { get; init; }
}
