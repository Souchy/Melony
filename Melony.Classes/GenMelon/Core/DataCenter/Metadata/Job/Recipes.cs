using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Job;

public class Recipes {
	public System.Int32 resultId { get; init; }
	public System.String resultNameId { get; init; }
	public System.UInt32 resultTypeId { get; init; }
	public System.Int32 resultLevel { get; init; }
	public List<System.Int32> ingredientIds { get; init; }
	public List<System.UInt32> quantities { get; init; }
	public System.Int32 jobId { get; init; }
	public System.Int32 skillId { get; init; }
	public System.String changeVersion { get; init; }
	public System.Double tooltipExpirationDate { get; init; }
	public System.String m_resultName { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Job.Jobs m_job { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Job.Skills m_skill { get; init; }
}
