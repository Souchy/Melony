using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Monster;

public class MonsterBonusCharacteristicsData {
	public System.Int32 lifePoints { get; init; }
	public System.UInt16 strength { get; init; }
	public System.UInt16 wisdom { get; init; }
	public System.UInt16 chance { get; init; }
	public System.UInt16 agility { get; init; }
	public System.UInt16 intelligence { get; init; }
	public System.Int16 earthResistance { get; init; }
	public System.Int16 fireResistance { get; init; }
	public System.Int16 waterResistance { get; init; }
	public System.Int16 airResistance { get; init; }
	public System.Int16 neutralResistance { get; init; }
	public System.Byte tackleEvade { get; init; }
	public System.Byte tackleBlock { get; init; }
	public System.Byte bonusEarthDamage { get; init; }
	public System.Byte bonusFireDamage { get; init; }
	public System.Byte bonusWaterDamage { get; init; }
	public System.Byte bonusAirDamage { get; init; }
	public System.Byte aPRemoval { get; init; }
}
