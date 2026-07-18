using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;

public class UINewHousehold : UIWindow
{
	[Header("Without Selected Household")]
	public GameObject CreateOrSelectContainer;

	public RectTransform CreateHouseholdButton;

	[Header("With Selected Household")]
	public GameObject SelectedHouseholdContainer;

	public TextMeshProUGUI HouseholdLabel;

	public RectTransform MoreOptionsButtonTransform;

	public GameObject BuyHouseInfo;

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		bool flag = HouseholdManager.Instance.HasCurrentHousehold && (HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold || HouseholdManager.Instance.CurrentHousehold.JustCameOutOfTheIntro);
		CreateOrSelectContainer.SetActive(!flag);
		SelectedHouseholdContainer.SetActive(flag);
		if (flag)
		{
			AssetHouseholdData data = HouseholdManager.Instance.CurrentHousehold.Data;
			HouseholdLabel.text = data.GetHouseholdName();
			bool flag2 = false;
			UILotInfo orNull = UI.GetOrNull<UILotInfo>(0);
			if (orNull != null)
			{
				flag2 = orNull.IsVisible;
			}
			BuyHouseInfo.SetActive(!PlayerManager.Instance.HybridPlayer1.Player.IsInIntro && HouseholdManager.Instance.HasCurrentHousehold && HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 0 && !flag2);
		}
		else
		{
			BuyHouseInfo.SetActive(value: false);
		}
	}

	public void ClickedOnNewHousehold()
	{
		UILotInfo orNull = UI.GetOrNull<UILotInfo>(base.PlayerOwnerIndex);
		if (orNull != null)
		{
			orNull.Hide();
		}
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(base.PlayerOwnerIndex);
		uITransitionFade.ActionFadedIn = NewHousehold;
		uITransitionFade.Show();
	}

	private void NewHousehold()
	{
		HouseholdManager.Instance.CreateNewHousehold(base.PlayerOwnerIndex);
	}

	public void ClickOnEditHousehold()
	{
		if (HouseholdManager.Instance.CurrentHousehold.Data.Characters.Count == 0)
		{
			CharacterManager.Instance.CreateNewCharacterInSavedGame(0);
		}
		SystemManager.Instance.RegisterMessage(new MessageSetPlayerCharacterCreatorMode
		{
			PlayerIndex = base.PlayerOwnerIndex
		});
	}

	public void ClickOnDiscardHousehold()
	{
		UI.Get<UIPrompt>().ShowYesNo("UIPrompt_AreYouAbsolutelyCertain", "UIPrompt_DiscardingHouseholdDeletesCharactersWarning", delegate
		{
			HouseholdManager.Instance.DiscardHousehold();
		}, defaultIsYes: true, null, 0uL, 0uL);
	}

	public void ClickOnMoreHouseholdOptions()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		list.Add(new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("UILotInfo_PlayWithoutLot"),
			ClickAction = delegate
			{
				LotTypes lotTypes = Settings.Get<LotTypes>();
				Vector3 vector = Vector3.zero;
				ulong lotGUID = 0uL;
				foreach (AssetLot lot in LotManager.Instance.Lots)
				{
					LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(lot.Data.LotTypeGUID);
					if (lotTypeByGUID != null && lotTypeByGUID.IntroDestination)
					{
						lotGUID = lot.GUID;
						vector = LotManager.Instance.GetLotPosition(lot.GUID);
					}
				}
				vector.y = TerrainManager.Instance.GetHeightAtWorldPosition(vector);
				AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
				currentHousehold.IsTemporaryHousehold = false;
				currentHousehold.JustCameOutOfTheIntro = false;
				currentHousehold.Data.BoughtLotOnce = true;
				if (currentHousehold.Data.Characters.Count > 0)
				{
					foreach (SocialPlacementUnit item in SocialClusterManager.GetPositionsForCharactersByRuleAroundPoint(currentHousehold.Data.Characters.ToArray(), vector, lotGUID, Settings.Get<SocialClusters>().GetPositionForCharactersRule).CharacterPlacement)
					{
						CharacterManager.Instance.GetCharacterByGUID(item.CharacterGUID).Data.Position = item.Position;
					}
					PlayerManager.Instance.HybridPlayer1.HybridCamera.FreeCamera.ZoomTo(vector, Settings.Get<FreeCamera>().HouseholdChangeZoom);
				}
			}
		});
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(MoreOptionsButtonTransform, itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}
}
