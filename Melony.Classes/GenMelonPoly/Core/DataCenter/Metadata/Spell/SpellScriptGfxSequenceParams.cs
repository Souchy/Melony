using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Spell;

public class SpellScriptGfxSequenceParams {
	public GenMelonPoly.Core.DataCenter.Metadata.Spell.ParallelExecutionEndPolicy endPolicy { get; init; }
	public List<object> gfxs { get; init; }
}
