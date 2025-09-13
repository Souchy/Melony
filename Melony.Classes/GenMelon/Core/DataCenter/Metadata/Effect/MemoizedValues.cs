using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Effect;

public class MemoizedValues {
	public System.Int32 category { get; init; }
	public System.SByte bonusType { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Effect.EffectData effectData { get; init; }
	public Nullable<System.Boolean> showSet { get; init; }
	public Nullable<System.Boolean> hideValueInTooltip { get; init; }
	public Nullable<System.Boolean> isInPercent { get; init; }
	public Nullable<System.Boolean> useInFight { get; init; }
	public System.SByte durationStringValue { get; init; }
	public System.Byte delayStringValue { get; init; }
	public System.Int32 priority { get; init; }
	public System.String durationString { get; init; }
	public System.Int32 oppositeId { get; init; }
	public System.String description { get; init; }
	public System.String theoreticalDescription { get; init; }
	public System.String descriptionForTooltip { get; init; }
	public System.String theoricDescriptionForTooltip { get; init; }
	public System.String theoreticalShortDescriptionForTooltip { get; init; }
	public System.String characteristicOperator { get; init; }
	public System.Int32 textIconReferenceId { get; init; }
	public System.Int32 effectTriggerDuration { get; init; }
	public object parameter0 { get; init; }
	public object parameter1 { get; init; }
	public object parameter2 { get; init; }
	public object parameter3 { get; init; }
	public object parameter4 { get; init; }
}
