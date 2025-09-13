using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Spell;

public class SpellStateData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Boolean preventsSpellCast { get; init; }
	public System.Boolean preventsFight { get; init; }
	public System.Boolean isSilent { get; init; }
	public System.Boolean cantBeMoved { get; init; }
	public System.Boolean cantBePushed { get; init; }
	public System.Boolean cantDealDamage { get; init; }
	public System.Boolean invulnerable { get; init; }
	public System.Boolean cantSwitchPosition { get; init; }
	public System.Boolean incurable { get; init; }
	public List<System.Int32> effectsIds { get; init; }
	public System.String icon { get; init; }
	public System.Int32 iconVisibilityMask { get; init; }
	public System.Boolean invulnerableMelee { get; init; }
	public System.Boolean invulnerableRange { get; init; }
	public System.Boolean cantTackle { get; init; }
	public System.Boolean cantBeTackled { get; init; }
	public System.Boolean displayTurnRemaining { get; init; }
	public System.Boolean isMainState { get; init; }
	public System.String m_name { get; init; }
}
