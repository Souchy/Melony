using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Guild.GuildMission;

public class GuildMissionObjectiveData {
	public System.Int32 id { get; init; }
	public System.Int32 superCategoryId { get; init; }
	public System.Int32 missionId { get; init; }
	public System.Int32 order { get; init; }
	public System.String activationCriterion { get; init; }
	public System.Int32 alterationId { get; init; }
	public System.Int32 areaId { get; init; }
	public System.Int32 subareaId { get; init; }
	public System.Int32 mapId { get; init; }
	public System.Int32 descriptionId { get; init; }
	public System.Int32 monsterId { get; init; }
	public System.Boolean inDungeon { get; init; }
	public System.Int32 quantity { get; init; }
	public System.Int32 familyId { get; init; }
	public List<System.Int32> familyMonsters { get; init; }
	public System.Int32 minLevel { get; init; }
	public System.Int32 intensity { get; init; }
	public System.Int32 stage { get; init; }
	public System.Int32 seedId { get; init; }
	public System.Int32 objectId { get; init; }
	public List<System.Int32> quests { get; init; }
	public System.String m_description { get; init; }
}
