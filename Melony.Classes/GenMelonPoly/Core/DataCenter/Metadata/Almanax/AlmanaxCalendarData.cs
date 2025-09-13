using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Almanax;

public class AlmanaxCalendarData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descId { get; init; }
	public System.Int32 npcId { get; init; }
	public System.Int32 categoryId { get; init; }
	public List<System.Int32> bonusesIds { get; init; }
	public List<System.String> dates { get; init; }
	public System.Int32 objectiveId { get; init; }
	public System.Int32 meridiaDescriptionId { get; init; }
	public System.Int32 meridiaEffectId { get; init; }
	public System.Int32 rubrikabraxId { get; init; }
	public System.Int32 meridiaIllustrationId { get; init; }
	public System.Int32 celebrationNameId { get; init; }
	public System.Int32 celebrationDescriptionId { get; init; }
	public System.String m_description { get; init; }
	public System.String m_name { get; init; }
	public System.String m_meridiaDescription { get; init; }
	public System.String m_meridiaEffect { get; init; }
	public System.String m_rubrikabrax { get; init; }
	public System.String m_celebrationName { get; init; }
	public System.String m_celebrationDescription { get; init; }
}
