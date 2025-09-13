using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Monster;

public class MonsterDropCoefficientData {
	public System.Int32 monsterId { get; init; }
	public System.Int32 monsterGrade { get; init; }
	public System.Single dropCoefficient { get; init; }
	public System.String criterions { get; init; }
	public object m_monster { get; init; }
}
