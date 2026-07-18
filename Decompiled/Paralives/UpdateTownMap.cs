using Setting;

public class UpdateTownMap : ParaSystemBase
{
	private bool _previousShowAvailable;

	public override void UpdateForPlayer(Player player)
	{
		TownMap townMap = Settings.Get<TownMap>();
		ulong townMapPostProcessingPresetGUID = townMap.TownMapPostProcessingPresetGUID;
		PostProcessingManager instance = PostProcessingManager.Instance;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		LotTypes lotTypes = Settings.Get<LotTypes>();
		bool flag = !HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold;
		bool flag2 = HouseholdManager.Instance.HasCurrentHousehold && HouseholdManager.Instance.CurrentHousehold.JustCameOutOfTheIntro && SavedGameManager.Instance.CurrentSavedGame.IsTown;
		float num = 1f - townMap.CameraRatioToShowTownMap;
		PostProcessingPreset filterByGUID = Settings.Get<PostProcessingPresets>().GetFilterByGUID(townMapPostProcessingPresetGUID);
		if (filterByGUID == null)
		{
			return;
		}
		float weight = filterByGUID.Weight;
		float num2 = (hybridPlayer.HybridCamera.FreeCamera.DistanceRatio - townMap.CameraRatioToShowTownMap) * (weight / num);
		bool flag3 = hybridPlayer.IsInTownMap();
		bool flag4 = hybridPlayer.IsInTownMap(checkForHouseholdStatus: false);
		if (flag && num2 < 0f && instance.HasFilter(townMapPostProcessingPresetGUID))
		{
			instance.RemoveFilter(townMapPostProcessingPresetGUID);
		}
		else if (flag3 && !flag4 && instance.HasFilter(townMapPostProcessingPresetGUID))
		{
			instance.RemoveFilter(townMapPostProcessingPresetGUID);
		}
		else if (!flag3 && (!SavedGameManager.Instance.HasLoadedSavedGame || player.State == GameStates.PrefabEditor || !flag4))
		{
			if (instance.HasFilter(townMapPostProcessingPresetGUID))
			{
				instance.RemoveFilter(townMapPostProcessingPresetGUID);
				player.IsInTownMapViaShortcut = false;
			}
			return;
		}
		UITownMap uITownMap = UI.Get<UITownMap>(player.PlayerIndex);
		uITownMap.PauseTimeWhenShown = player.TownMapForFastTravelMethod != 0;
		if (_previousShowAvailable != flag2)
		{
			_previousShowAvailable = flag2;
			uITownMap.Clear();
		}
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (allZone.IsGlobal || allZone.SegmentType != SegmentTypes.LotPerimeter)
			{
				continue;
			}
			LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
			if (!flag2 || lotPerimeterZoneObject.HouseholdOwnerGUID == 0L)
			{
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotPerimeterZoneObject.RealLotGUID);
				if (lotByGUID != null && lotByGUID.Data != null && (!flag2 || lotByGUID.Data.LotTypeGUID == lotTypes.DefaultLotType) && lotPerimeterZoneObject.UIWidget == null)
				{
					lotPerimeterZoneObject.UIWidget = uITownMap.CreateLotIcon(lotPerimeterZoneObject);
				}
			}
		}
		uITownMap.UpdateCharacters();
		uITownMap.UpdateFastTravelIcons();
		bool flag5 = (player.ItemSelected != null && player.ItemSelected.IsLotMovementItem) || (player.ItemInPlacement != null && player.ItemInPlacement.Item.IsLotMovementItem);
		bool flag6 = player.ShowUI && !flag5 && flag4;
		if ((!flag || !(num2 < 0f)) && flag6)
		{
			if (!instance.HasFilter(townMapPostProcessingPresetGUID))
			{
				instance.AddFilter(townMapPostProcessingPresetGUID);
			}
			instance.SetFilterWeight(townMapPostProcessingPresetGUID, num2);
		}
	}
}
