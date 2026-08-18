using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Spell;

public class SpellLevelData {
	public GenMelon.Core.DataCenter.Metadata.Spell.SpellLevelFlags m_flags { get; init; }
	public System.Int32 id { get; init; }
	public System.Int32 spellId { get; init; }
	public System.Int32 grade { get; init; }
	public System.UInt16 spellBreed { get; init; }
	public System.Int16 apCost { get; init; }
	public System.Byte minRange { get; init; }
	public System.Byte range { get; init; }
	public System.Int16 criticalHitProbability { get; init; }
	public System.SByte maxStack { get; init; }
	public System.SByte maxCastPerTurn { get; init; }
	public System.Byte maxCastPerTarget { get; init; }
	public System.Byte maxGlobalCastPerTurn { get; init; }
	public System.Byte maxGlobalCastPerTarget { get; init; }
	public System.Byte minCastInterval { get; init; }
	public System.SByte initialCooldown { get; init; }
	public System.SByte globalCooldown { get; init; }
	public System.Int16 minPlayerLevel { get; init; }
	public System.String statesCriterion { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Effect.Instance.EffectInstanceDice> effects { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Effect.Instance.EffectInstanceDice> criticalEffect { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Spell.PreviewSpellZoneDescr> previewZones { get; init; }
}
