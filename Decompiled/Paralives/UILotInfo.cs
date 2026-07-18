using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UILotInfo : UIWindow
{
	[Header("References")]
	public Image LotThumbnail;

	public TextMeshProUGUI LotTypeLabel;

	public TextMeshProUGUI LotSizeLabel;

	public TranslatedText SwitchButtonText;

	public TextMeshProUGUI BedroomsLabel;

	public TextMeshProUGUI BathroomsLabel;

	public GameObject ResetProxyLotButton;

	[Header("Available to buy")]
	public GameObject AvailableToBuyContainer;

	public GameObject ForSale;

	public TranslatedText BuyButtonText;

	[Header("Belongs to household")]
	public GameObject PanelSmallButtons;

	public GameObject LotHouseholdContainer;

	public TextMeshProUGUI LotHouseholdNameLabel;

	public Transform LotHouseholdCharacterGrid;

	public GameObject LotHouseholdCharacter;

	public GameObject BulldozeLot;

	public GameObject SellLotButton;

	public GameObject SellLotDisabledImage;

	public TranslatedText SellButtonText;

	public GameObject MoveLotButton;

	public GameObject SavePremadeButton;

	public GameObject LoadPremadeButton;

	public ParaButton ButtonBulldozeLot;

	public GameObject SplitHouseholdButton;

	[Header("Not current household")]
	public GameObject NotCurrentHouseholdContainer;

	[Header("Message Label")]
	public TextMeshProUGUI MessageLabel;

	public TranslatedText MessageText;

	[Header("Dev")]
	public GameObject ButtonDev;

	public TextMeshProUGUI LotGUIDLabel;

	public GameObject FrontLotRight;

	public GameObject FrontLotLeft;

	public GameObject DebugLotGUID;

	public Image BuildOnThisLotAnywhere;

	public GameObject MoveImpostorEntranceButton;

	public GameObject SetIntroStoryboard;

	private LotPerimeterZoneObject _lot;

	private int _lotCost;

	private int _bedrooms;

	private int _bathrooms;

	private WidgetVisual _frontLotWidget;

	private WidgetVisualData _frontWidgetVisualData;

	private bool _canAct;

	private bool _devView;

	private bool _lotIsOwnedByPlayer;

	public void ShowLotData(LotPerimeterZoneObject lot)
	{
		_canAct = true;
		foreach (Transform item in LotHouseholdCharacterGrid)
		{
			item.gameObject.SetActive(value: false);
		}
		AssetLot assetLot = LotManager.Instance.GetLotByGUID(lot.IsUsingProxyPremadeLot ? lot.ProxyPremadeLotGUID : lot.LotGUID);
		if (assetLot == null)
		{
			assetLot = AssetManager.Instance.GetAsset(lot.IsUsingProxyPremadeLot ? lot.ProxyPremadeLotGUID : lot.LotGUID) as AssetLot;
			assetLot.TriggerLoadProcess();
		}
		ResetProxyLotButton.SetActive(!lot.IsUsingProxyPremadeLot && lot.ProxyPremadeLotGUID != 0);
		_lotCost = LotManager.Instance.GetLotValue(assetLot, lot.IsUsingProxyPremadeLot && lot.ProxyPremadeLotGUID != 0);
		_bedrooms = LotManager.Instance.GetNbBedroomsInLot(assetLot);
		_bathrooms = LotManager.Instance.GetNbBathroomsInLot(assetLot);
		BedroomsLabel.text = _bedrooms.ToString();
		BathroomsLabel.text = _bathrooms.ToString();
		_lot = lot;
		bool flag = lot.HouseholdOwnerGUID != 0;
		bool hasCurrentHousehold = HouseholdManager.Instance.HasCurrentHousehold;
		bool flag2 = flag && HouseholdManager.Instance.CurrentHouseholdGUID != lot.HouseholdOwnerGUID;
		_lotIsOwnedByPlayer = hasCurrentHousehold && flag && HouseholdManager.Instance.CurrentHouseholdGUID == lot.HouseholdOwnerGUID;
		LotTypes lotTypes = Settings.Get<LotTypes>();
		LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(assetLot.Data.LotTypeGUID);
		bool flag3 = lotTypeByGUID.CanPurchase || lotTypes.CanBuyAllLotTypes;
		LotTypeLabel.text = TranslationManager.Get("LotType_" + lotTypeByGUID.DisplayName);
		LotSizeLabel.text = MeasurementUnitService.FormatSurfaceArea(lot.SurfaceArea);
		PanelSmallButtons.SetActive(_lotIsOwnedByPlayer);
		LotThumbnail.sprite = assetLot.ThumbnailSprite;
		AvailableToBuyContainer.SetActive(!flag && hasCurrentHousehold && flag3);
		ForSale.gameObject.SetActive(!flag && flag3);
		LotHouseholdContainer.SetActive(flag);
		NotCurrentHouseholdContainer.SetActive(flag2);
		MessageLabel.gameObject.SetActive(!flag2 && (!hasCurrentHousehold || _lotIsOwnedByPlayer) && flag3);
		BulldozeLot.SetActive(_lotIsOwnedByPlayer);
		SellLotButton.SetActive(_lotIsOwnedByPlayer);
		if (_lotIsOwnedByPlayer)
		{
			SellButtonText.Key = "UILotInfo_SellThisLot";
			SellButtonText.SetParameters("\n<size=60%>" + FormatService.GetMoney(_lotCost) + "</size>");
		}
		MoveLotButton.SetActive(_lotIsOwnedByPlayer);
		SavePremadeButton.SetActive(_lotIsOwnedByPlayer);
		LoadPremadeButton.SetActive(_lotIsOwnedByPlayer);
		SplitHouseholdButton.SetActive(_lotIsOwnedByPlayer && HouseholdManager.Instance.GetCharactersInCurrentHousehold().Count > 1);
		LotHouseholdNameLabel.gameObject.SetActive(flag);
		ButtonBulldozeLot.ButtonClick.AddListener(delegate
		{
			SystemManager.Instance.RegisterMessage(new MessageBulldozeLot
			{
				LotGUID = lot.LotGUID,
				PlayerIndex = base.PlayerOwnerIndex
			});
		});
		MessageText.Key = ((!hasCurrentHousehold) ? "UILotInfo_CreateHouseholdBeforePurchasingLot" : "UILotInfo_HouseholdOwnsLot");
		SwitchButtonText.Key = (hasCurrentHousehold ? "UILotInfo_SwitchToThisHousehold" : "UILotInfo_PlayWithThisHousehold");
		if (flag)
		{
			AssetHousehold assetHousehold = (AssetHousehold)AssetManager.Instance.GetAsset(lot.HouseholdOwnerGUID);
			LotHouseholdNameLabel.text = assetHousehold.Data.GetHouseholdName();
			int num = 1;
			foreach (ulong character in assetHousehold.Data.Characters)
			{
				Object.Instantiate(LotHouseholdCharacter, LotHouseholdCharacterGrid);
				LotHouseholdCharacterGrid.GetChild(num).gameObject.SetActive(value: true);
				LotHouseholdCharacterGrid.GetChild(num).transform.GetChild(0).GetComponent<Image>().sprite = AssetManager.Instance.GetCharacter(character).ThumbnailSprite;
				num++;
			}
		}
		Occupations occupations = Settings.Get<Occupations>();
		if (assetLot != null)
		{
			string text = "";
			if (assetLot.Data.Companies != null)
			{
				ulong[] companies = assetLot.Data.Companies;
				foreach (ulong guid in companies)
				{
					Company companyByGUID = occupations.GetCompanyByGUID(guid);
					if (companyByGUID != null)
					{
						text = text + companyByGUID.DisplayName + " ";
					}
				}
			}
			string text2 = "";
			if (_lot.IsUsingProxyPremadeLot)
			{
				text2 = LotManager.Instance.GetLotByGUID(_lot.ProxyPremadeLotGUID).PremadeLotName;
			}
			LotGUIDLabel.text = _lot.LotGUID + "\n" + (_lot.IsUsingProxyPremadeLot ? ("(" + text2 + ")\n") : "") + text;
		}
		Player player = PlayerManager.Instance.Players[0];
		FrontLotRight.SetActive(player.IsEditingTown);
		FrontLotLeft.SetActive(player.IsEditingTown);
		MoveImpostorEntranceButton.SetActive(player.IsEditingTown);
		ButtonDev.SetActive(Application.isEditor);
		if (!_devView)
		{
			ToggleDevView(toggle: false);
		}
		if (player.IsEditingTown && _lot.FrontSegmentIndex != -1)
		{
			SegmentObject segment = _lot.Segments[_lot.FrontSegmentIndex].Segment;
			Vector3 vector = (segment.NodeA.Position + segment.NodeB.Position) / 2f;
			vector.y = TerrainManager.Instance.GetHeightAtWorldPosition(vector);
			WidgetProfile widgetFrontLotSegment = Settings.Get<Widgets>().WidgetFrontLotSegment;
			_frontWidgetVisualData = widgetFrontLotSegment.WidgetVisuals[0];
			if (_frontLotWidget == null)
			{
				_frontLotWidget = WidgetManager.Instance.CreateWidget(0, widgetFrontLotSegment.GUID, "FrontOfLotWidget");
				_frontLotWidget.MeshFilter.mesh = AssetManager.Instance.GetMesh(_frontWidgetVisualData.MeshGUID);
				_frontLotWidget.MeshRenderer.material = MaterialBuilder.Init().WithShaderDefiner(_frontWidgetVisualData.ShaderDefiner).WithColor(_frontWidgetVisualData.Color)
					.BuildNew();
				_frontLotWidget.transform.localScale = _frontWidgetVisualData.Scale;
			}
			_frontLotWidget.transform.position = vector + (Vector3)_frontWidgetVisualData.Offset;
		}
		Show();
		Update();
		RectTransform[] componentsInChildren = GetComponentsInChildren<RectTransform>();
		for (int num2 = 0; num2 < componentsInChildren.Length; num2++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[num2]);
		}
	}

	public ulong GetLotGUID()
	{
		if (!_lot.IsUsingProxyPremadeLot)
		{
			return _lot.LotGUID;
		}
		return _lot.ProxyPremadeLotGUID;
	}

	public void Refresh()
	{
		ShowLotData(_lot);
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		if (!UI.Get<UITownMap>(base.PlayerOwnerIndex).IsVisible)
		{
			Hide();
			return;
		}
		if (base.PlayerOwner.Player.ItemInPlacement != null)
		{
			Hide();
			return;
		}
		bool num = _lot.HouseholdOwnerGUID != 0;
		bool hasCurrentHousehold = HouseholdManager.Instance.HasCurrentHousehold;
		if (!num && hasCurrentHousehold)
		{
			if (MoneyManager.Instance.CanPurchase(_lotCost))
			{
				BuyButtonText.Key = "UILotInfo_PurchaseForCost";
			}
			else
			{
				BuyButtonText.Key = "UILotInfo_CannotAffordCost";
			}
			BuyButtonText.SetParameters(FormatService.GetMoney(_lotCost));
		}
		if (SellLotButton.activeInHierarchy)
		{
			SellLotDisabledImage.SetActive(FireManager.Instance.CheckLotOnFire(_lot.LotGUID));
		}
	}

	public override void Back()
	{
		_lot = null;
		base.Back();
		Hide();
	}

	public void BuyClicked()
	{
		if (HasLotLoadingRequests())
		{
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("InteractionUsabilityRuleTooltip_CannotDoThisWhileLotIsLoading"));
		}
		else if (_canAct)
		{
			string text = _lot.DisplayName;
			if (text == "")
			{
				text = TranslationManager.Get("UILotInfo_ThisLot");
			}
			if (MoneyManager.Instance.CanPurchase(_lotCost))
			{
				string money = FormatService.GetMoney(HouseholdManager.Instance.CurrentHousehold.Data.Money - _lotCost);
				UIPrompt uIPrompt = UI.Get<UIPrompt>(base.PlayerOwnerIndex);
				uIPrompt.ShowYesNo("UIPrompt_BuyLot", "UIPrompt_MoneyLeftAfterTransaction", BuyLot, defaultIsYes: true, null, 0uL, 0uL);
				uIPrompt.AddTitleParameters(new string[1] { text });
				uIPrompt.AddMessageParameters(new string[1] { money });
			}
		}
	}

	public void SellClicked()
	{
		if (HasLotLoadingRequests())
		{
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("InteractionUsabilityRuleTooltip_CannotDoThisWhileLotIsLoading"));
		}
		else if (_canAct)
		{
			string text = _lot.DisplayName;
			if (text == "")
			{
				text = TranslationManager.Get("UILotInfo_ThisLot");
			}
			string money = FormatService.GetMoney(HouseholdManager.Instance.CurrentHousehold.Data.Money + _lotCost);
			UIPrompt uIPrompt = UI.Get<UIPrompt>(base.PlayerOwnerIndex);
			uIPrompt.ShowYesNo("UIPrompt_SellLot", "UIPrompt_MoneyLeftAfterTransaction", SellLot, defaultIsYes: true, null, 0uL, 0uL);
			uIPrompt.AddTitleParameters(new string[1] { text });
			uIPrompt.AddMessageParameters(new string[1] { money });
		}
	}

	public void SellLot()
	{
		if (!FireManager.Instance.CheckLotOnFire(_lot.LotGUID))
		{
			_canAct = false;
			Hide();
			AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
			MoneyManager.Instance.ChangeMoney(_lotCost, 0, "SellLot", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\UILotInfo.cs", 312);
			currentHousehold.Data.OwnedLots.Remove(_lot.LotGUID);
			currentHousehold.IsSaveDirty = true;
			TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
			SavedGameManager.Instance.VisitedLots.Remove(_lot.LotGUID);
			LotManager.Instance.RefreshImpostors(new List<ulong> { _lot.LotGUID }, new List<ulong>());
			LotManager.Instance.GetHouseholdCharactersOutOfImpostor();
			Settings.Get<Audio>().LiveMode.AudioMapViewLotSell.Play();
		}
	}

	private void BuyLot()
	{
		_canAct = false;
		Hide();
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		MoneyManager.Instance.ChangeMoney(-_lotCost, 0, "BuyLot", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\UILotInfo.cs", 330);
		currentHousehold.IsTemporaryHousehold = false;
		currentHousehold.JustCameOutOfTheIntro = false;
		SavedGameManager.Instance.VisitedLots.Remove(_lot.ProxyPremadeLotGUID);
		SavedGameManager.Instance.VisitedLots.Remove(_lot.LotGUID);
		if (_lot.IsUsingProxyPremadeLot)
		{
			_lot.LotGUID = LotManager.Instance.CopyProxyLot(_lot.ProxyPremadeLotGUID, 0uL);
		}
		if (_lot.LotGUID == 0L)
		{
			_lot.LotGUID = AssetManager.GetNewGUID();
		}
		currentHousehold.Data.OwnedLots.AddUnique(_lot.LotGUID);
		AssetLot obj = AssetManager.Instance.GetAsset(_lot.LotGUID) as AssetLot;
		obj.Data.Bills.Clear();
		obj.Data.TimePurchased = ParaTime.TotalMinutes;
		if (!currentHousehold.Data.BoughtLotOnce && !PlayerManager.Instance.Players[base.PlayerOwnerIndex].IsEditingTown)
		{
			List<AssetCharacter> characters = (from characterGUID in currentHousehold.Data.Characters
				select AssetManager.Instance.GetCharacter(characterGUID) into character
				where character != null
				select character).ToList();
			HouseholdManager.Instance.PlaceCharactersAtFrontLotSegment(characters, _lot.LotGUID);
			UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(base.PlayerOwnerIndex);
			uITransitionFade.ActionFadedIn = delegate
			{
				LotManager.Instance.GoToLiveMode(_lot);
			};
			uITransitionFade.Show();
			Households households = Settings.Get<Households>();
			ulong onFirstLotPurchasedEventAdded = households.OnFirstLotPurchasedEventAdded;
			if (onFirstLotPurchasedEventAdded != 0L)
			{
				CalendarEventManager.Instance.AddCalendarEventOnLot(onFirstLotPurchasedEventAdded, _lot.LotGUID, households.OnFirstLotPurchasedEventAddedDelay);
			}
			GoalsManager.Instance.AddTutorialGoalToCharacters(currentHousehold);
		}
		currentHousehold.Data.BoughtLotOnce = true;
		currentHousehold.IsSaveDirty = true;
		TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
		LotManager.Instance.RefreshImpostors(new List<ulong>(), new List<ulong> { _lot.LotGUID });
		Settings.Get<Audio>().LiveMode.AudioMapViewLotPurchase.Play();
	}

	public void SplitHousehold()
	{
		Hide();
		UI.Get<UISplitHousehold>().Init();
	}

	public void MoveLot()
	{
		Hide();
		LotManager.Instance.MoveLot(_lot.LotGUID, _lot.LotGUID, isPremade: false, base.PlayerOwnerIndex);
	}

	public void SaveLotAsPremade()
	{
		Hide();
		AssetLot assetLot = (AssetLot)AssetManager.Instance.GetAsset(_lot.LotGUID);
		AssetLot assetLot2 = (AssetLot)AssetManager.Instance.GetAsset(assetLot.PremadeLoadedGUID);
		if (assetLot.PremadeLoadedGUID == 0L && _lot.ProxyPremadeLotGUID != 0L)
		{
			assetLot2 = (AssetLot)AssetManager.Instance.GetAsset(_lot.ProxyPremadeLotGUID);
		}
		bool flag = assetLot2 != null && !assetLot.MultiplePremadesLoaded;
		if (assetLot2 != null && ((assetLot2.IsFromWorkshop && SteamworksService.Instance.LoggedIn && !SteamworksService.Instance.IsPublishedByPlayer(assetLot2.PublishedFileId)) || (!assetLot2.UserCreated && !Application.isEditor)))
		{
			flag = false;
		}
		if (flag)
		{
			UI.Get<UIPrompt>(base.PlayerOwnerIndex).Show("", "UIPrompt_PremadeOverwriteQuestion", new UIPromptData
			{
				ButtonText = "UIPrompt_PremadeOverwrite",
				CallbackAction = OverridePremade
			}, new UIPromptData
			{
				ButtonText = "UIPrompt_PremadeSaveAsNew",
				CallbackAction = delegate
				{
					UI.Get<UIForm>(base.PlayerOwnerIndex).Show("UILotInfo_PremadeSaveAsNewTitle", new UIFormItemData
					{
						LabelKey = "UILotInfo_PremadeSaveAsNewLabel",
						SetAction = ChangePremadeLotName
					});
				}
			}, new UIPromptData
			{
				ButtonText = "UIPrompt_Cancel"
			});
		}
		else
		{
			UI.Get<UIForm>(base.PlayerOwnerIndex).Show("UILotInfo_PremadeSaveAsNewTitle", new UIFormItemData
			{
				LabelKey = "UILotInfo_PremadeSaveAsNewLabel",
				SetAction = ChangePremadeLotName
			});
		}
	}

	private void ChangePremadeLotName(int field, string name)
	{
		LotManager.Instance.SaveLotAsPremade(_lot.LotGUID, name, base.PlayerOwnerIndex);
	}

	private void OverridePremade()
	{
		AssetLot assetLot = (AssetLot)AssetManager.Instance.GetAsset(_lot.LotGUID);
		AssetData assetData = AssetManager.Instance.GetAsset(assetLot.PremadeLoadedGUID);
		ulong num = assetLot.PremadeLoadedGUID;
		if (num == 0L && _lot.ProxyPremadeLotGUID != 0L)
		{
			assetData = (AssetLot)AssetManager.Instance.GetAsset(_lot.ProxyPremadeLotGUID);
			num = _lot.ProxyPremadeLotGUID;
		}
		if (num != 0L && !assetLot.MultiplePremadesLoaded && assetData != null)
		{
			LotManager.Instance.OverridePremadeLot(num, assetLot.GUID);
		}
	}

	private void OverridePremade(ulong premadeGUID)
	{
		LotManager.Instance.OverridePremadeLot(premadeGUID, _lot.LotGUID);
	}

	public void LoadPremadeLot()
	{
		Hide();
		UI.Get<UIPremadeLotSelection>(base.PlayerOwnerIndex).Show(OnPremadeSelected);
	}

	private void OnPremadeSelected(ulong premadeGUID)
	{
		AssetLot assetLot = (AssetLot)AssetManager.Instance.GetAsset(premadeGUID);
		if (assetLot != null)
		{
			LotManager.Instance.LoadPremadeLot(assetLot, _lot.LotGUID, base.PlayerOwnerIndex, assetLot.Data.CachedLotValue);
		}
	}

	public void ChangeHouseholdAndPlayWithLotClicked()
	{
		if (HasLotLoadingRequests())
		{
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("InteractionUsabilityRuleTooltip_CannotDoThisWhileLotIsLoading"));
		}
		else
		{
			if (!_canAct)
			{
				return;
			}
			if (HouseholdManager.Instance.HasCurrentHousehold && HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold)
			{
				UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIPrompt_ChooseHousehold", "UIPrompt_DiscardTemporaryHousehold", delegate
				{
					HouseholdManager.Instance.DiscardHousehold();
					_canAct = false;
					LotManager.Instance.ChangeHousehold(_lot);
					Hide();
				}, defaultIsYes: true, null, 0uL, 0uL);
			}
			else
			{
				_canAct = false;
				LotManager.Instance.ChangeHousehold(_lot);
				Hide();
			}
		}
	}

	public void OnClickCompanies()
	{
		AssetLot assetLot = AssetManager.Instance.GetAsset(GetLotGUID()) as AssetLot;
		List<ulong> list = new List<ulong>();
		if (assetLot.Data.Companies != null)
		{
			ulong[] companies = assetLot.Data.Companies;
			foreach (ulong item in companies)
			{
				list.Add(item);
			}
		}
		ulong num = assetLot.Data.LotTypeGUID;
		if (num == 0L)
		{
			num = Settings.Get<LotTypes>().DefaultLotType;
		}
		LotInfoData lotInfo = new LotInfoData
		{
			LotType = num,
			Companies = list.ToArray(),
			LayerOffset = assetLot.Data.LayerOffset,
			MinimumLayer = assetLot.Data.MinimumLayer
		};
		UI.Get<UIInspectorPopup>(base.PlayerOwnerIndex).Show(lotInfo, "UIInspectorPopup_LotInfo", null, null, delegate
		{
			assetLot.Data.Companies = lotInfo.Companies;
			assetLot.Data.LotTypeGUID = lotInfo.LotType;
			assetLot.Data.LayerOffset = lotInfo.LayerOffset;
			assetLot.Data.MinimumLayer = lotInfo.MinimumLayer;
			assetLot.IsSaveDirty = true;
		});
	}

	public void OnClickSetIntroStoryboard()
	{
		AssetHousehold houseHold = HouseholdManager.Instance.CurrentHousehold;
		_ = houseHold.Data.IntroStoryBoard;
		StoryboardIntroHouseholdData newStoryboardIntroHouseholdData = new StoryboardIntroHouseholdData
		{
			Storyboard = houseHold.Data.IntroStoryBoard
		};
		UI.Get<UIInspectorPopup>(base.PlayerOwnerIndex).Show(newStoryboardIntroHouseholdData, "UIInspectorPopup_StoryboardForHousehold", null, null, delegate
		{
			houseHold.Data.IntroStoryBoard = newStoryboardIntroHouseholdData.Storyboard;
			houseHold.IsSaveDirty = true;
		});
	}

	public void OnChangeFrontSegment(int increment)
	{
		_lot.FrontSegmentIndex = (_lot.Segments.Count + _lot.FrontSegmentIndex + increment) % _lot.Segments.Count;
		SegmentObject segment = _lot.Segments[_lot.FrontSegmentIndex].Segment;
		Vector3 vector = (segment.NodeA.Position + segment.NodeB.Position) / 2f;
		vector.y = TerrainManager.Instance.GetHeightAtWorldPosition(vector);
		WidgetProfile widgetFrontLotSegment = Settings.Get<Widgets>().WidgetFrontLotSegment;
		_frontWidgetVisualData = widgetFrontLotSegment.WidgetVisuals[0];
		if (_frontLotWidget == null)
		{
			_frontLotWidget = WidgetManager.Instance.CreateWidget(0, widgetFrontLotSegment.GUID, "FrontOfLotWidget");
			_frontLotWidget.MeshFilter.mesh = AssetManager.Instance.GetMesh(_frontWidgetVisualData.MeshGUID);
			_frontLotWidget.MeshRenderer.material = MaterialBuilder.Init().WithShaderDefiner(_frontWidgetVisualData.ShaderDefiner).WithColor(_frontWidgetVisualData.Color)
				.BuildNew();
			_frontLotWidget.transform.localScale = _frontWidgetVisualData.Scale;
		}
		_frontLotWidget.transform.position = vector + (Vector3)_frontWidgetVisualData.Offset;
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(_lot.LotGUID);
		lotByGUID.Data.SavedGridData = new AssetLotGridData();
		lotByGUID.TempGridData.CellDimension = 0f;
		TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
	}

	public void SetBuildOnThisLotAnywhere()
	{
		Player player = base.PlayerOwner.Player;
		if (player.LotBuiltOnAnywhere == _lot.LotGUID)
		{
			player.LotBuiltOnAnywhere = 0uL;
		}
		else
		{
			player.LotBuiltOnAnywhere = _lot.LotGUID;
		}
		BuildOnThisLotAnywhere.color = ((player.LotBuiltOnAnywhere == _lot.LotGUID) ? Color.green : Color.red);
	}

	protected override void OnHidden()
	{
		WidgetManager.Instance.DestroyWidgets(0, Settings.Get<Widgets>().WidgetFrontLotSegment.GUID);
	}

	public void ChangeImpostorEntrance()
	{
		AssetLot assetLot = AssetManager.Instance.GetAsset(_lot.LotGUID) as AssetLot;
		if (assetLot.Data.ImpostorEntrancePosition == Vector3.zero)
		{
			if (_lot.FrontSegmentIndex == -1)
			{
				_lot.FrontSegmentIndex = 0;
			}
			SegmentObject segment = _lot.Segments[_lot.FrontSegmentIndex].Segment;
			if (segment != null)
			{
				assetLot.Data.ImpostorEntrancePosition = segment.GetCenter();
			}
			assetLot.Data.ImpostorEntrancePosition = Vector3.Lerp(assetLot.Data.ImpostorEntrancePosition, _lot.AveragePosition, 0.2f);
		}
		assetLot.IsSaveDirty = true;
		SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
		{
			PlayerIndex = 0,
			LotToChangeImpostorEntrance = assetLot.Data
		});
	}

	public void RefreshThumbnail()
	{
		if (InputManager.ControlOrCommand)
		{
			AssetLot lotAsset = LotManager.Instance.GetLotByGUID(_lot.LotGUID);
			PremadeLotThumbnailManager.Instance.CreateRequest(_lot.LotGUID, delegate
			{
				lotAsset.SaveThumbnailTexture(PremadeLotThumbnailManager.Instance.CurrentThumbnail);
				LotThumbnail.sprite = lotAsset.ThumbnailSprite;
			});
		}
	}

	public void ToggleDevView(bool toggle)
	{
		_devView = toggle;
		BuildOnThisLotAnywhere.gameObject.SetActive(_devView);
		DebugLotGUID.SetActive(_devView);
		SetIntroStoryboard.SetActive(_devView);
	}

	public bool HasLotLoadingRequests()
	{
		return GameLoadingManager.Instance.HasRequests;
	}

	public void ResetProxyLot()
	{
		Player.SaveStatus saveStatus = PlayerManager.Instance.HybridPlayer1.Player.CanSave();
		if (saveStatus != Player.SaveStatus.CanSave)
		{
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("Error_CannotSaveRightNow_" + saveStatus));
			return;
		}
		ulong lotTypeGUID = _lot.GetLotTypeGUID();
		int proxyCost = 0;
		if (lotTypeGUID == Settings.Get<LotTypes>().DefaultLotType && _lotIsOwnedByPlayer)
		{
			int num = LotManager.Instance.GetLotValue(_lot.LotGUID) - MoneyManager.GetLotTerrainCost(_lot.SurfaceArea);
			proxyCost = LotManager.Instance.GetLotValue(_lot.ProxyPremadeLotGUID, forceUseCached: true) - MoneyManager.GetLotTerrainCost(_lot.SurfaceArea);
			if (MoneyManager.Instance.Money + num < proxyCost)
			{
				UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowErrorOk(TranslationManager.Get("UIPrompt_ResetLotNotEnoughMoney", proxyCost - num - MoneyManager.Instance.Money), null, 0uL);
				return;
			}
		}
		UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIPrompt_ResetLotTitle", "UIPrompt_ResetLotMessage", delegate
		{
			if (_lotIsOwnedByPlayer)
			{
				StartCoroutine(ResetOwnedLot(proxyCost));
			}
			else
			{
				StartCoroutine(ResetNonOwnedLot());
			}
		}, defaultIsYes: true, null, 0uL, 0uL);
	}

	private IEnumerator ResetNonOwnedLot()
	{
		LotManager.Instance.BulldozeLot(_lot.LotGUID, 0, doNotShowPrompt: true, doNotClearUndoStack: false, doNotGiveMoney: true, fromPlayer: true);
		yield return new WaitForEndOfFrame();
		_lot.IsUsingProxyPremadeLot = true;
		AssetManager.Instance.DeleteAsset(_lot.LotGUID);
		TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
		ResetProxyLotButton.SetActive(value: false);
		AssetLot assetLot = LotManager.Instance.GetLotByGUID(_lot.ProxyPremadeLotGUID);
		if (assetLot == null)
		{
			assetLot = AssetManager.Instance.GetAsset(_lot.ProxyPremadeLotGUID) as AssetLot;
			assetLot.TriggerLoadProcess();
		}
		assetLot.IsProxyLot = true;
		assetLot.OverridePosition = _lot.AveragePosition;
		assetLot.ForceImpostor = true;
		GameLoadingManager.Instance.CreateRequest(assetLot, fromVisit: false);
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.WaitingToLoadInLot == _lot.LotGUID)
			{
				character.WaitingToLoadInLot = _lot.ProxyPremadeLotGUID;
			}
		}
		yield return new WaitForEndOfFrame();
		StartCoroutine(WaitForLoadToSave());
	}

	private IEnumerator ResetOwnedLot(int proxyCost)
	{
		LotManager.Instance.BulldozeLot(_lot.LotGUID, 0, doNotShowPrompt: true, doNotClearUndoStack: false, proxyCost == 0, fromPlayer: true);
		yield return new WaitForEndOfFrame();
		AssetManager.Instance.DeleteAsset(_lot.LotGUID);
		yield return new WaitForEndOfFrame();
		ulong oldLotGUID = _lot.LotGUID;
		ulong newLotGUID = LotManager.Instance.CopyProxyLot(_lot.LotGUID, _lot.ProxyPremadeLotGUID, proxyCost);
		yield return new WaitForEndOfFrame();
		HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Remove(oldLotGUID);
		HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.AddUnique(newLotGUID);
		HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
		TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
		StartCoroutine(WaitForLoadToSave());
	}

	private IEnumerator WaitForLoadToSave()
	{
		while (GameLoadingManager.Instance.HasRequests)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForEndOfFrame();
		GameSavingManager.Instance.CreateRequest(fromAutoSave: false, isCopyingSaveAsDefaultTown: false);
		Hide();
	}
}
