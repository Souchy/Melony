using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Effect;

public class EffectData {
	public System.Int32 id { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 iconId { get; init; }
	public System.Int32 characteristic { get; init; }
	public System.Int32 category { get; init; }
	public System.String characteristicOperator { get; init; }
	public System.Boolean showInTooltip { get; init; }
	public System.Boolean useDice { get; init; }
	public System.Boolean forceMinMax { get; init; }
	public System.Boolean boost { get; init; }
	public System.Boolean active { get; init; }
	public System.Int32 oppositeId { get; init; }
	public System.String theoreticalDescriptionId { get; init; }
	public System.Int32 theoreticalPattern { get; init; }
	public System.Boolean showInSet { get; init; }
	public System.Boolean parametersFixed { get; init; }
	public System.SByte bonusType { get; init; }
	public System.Boolean useInFight { get; init; }
	public System.Int32 effectPriority { get; init; }
	public System.Single effectPowerRate { get; init; }
	public System.Int32 elementId { get; init; }
	public System.Boolean isInPercent { get; init; }
	public System.Boolean hideValueInTooltip { get; init; }
	public System.Int32 textIconReferenceId { get; init; }
	public System.Int32 effectTriggerDuration { get; init; }
	public List<System.Int32> actionFiltersId { get; init; }
	public System.String m_description { get; init; }
	public System.String m_theoreticalDescription { get; init; }
}
