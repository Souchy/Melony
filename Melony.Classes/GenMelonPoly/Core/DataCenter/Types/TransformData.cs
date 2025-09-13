using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Types;

public class TransformData {
	public System.Single x { get; init; }
	public System.Single y { get; init; }
	public System.Single scaleX { get; init; }
	public System.Single scaleY { get; init; }
	public System.Int16 rotation { get; init; }
	public System.String originalClip { get; init; }
	public System.String overrideClip { get; init; }
}
