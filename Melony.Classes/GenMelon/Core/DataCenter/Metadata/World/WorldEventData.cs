using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.World;

public class WorldEventData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 categoryId { get; init; }
	public System.Int32 level { get; init; }
	public List<System.Int32> areas { get; init; }
	public List<System.Int32> subareas { get; init; }
	public List<System.Int32> globalDrops { get; init; }
	public List<System.Int32> fightScenarios { get; init; }
	public List<System.Int32> deletedObjects { get; init; }
	public System.Int32 monsterHunterGroupsPerMap { get; init; }
	public System.Int32 dungeonHunterGroupsPerMap { get; init; }
	public System.Int32 preMsgId { get; init; }
	public System.Int32 startMsgId { get; init; }
	public System.Int32 endMsgId { get; init; }
	public System.Int32 preMsgDelay { get; init; }
	public System.Int32 scoreMsgTiming { get; init; }
	public System.Int32 worldEventRewardId { get; init; }
	public System.Int32 duration { get; init; }
	public System.Int32 worldEventDataType { get; init; }
	public System.Int32 worldEventEventId { get; init; }
	public System.String m_name { get; init; }
	public System.String m_description { get; init; }
	public GenMelon.Core.DataCenter.Interfaces.IWorldEventData m_worldEventData { get; init; }
}
