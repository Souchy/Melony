using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Misc;

public class ChoiceData {
	public System.Int32 id { get; init; }
	public System.UInt32 choiceNameId { get; init; }
	public System.Int32 parentId { get; init; }
	public System.Int32 duration { get; init; }
	public List<object> options { get; init; }
	public System.String m_choiceName { get; init; }
}
