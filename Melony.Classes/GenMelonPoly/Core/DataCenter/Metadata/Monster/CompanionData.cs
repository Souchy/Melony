using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Monster;

public class CompanionData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.String look { get; init; }
	public System.Boolean webDisplay { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 startingSpellLevelId { get; init; }
	public System.Int32 assetId { get; init; }
	public List<System.UInt32> characteristics { get; init; }
	public List<System.UInt32> spells { get; init; }
	public System.Int32 creatureBoneId { get; init; }
	public System.String visibility { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
}
