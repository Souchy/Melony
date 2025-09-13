using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Spell;

public class SpellScriptGfxSequenceParams {
	public GenMelon.Core.DataCenter.Metadata.Spell.ParallelExecutionEndPolicy endPolicy { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Spell.SpellScriptGfxUsageParams> gfxs { get; init; }
}
