using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Monster;

public class MonsterDropCoefficientData {
	public System.Int32 monsterId { get; init; }
	public System.Int32 monsterGrade { get; init; }
	public System.Single dropCoefficient { get; init; }
	public System.String criterions { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Monster.MonsterData m_monster { get; init; }
}
