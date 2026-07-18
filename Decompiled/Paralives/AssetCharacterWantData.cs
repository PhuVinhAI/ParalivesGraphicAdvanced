using System;

[Serializable]
public class AssetCharacterWantData
{
	public ulong WantGUID;

	public ulong BrainLogicGUID;

	public float Timestamp;

	public float Progress;

	public float Goal;

	public ulong CharacterTargetGUID;

	public ulong OccupationGUID;

	public ulong SkillGUID;

	public ulong SkinGUID;

	public ulong CatalogueGUID;

	public bool IsPinned;

	public bool DoesNotCount;

	public bool HasPlayedAppearAnimation;

	public AssetCharacterWantStatus Status;

	public float ClearTimestamp;
}
