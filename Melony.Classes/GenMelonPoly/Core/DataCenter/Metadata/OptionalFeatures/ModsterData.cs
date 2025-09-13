using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.OptionalFeatures;

public class ModsterData {
	public System.Int32 id { get; init; }
	public System.Int32 itemId { get; init; }
	public System.Int32 modsterId { get; init; }
	public System.Int32 order { get; init; }
	public List<System.Int32> parentsModsterId { get; init; }
	public List<System.Int32> modsterActiveSpells { get; init; }
	public List<System.Int32> modsterPassiveSpells { get; init; }
	public List<System.Int32> modsterHiddenAchievements { get; init; }
	public List<System.Int32> modsterAchievements { get; init; }
	public System.String m_name { get; init; }
}
