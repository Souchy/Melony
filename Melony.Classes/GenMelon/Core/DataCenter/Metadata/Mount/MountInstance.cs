using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Mount;

public class MountInstance {
	public System.Int64 id { get; init; }
	public System.UInt32 modelId { get; init; }
	public System.String name { get; init; }
	public System.String description { get; init; }
	public object entityLook { get; init; }
	public IEnumerable<System.UInt32> colors { get; init; }
	public System.Boolean sex { get; init; }
	public System.UInt32 level { get; init; }
	public System.Int64 ownerId { get; init; }
	public System.Int64 experience { get; init; }
	public System.Int64 experienceForLevel { get; init; }
	public System.Int64 experienceForNextLevel { get; init; }
	public System.UInt32 xpRatio { get; init; }
	public System.UInt32 maxPods { get; init; }
	public System.Boolean isRideable { get; init; }
	public System.Boolean isWild { get; init; }
	public System.Boolean borning { get; init; }
	public System.UInt32 energy { get; init; }
	public System.UInt32 energyMax { get; init; }
	public System.UInt32 stamina { get; init; }
	public System.UInt32 staminaMax { get; init; }
	public System.UInt32 maturity { get; init; }
	public System.UInt32 maturityForAdult { get; init; }
	public System.Int32 serenity { get; init; }
	public System.UInt32 serenityMax { get; init; }
	public System.Int32 aggressivityMax { get; init; }
	public System.UInt32 love { get; init; }
	public System.UInt32 loveMax { get; init; }
	public System.Int32 fecondationTime { get; init; }
	public System.Boolean isFecondationReady { get; init; }
	public System.Int32 reproductionCount { get; init; }
	public System.UInt32 reproductionCountMax { get; init; }
	public System.UInt32 boostLimiter { get; init; }
	public System.Int64 boostMax { get; init; }
	public System.UInt32 harnessGID { get; init; }
	public System.Boolean useHarnessColors { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Effect.EffectInstanceData> effectList { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Mount.MountAncestorData ancestor { get; init; }
	public List<GenMelon.Core.DataCenter.Metadata.Mount.MountBehaviorData> ability { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Mount.MountData m_model { get; init; }
	public System.String m_familyHeadUri { get; init; }
}
