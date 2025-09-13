using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Spell;

public class SpellScriptStageParams {
	public GenMelon.Core.DataCenter.Metadata.Spell.SpellScriptMainPortalsStageParams main { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Spell.SpellScriptPortalsStageParams portals { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Spell.SpellScriptMainPortalsStageParams postPortals { get; init; }
}
