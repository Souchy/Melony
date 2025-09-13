using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Job;

public class Skills {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 parentJobId { get; init; }
	public System.Boolean isForgemagus { get; init; }
	public List<System.Int32> modifiableItemTypeIds { get; init; }
	public System.Int32 gatheredRessourceItem { get; init; }
	public List<System.Int32> craftableItemIds { get; init; }
	public System.Int32 interactiveId { get; init; }
	public System.Int32 range { get; init; }
	public System.Boolean useRangeInClient { get; init; }
	public System.String useAnimation { get; init; }
	public System.Int32 cursor { get; init; }
	public System.Int32 elementActionId { get; init; }
	public System.Boolean availableInHouse { get; init; }
	public System.Boolean clientDisplay { get; init; }
	public System.Int32 levelMin { get; init; }
	public System.Boolean allowMarking { get; init; }
	public System.String m_name { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Job.Jobs m_parentJob { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Interactive.Interactives m_interactive { get; init; }
}
