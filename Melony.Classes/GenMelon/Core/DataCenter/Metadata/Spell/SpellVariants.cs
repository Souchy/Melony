using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Spell;

public class SpellVariants {
	public System.Int32 id { get; init; }
	public System.Int32 breedId { get; init; }
	public List<System.UInt32> spellIds { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Spell.Spells> m_spells { get; init; }
}
