using Setting;
using UnityEngine;

public class SpreadFireFromItemToCharacters : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused || FireManager.Instance.ItemsOnFirePerLot.Count == 0)
		{
			return;
		}
		Fire fire = Settings.Get<Fire>();
		CharacterRequirements characterRequirements = Settings.Get<CharacterRequirements>();
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (!assetCharacter.Data.IsDeadOrTakenAway && !assetCharacter.IsDummy && !assetCharacter.DoNotLoadVisual && (fire.CharacterRequirement == 0L || ContextEvaluationManager.Instance.Evaluate(characterRequirements.GetCharacterRequirementByGUID(fire.CharacterRequirement).ContextRequirements, new ContextData
			{
				CharacterGUID = assetCharacter.GUID
			})) && !StatusEffectManager.Instance.HasStatusEffect(fire.OnFireStatus, assetCharacter) && FireManager.CharacterFireTimer >= fire.CharacterTimeForSpreadInMinutes)
			{
				if (CheckProximityFromFire(assetCharacter, fire.RadiusOfSpread))
				{
					NeedManager.Instance.ChangeNeedByValue(fire.GetAwayFromFireNeed, assetCharacter, -1f);
				}
				else
				{
					NeedManager.Instance.ChangeNeedByValue(fire.GetAwayFromFireNeed, assetCharacter, 1f);
				}
			}
		}
		if (FireManager.CharacterFireTimer >= fire.CharacterTimeForSpreadInMinutes)
		{
			FireManager.CharacterFireTimer = 0f;
		}
		FireManager.CharacterFireTimer += ParaTime.DeltaMinute;
	}

	private bool CheckProximityFromFire(AssetCharacter characterAsset, float proximityDistance)
	{
		FireManager instance = FireManager.Instance;
		foreach (ulong key in instance.ItemsOnFirePerLot.Keys)
		{
			if (!(AssetManager.Instance.GetAsset(key) is AssetLot) || instance.ItemsOnFirePerLot[key].Count == 0)
			{
				continue;
			}
			foreach (ItemObjectRoot item in instance.ItemsOnFirePerLot[key])
			{
				if (item == null || !item.gameObject.activeInHierarchy)
				{
					continue;
				}
				float num = Vector3.Distance(characterAsset.Data.Position, item.transform.position);
				if (num <= proximityDistance)
				{
					Vector3 vector = item.transform.position + Vector3.up * (item.CubeTransform.FinalSize.y / 2f);
					Vector3 normalized = (characterAsset.Data.Position - vector).normalized;
					if (!(RaycastSystem.Cast(vector, normalized, num, includeTerrain: false, includeFloor: true, includeWalls: true, includeObjects: false).gameObject != null))
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
