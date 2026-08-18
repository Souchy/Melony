using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Monster;

public class MonsterData {
	public GenMelonPoly.Core.DataCenter.Metadata.Monster.MonsterFlags m_flags { get; init; }
	public System.UInt16 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.UInt16 gfxId { get; init; }
	public System.Int16 race { get; init; }
	public List<object> grades { get; init; }
	public System.String look { get; init; }
	public List<object> animFunList { get; init; }
	public List<object> drops { get; init; }
	public List<object> temporisDrops { get; init; }
	public List<object> globalDrops { get; init; }
	public List<System.UInt32> subareas { get; init; }
	public List<System.Int32> spells { get; init; }
	public List<System.String> spellGrades { get; init; }
	public System.UInt16 favoriteSubareaId { get; init; }
	public System.UInt16 correspondingMiniBossId { get; init; }
	public System.SByte speedAdjust { get; init; }
	public System.SByte creatureBoneId { get; init; }
	public System.Int16 summonCost { get; init; }
	public List<System.UInt32> incompatibleIdols { get; init; }
	public List<System.UInt32> incompatibleChallenges { get; init; }
	public System.Byte aggressiveZoneSize { get; init; }
	public System.Int16 aggressiveLevelDiff { get; init; }
	public System.String aggressiveImmunityCriterion { get; init; }
	public System.Int16 aggressiveAttackDelay { get; init; }
	public System.Byte scaleGradeRef { get; init; }
	public List<object> characRatios { get; init; }
	public System.Boolean isBounty { get; init; }
	public List<object> souls { get; init; }
	public System.String m_name { get; init; }
	public System.String m_unDiacriticalName { get; init; }
	public object m_type { get; init; }
}
