using System;

[Serializable]
public class AssetCharacterNeedSaveData
{
	public ulong NeedGUID;

	public float Value;

	public float DecayValue { get; set; }

	public bool RelievingThisFrame { get; set; }
}
