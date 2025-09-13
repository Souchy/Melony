using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Communication;

public class NamingRuleData {
	public System.Int32 id { get; init; }
	public System.Int32 minLength { get; init; }
	public System.Int32 maxLength { get; init; }
	public System.String regexp { get; init; }
}
