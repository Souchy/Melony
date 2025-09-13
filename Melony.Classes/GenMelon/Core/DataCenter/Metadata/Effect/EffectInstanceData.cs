using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Effect;

public class EffectInstanceData {
	public GenMelon.Core.DataCenter.Metadata.Effect.EffectInstanceFlags m_flags { get; init; }
	public System.Int32 effectUid { get; init; }
	public System.Int16 baseEffectId { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Effect.ActionId effectId { get; init; }
	public System.Int32 order { get; init; }
	public System.Int16 targetId { get; init; }
	public System.String targetMask { get; init; }
	public System.SByte duration { get; init; }
	public System.Single random { get; init; }
	public System.Int16 group { get; init; }
	public System.Int16 modificator { get; init; }
	public System.Byte dispellable { get; init; }
	public System.Byte delay { get; init; }
	public System.String triggers { get; init; }
	public System.SByte effectElement { get; init; }
	public System.Int16 spellId { get; init; }
	public System.Int32 effectTriggerDuration { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Spell.SpellZoneDescr zoneDescr { get; init; }
	public MemoizedValues m_memoizedValues { get; init; }
}
