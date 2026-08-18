using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Progression;

public class DofusProgressionStepData {
	public System.Int32 order { get; init; }
	public System.Int32 value { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Progression.DofusProgressionStepType type { get; init; }
	public System.Boolean hideObjectives { get; init; }
}
