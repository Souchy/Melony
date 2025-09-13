using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Feature;

public class OptionalFeatureData {
	public System.Int32 id { get; init; }
	public System.String keyword { get; init; }
	public System.Boolean isClient { get; init; }
	public System.Boolean isServer { get; init; }
	public System.Boolean isActivationOnLaunch { get; init; }
	public System.Boolean isActivationOnServerConnection { get; init; }
	public System.String activationCriterions { get; init; }
}
