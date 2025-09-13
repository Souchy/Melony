using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Spell;

public class SpellVariantData {
	public System.Int32 id { get; init; }
	public System.Int32 breedId { get; init; }
	public List<System.UInt32> spellIds { get; init; }
	public List<object> m_spells { get; init; }
}
