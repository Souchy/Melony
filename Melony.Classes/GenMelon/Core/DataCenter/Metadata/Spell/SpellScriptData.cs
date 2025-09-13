using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Spell;

public class SpellScriptData {
	public System.String rawParams { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Spell.SpellScriptStageParams m_params { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Enums.SpellScriptType type { get; init; }
	public System.UInt64 m_lastUpdatedVersion { get; init; }
	public LegacyMemoizedValues m_legacyMemoizedValues { get; init; }
}
