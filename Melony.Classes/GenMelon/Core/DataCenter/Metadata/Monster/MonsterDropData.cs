using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Monster;

public class MonsterDropData {
	public System.Int32 dropId { get; init; }
	public System.Int32 monsterId { get; init; }
	public System.Int32 objectId { get; init; }
	public System.Single percentDropForGrade1 { get; init; }
	public System.Single percentDropForGrade2 { get; init; }
	public System.Single percentDropForGrade3 { get; init; }
	public System.Single percentDropForGrade4 { get; init; }
	public System.Single percentDropForGrade5 { get; init; }
	public System.Int32 count { get; init; }
	public System.String criterions { get; init; }
	public System.Boolean hasCriterions { get; init; }
	public System.Boolean hiddenIfInvalidCriterions { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Monster.MonsterDropCoefficientData> specificDropCoefficient { get; init; }
	public System.Boolean disableDropModificator { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Monster.MonsterData m_monster { get; init; }
}
