using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Server;

public class ServerCommunityData {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public List<System.String> defaultCountries { get; init; }
	public System.String shortId { get; init; }
	public List<System.Int32> supportedLangIds { get; init; }
	public System.Int32 namingRulePlayerNameId { get; init; }
	public System.Int32 namingRuleGuildNameId { get; init; }
	public System.Int32 namingRuleAllianceNameId { get; init; }
	public System.Int32 namingRuleAllianceTagId { get; init; }
	public System.Int32 namingRulePartyNameId { get; init; }
	public System.Int32 namingRuleMountNameId { get; init; }
	public System.Int32 namingRuleNameGeneratorId { get; init; }
	public System.Int32 namingRuleAdminId { get; init; }
	public System.Int32 namingRuleModoId { get; init; }
	public System.Int32 namingRulePresetNameId { get; init; }
}
