using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Effect.Instance;

public class EffectInstanceDice : GenMelon.Core.DataCenter.Metadata.Effect.Instance.EffectInstanceInteger
{
	public System.Int32 diceNum { get; init; }
	public System.Int32 diceSide { get; init; }
	public System.Boolean displayZero { get; init; }
}
