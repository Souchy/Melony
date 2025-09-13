using UnityEngine;

namespace GenMelon.Core.DataCenter.Metadata.Mount;

public class MountAncestorData {
	public GenMelon.Core.DataCenter.Metadata.Mount.MountData mount { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Mount.MountAncestorData mother { get; init; }
	public GenMelon.Core.DataCenter.Metadata.Mount.MountAncestorData father { get; init; }
	public object entityLook { get; init; }
}
