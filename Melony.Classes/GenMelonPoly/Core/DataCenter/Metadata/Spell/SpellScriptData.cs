using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Spell;

public class SpellScriptData {
	public System.String rawParams { get; init; }
	public object m_params { get; init; }
	public GenMelonPoly.Core.DataCenter.Metadata.Enums.SpellScriptType type { get; init; }
	public System.UInt64 m_lastUpdatedVersion { get; init; }
	public object m_legacyMemoizedValues { get; init; }
}
