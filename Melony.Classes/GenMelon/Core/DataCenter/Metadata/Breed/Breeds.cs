using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Breed;

public class Breeds {
	public System.Int32 id { get; init; }
	public System.String shortNameId { get; init; }
	public System.String longNameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.String gameplayDescriptionId { get; init; }
	public System.String gameplayClassDescriptionId { get; init; }
	public System.Int16 guideItemId { get; init; }
	public System.String maleLook { get; init; }
	public System.String femaleLook { get; init; }
	public System.Int32 creatureBonesId { get; init; }
	public System.Int32 maleArtwork { get; init; }
	public System.Int32 femaleArtwork { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedUintList> statsPointsForStrength { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedUintList> statsPointsForIntelligence { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedUintList> statsPointsForChance { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedUintList> statsPointsForAgility { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedUintList> statsPointsForVitality { get; init; }
	public List<GenMelon.Core.DataCenter.Types.WrappedUintList> statsPointsForWisdom { get; init; }
	public List<System.UInt32> breedSpellsId { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Breed.BreedRoleByBreed> breedRoles { get; init; }
	public List<System.UInt32> maleColors { get; init; }
	public List<System.UInt32> femaleColors { get; init; }
	public System.Int32 spawnMap { get; init; }
	public System.Int32 complexity { get; init; }
	public System.Int32 sortIndex { get; init; }
	public System.String m_shortName { get; init; }
	public System.String m_longName { get; init; }
	public System.String m_description { get; init; }
	public System.String m_gameplayDescription { get; init; }
	public System.String m_gameplayClassDescription { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Spell.SpellVariants> m_breedSpellVariants { get; init; }
	public List<System.Int32> m_spellsIds { get; init; }
}
