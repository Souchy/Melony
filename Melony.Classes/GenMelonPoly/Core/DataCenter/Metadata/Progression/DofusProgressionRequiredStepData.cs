using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Progression;

public class DofusProgressionRequiredStepData {
	public System.Int32 order { get; init; }
	public System.Int32 value { get; init; }
	public GenMelonPoly.Core.DataCenter.Metadata.Progression.DofusProgressionStepType type { get; init; }
	public System.Boolean hideObjectives { get; init; }
}
