using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Monster;

public class MonsterDropCoefficient {
	public System.Int32 monsterId { get; init; }
	public System.Int32 monsterGrade { get; init; }
	public System.Single dropCoefficient { get; init; }
	public System.String criteria { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Monster.Monsters m_monster { get; init; }
}
