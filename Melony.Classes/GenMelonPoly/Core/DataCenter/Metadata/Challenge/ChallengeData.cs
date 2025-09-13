using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Challenge;

public class ChallengeData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public List<System.UInt32> incompatibleChallenges { get; init; }
	public System.Int32 categoryId { get; init; }
	public System.UInt32 iconId { get; init; }
	public System.String completionCriterion { get; init; }
	public System.String activationCriterion { get; init; }
	public System.UInt32 targetMonsterId { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
}
