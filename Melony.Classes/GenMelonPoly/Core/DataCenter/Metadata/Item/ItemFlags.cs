using UnityEngine;

namespace GenMelonPoly.Core.DataCenter.Metadata.Item;

public enum ItemFlags {
	Usable = 1,
	Targetable = 2,
	Exchangeable = 4,
	TwoHanded = 8,
	Etheral = 16,
	HideEffects = 32,
	Enhanceable = 64,
	NonUsableOnAnother = 128,
	SecretRecipe = 256,
	NeedUseConfirm = 512,
	IsSaleable = 1024,
	IsLegendary = 2048,
}
