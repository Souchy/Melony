using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Monster;

public class MonsterGradeData {
	public GenMelon.Core.DataCenter.Metadata.Monster.MonsterBonusCharacteristicsData bonusCharacteristics { get; init; }
	public System.Int32 grade { get; init; }
	public System.UInt16 monsterId { get; init; }
	public System.UInt16 level { get; init; }
	public System.Int32 lifePoints { get; init; }
	public System.Int16 actionPoints { get; init; }
	public System.Int16 movementPoints { get; init; }
	public System.Int32 vitality { get; init; }
	public System.Int16 paDodge { get; init; }
	public System.Int16 pmDodge { get; init; }
	public System.UInt16 wisdom { get; init; }
	public System.Int16 earthResistance { get; init; }
	public System.Int16 airResistance { get; init; }
	public System.Int16 fireResistance { get; init; }
	public System.Int16 waterResistance { get; init; }
	public System.Int16 neutralResistance { get; init; }
	public System.Int32 gradeXp { get; init; }
	public System.Byte damageReflect { get; init; }
	public System.Byte hiddenLevel { get; init; }
	public System.UInt16 strength { get; init; }
	public System.UInt16 intelligence { get; init; }
	public System.UInt16 chance { get; init; }
	public System.UInt16 agility { get; init; }
	public System.Int32 startingSpellId { get; init; }
	public System.SByte bonusRange { get; init; }
}
