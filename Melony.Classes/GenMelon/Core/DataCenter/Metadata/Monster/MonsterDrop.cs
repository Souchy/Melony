using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Monster;

public class MonsterDrop {
	public System.Int32 dropId { get; init; }
	public System.Int32 monsterId { get; init; }
	public System.Int32 objectId { get; init; }
	public System.Single percentDropForGrade1 { get; init; }
	public System.Single percentDropForGrade2 { get; init; }
	public System.Single percentDropForGrade3 { get; init; }
	public System.Single percentDropForGrade4 { get; init; }
	public System.Single percentDropForGrade5 { get; init; }
	public System.Int32 count { get; init; }
	public System.String criteria { get; init; }
	public System.Boolean hasCriteria { get; init; }
	public System.Boolean hiddenIfInvalidCriteria { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Monster.MonsterDropCoefficient> specificDropCoefficient { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Monster.Monsters m_monster { get; init; }
}
