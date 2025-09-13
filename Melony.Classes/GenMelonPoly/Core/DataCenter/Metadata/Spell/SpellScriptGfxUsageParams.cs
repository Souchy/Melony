using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Spell;

public class SpellScriptGfxUsageParams {
	public GenMelonPoly.Core.DataCenter.Metadata.Spell.SpellScriptGfxType type { get; init; }
	public System.Int32 gfxId { get; init; }
	public System.Int32 offsetX { get; init; }
	public System.Int32 offsetY { get; init; }
	public System.Single scaleX { get; init; }
	public System.Single scaleY { get; init; }
	public System.Int32 rotation { get; init; }
	public GenMelonPoly.Core.DataCenter.Metadata.Spell.ProjectileDirectionType directionType { get; init; }
	public System.Boolean isOriented { get; init; }
	public System.UInt32 speed { get; init; }
	public System.Single curvature { get; init; }
	public System.Boolean isCurveFollowed { get; init; }
	public System.Boolean isEntireSpellZone { get; init; }
	public System.Boolean isContainedInSpellZone { get; init; }
	public System.Int32 minScale { get; init; }
	public System.Int32 maxScale { get; init; }
	public System.Boolean isFromCaster { get; init; }
	public System.Boolean isToTarget { get; init; }
	public System.String casterAnimation { get; init; }
	public System.Boolean isCasterOriented { get; init; }
	public GenMelonPoly.Core.DataCenter.Metadata.Spell.ProjectileStrata strata { get; init; }
	public System.Int32 frameOffset { get; init; }
	public GenMelonPoly.Core.DataCenter.Metadata.Spell.GfxAnimationEndPolicy gfxAnimationEndPolicy { get; init; }
	public System.Int32 stagingId { get; init; }
	public System.Single stagingIntensity { get; init; }
	public System.Single stagingProgress { get; init; }
	public System.Boolean stagingIsBlocking { get; init; }
}
