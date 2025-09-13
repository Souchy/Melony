using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Effect.Instance;

public class EffectInstanceMount : GenMelon.Core.DataCenter.Metadata.Effect.EffectInstanceData
{
	public System.Int64 id { get; init; }
	public System.Int64 expirationDate { get; init; }
	public System.Int32 model { get; init; }
	public System.String name { get; init; }
	public System.String owner { get; init; }
	public System.SByte level { get; init; }
	public System.Boolean sex { get; init; }
	public System.Boolean isRideable { get; init; }
	public System.Boolean isFeconded { get; init; }
	public System.Boolean isFecondationReady { get; init; }
	public System.Int32 reproductionCount { get; init; }
	public System.Int32 reproductionCountMax { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Effect.Instance.EffectInstanceInteger> effects { get; init; }
	public List<System.Int32> capacities { get; init; }
}
