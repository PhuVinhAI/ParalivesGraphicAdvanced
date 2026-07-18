using System;

[Serializable]
public class AssetCharacterStatusEffectSaveData
{
	public ulong StatusEffectGUID;

	public float RemainingTimeInMinutes;

	public ulong BrainLogicWhoGaveIt;

	public ulong TogetherCardWhoGaveIt;

	public ulong CharacterWhoGaveIt;

	public ulong TogetherCardSocialGroup;

	public ulong StorycardWhoGaveIt;

	public bool Active = true;

	public bool RemoveNextFrame;

	public ulong OccupationGUID;

	public int OccupationIndex = -1;

	public ulong OccupationUnlockableWhoGaveIt;

	public ulong SkillGUID;

	public bool HasOverrideValue;

	public float OverrideValue;
}
