using Setting;
using UnityEngine;

public class UpdateCharacterWriteNeeds : ParaSystemBase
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
			if (assetCharacter.Data.IsDeadOrTakenAway || assetCharacter.IsDummy || assetCharacter.DoNotLoadVisual || !assetCharacter.IsInHousehold)
			{
				continue;
			}
			Need[] allNeeds = needs.AllNeeds;
			foreach (Need need in allNeeds)
			{
				if (need != null && need.Enabled)
				{
					NeedManager.Instance.GetNeedData(need.GUID, assetCharacter.Data).RelievingThisFrame = false;
					float needValue = NeedManager.Instance.GetNeedValue(need.GUID, assetCharacter);
					MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.Need, new MemoryData
					{
						NeedGUID = need.GUID,
						Value = Mathf.CeilToInt(needValue)
					});
					if (NeedManager.Instance.IsNeedFatal(need.GUID, assetCharacter))
					{
						MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.NeedFatal, new MemoryData
						{
							NeedGUID = need.GUID
						});
					}
				}
			}
		}
	}
}
