using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Item;

public class ItemTypes {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 superTypeId { get; init; }
	public ItemCategoryEnum categoryId { get; init; }
	public System.Boolean isInEncyclopedia { get; init; }
	public System.Boolean plural { get; init; }
	public System.Int32 gender { get; init; }
	public System.String rawZone { get; init; }
	public System.Boolean mimickable { get; init; }
	public System.Int32 craftXpRatio { get; init; }
	public System.Int32 evolutiveTypeId { get; init; }
	public List<System.Int32> possiblePositions { get; init; }
	public System.UInt32 m_zoneSize { get; init; }
	public GenMelon.Metadata.Enums.SpellZoneShape m_zoneShape { get; init; }
	public System.UInt32 m_zoneMinSize { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Item.ItemSuperTypes m_superType { get; init; }
	public System.String m_name { get; init; }
	public System.String m_unDiacriticalName { get; init; }
}
