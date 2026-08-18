using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Communication;

public class EmoticonData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.String shortcutId { get; init; }
	public System.UInt32 order { get; init; }
	public System.String animName { get; init; }
	public System.Boolean persistancy { get; init; }
	public System.String persistantAnimName { get; init; }
	public System.Boolean eightDirections { get; init; }
	public System.Boolean aura { get; init; }
	public System.UInt32 cooldown { get; init; }
	public System.UInt32 duration { get; init; }
	public System.UInt32 weight { get; init; }
	public System.UInt32 spellLevelId { get; init; }
	public System.Int32 scale { get; init; }
	public System.Boolean allowOnMount { get; init; }
	public System.String criterion { get; init; }
	public MemoizedValues m_memoizedValues { get; init; }
}
