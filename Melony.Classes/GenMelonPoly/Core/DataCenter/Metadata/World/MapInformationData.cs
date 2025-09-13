using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.World;

public class MapInformationData {
	public GenMelonPoly.Core.DataCenter.Metadata.World.MapInformationFlags m_flags { get; init; }
	public System.UInt32 id { get; init; }
	public System.Int16 posX { get; init; }
	public System.Int16 posY { get; init; }
	public System.Int32 nameId { get; init; }
	public System.UInt16 subAreaId { get; init; }
	public System.SByte worldMap { get; init; }
	public System.Byte tacticalModeTemplateId { get; init; }
}
