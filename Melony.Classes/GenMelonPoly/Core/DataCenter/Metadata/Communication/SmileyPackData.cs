using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Communication;

public class SmileyPackData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 order { get; init; }
	public List<System.UInt32> smileys { get; init; }
	public System.String m_name { get; init; }
}
