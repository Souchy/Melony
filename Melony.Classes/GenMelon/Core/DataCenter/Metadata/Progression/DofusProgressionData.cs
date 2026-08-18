using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Progression;

public class DofusProgressionData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.String gfxId { get; init; }
	public System.String backgroundColor { get; init; }
	public System.Int32 minLevel { get; init; }
	public System.Int32 maxLevel { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Progression.DofusProgressionRequiredStepData> prerequisites { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Progression.DofusProgressionStepData> steps { get; init; }
	public System.Int16 order { get; init; }
	public System.Boolean isPrimordial { get; init; }
	public System.Boolean isEvent { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
}
