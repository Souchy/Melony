using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Spell;

public enum ParallelExecutionEndPolicy {
	Unknown = 0,
	WaitForFirstOne = 1,
	WaitForAll = 2,
	DontWait = 3,
}
