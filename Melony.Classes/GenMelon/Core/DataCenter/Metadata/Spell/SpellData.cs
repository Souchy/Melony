using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Spell;

public class SpellData {
	public GenMelon.Core.DataCenter.Metadata.Spell.SpellFlags m_flags { get; init; }
	public MemoizedValues m_memoizedValues { get; init; }
	public System.UInt16 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.UInt16 typeId { get; init; }
	public System.Byte order { get; init; }
	public System.String scriptParams { get; init; }
	public System.String scriptParamsCritical { get; init; }
	public System.Byte scriptId { get; init; }
	public System.Byte scriptIdCritical { get; init; }
	public System.Int16 iconId { get; init; }
	public List<System.UInt32> spellLevels { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Spell.BoundScriptUsageData> boundScriptUsageData { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Spell.BoundScriptUsageData> criticalHitBoundScriptUsageData { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Spell.SpellZoneDescr basePreviewZoneDescr { get; init; }
	public System.String adminName { get; init; }
	public System.Boolean m_isMemoized { get; init; }
	public object m_memoizedLock { get; init; }
	public System.Boolean m_isSpellLevelDataListInitialized { get; init; }
	public object m_spellLevelDataListLock { get; init; }
	public System.Boolean m_isSpellVariantInitialized { get; init; }
	public object m_spellVariantLock { get; init; }
}
