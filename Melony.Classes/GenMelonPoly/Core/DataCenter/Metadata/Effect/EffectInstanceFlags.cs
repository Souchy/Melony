using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Effect;

public enum EffectInstanceFlags {
	VisibleInTooltip = 1,
	VisibleInBuffUi = 2,
	VisibleInFightLog = 4,
	VisibleOnTerrain = 8,
	ForClientOnly = 16,
	Trigger = 32,
}
