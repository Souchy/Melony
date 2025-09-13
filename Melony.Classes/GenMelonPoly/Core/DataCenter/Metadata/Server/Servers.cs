using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Server;

public class Servers {
	public System.Int32 id { get; init; }
	public System.Int32 nameId { get; init; }
	public System.String commentId { get; init; }
	public System.Double openingDate { get; init; }
	public System.String language { get; init; }
	public System.Int32 populationId { get; init; }
	public System.Int32 gameTypeId { get; init; }
	public System.Int32 communityId { get; init; }
	public List<System.String> restrictedToLanguages { get; init; }
	public System.Boolean monoAccount { get; init; }
	public System.String illus { get; init; }
	public System.String m_name { get; init; }
}
