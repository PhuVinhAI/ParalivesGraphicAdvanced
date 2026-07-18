using Setting;
using UnityEngine;

public class UpdateCharacterNeeds : ParaSystemBase
{
	public override void LateUpdate()
	{
		if (ParaTime.IsPaused || PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
		{
			return;
		}
		Needs needs = Settings.Get<Needs>();
		if (!needs.EnableNeedsFeature)
		{
			return;
		}
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (assetCharacter.Data.IsDeadOrTakenAway || assetCharacter.DoNotLoadVisual || assetCharacter.IsDummy)
			{
				continue;
			}
			Need[] allNeeds = needs.AllNeeds;
			foreach (Need need in allNeeds)
			{
				if (!need.Enabled)
				{
					continue;
				}
				AssetCharacterNeedSaveData needData = NeedManager.Instance.GetNeedData(need.GUID, assetCharacter.Data);
				if (needData == null)
				{
					continue;
				}
				if (!assetCharacter.IsInHousehold)
				{
					NeedManager.Instance.ForceReliefNeed(need.GUID, assetCharacter);
					needData.DecayValue = 0f;
				}
				else if (needData.DecayValue > 0f)
				{
					float num = needData.DecayValue / 60f * ParaTime.DeltaMinute * -1f;
					float needValue = NeedManager.Instance.GetNeedValue(need.GUID, assetCharacter);
					if (needValue <= (float)needs.CriticalTreshold && need.UsesCriticalMultiplier)
					{
						num *= needs.CriticalMultiplier;
					}
					else if (needValue <= (float)needs.WarningTreshold && need.UsesWarningMultiplier && (need.WarningMultiplierRequirement == 0L || CharacterManager.Instance.CharacterHasCharacterRequirement(assetCharacter.GUID, need.WarningMultiplierRequirement)))
					{
						num *= needs.WarningMultiplier;
					}
					NeedManager.Instance.ChangeNeedByValue(need.GUID, assetCharacter, num);
					if (Mathf.Abs(needValue - (float)needs.WarningTreshold) < 0.0001f)
					{
						Settings.Get<Audio>().LiveMode.AudioNeedDecayToWarning.Play();
					}
					if (Mathf.Abs(needValue - (float)needs.CriticalTreshold) < 0.0001f)
					{
						Settings.Get<Audio>().LiveMode.AudioNeedDecayToCritical.Play();
					}
					needData.DecayValue = 0f;
				}
			}
			for (int num2 = assetCharacter.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = assetCharacter.Data.MemoryLogSaveData[num2];
				if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsRelievingNeed)
				{
					if (assetCharacterMemoryLogSaveData.StartTime == ParaTime.TotalMinutes || assetCharacterMemoryLogSaveData.EndTime == ParaTime.TotalMinutes)
					{
						NeedManager.Instance.ReliefNeed(assetCharacterMemoryLogSaveData.Data.NeedGUID, assetCharacter);
					}
					if (assetCharacterMemoryLogSaveData.EndTime == ParaTime.LastTotalMinutes)
					{
						break;
					}
				}
			}
		}
	}
}
