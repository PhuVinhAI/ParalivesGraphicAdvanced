using Paralives.UIAnimations;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UITownMapLotIcon : UIContainer
{
	[Header("References")]
	public RectTransform RectTransform;

	public Image ImageBackgroundPanel;

	public Image ImageIcon;

	public GameObject LabelForSale;

	public TooltipOpenerSimple ToolTip;

	public GameObject OwnedLotBackdrop;

	public AnimationPulseScale PulseScale;

	private UITownMap _uiTownMap;

	private LotPerimeterZoneObject _lotPerimeterZone;

	private AssetLot _lot;

	private Wall _wallSetting;

	public bool IsValid => _lotPerimeterZone != null;

	public ulong LotGUID
	{
		get
		{
			if (_lot == null)
			{
				return 0uL;
			}
			return _lot.GUID;
		}
	}

	public bool IsOnLot(ulong lotGUID)
	{
		if (_lotPerimeterZone != null)
		{
			return _lotPerimeterZone.LotGUID == lotGUID;
		}
		return false;
	}

	public void Init(UITownMap uiTownMap, LotPerimeterZoneObject lotPerimeterZone)
	{
		_wallSetting = Settings.Get<Wall>();
		_uiTownMap = uiTownMap;
		_lotPerimeterZone = lotPerimeterZone;
		_lot = LotManager.Instance.GetLotByGUID(lotPerimeterZone.RealLotGUID);
		RectTransform.anchoredPosition = Vector2.zero;
		Show();
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (_uiTownMap == null || _lotPerimeterZone == null || _lot == null)
		{
			Hide();
		}
		else
		{
			if (!_uiTownMap.IsVisible)
			{
				return;
			}
			LotTypes lotTypes = Settings.Get<LotTypes>();
			if (_lot.Data.LotTypeGUID == 0L)
			{
				_lot.Data.LotTypeGUID = lotTypes.DefaultLotType;
			}
			LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(_lot.Data.LotTypeGUID);
			bool flag = _lotPerimeterZone.HouseholdOwnerGUID == 0;
			bool flag2 = false;
			if (!flag && HouseholdManager.Instance.HasCurrentHousehold)
			{
				flag2 = HouseholdManager.Instance.CurrentHouseholdGUID == _lotPerimeterZone.HouseholdOwnerGUID;
			}
			ImageBackgroundPanel.color = (flag ? lotTypeByGUID.IconColor : (flag2 ? lotTypes.OwnedLotColor : lotTypeByGUID.IconColorWhenSold));
			ImageIcon.sprite = AssetManager.Instance.GetSprite(lotTypeByGUID.IconAsset);
			RectTransform.localScale = Vector3.one * lotTypeByGUID.IconScale;
			LabelForSale.SetActive(flag && (lotTypeByGUID.CanPurchase || lotTypes.CanBuyAllLotTypes));
			if (flag)
			{
				bool forceUseCached = _lotPerimeterZone.IsUsingProxyPremadeLot && _lotPerimeterZone.ProxyPremadeLotGUID != 0;
				if (lotTypeByGUID.CanPurchase || lotTypes.CanBuyAllLotTypes)
				{
					ToolTip.TextToShow = TranslationManager.Get("LotType_" + lotTypeByGUID.DisplayName) + " : " + FormatService.GetMoney(LotManager.Instance.GetLotValue(_lot, forceUseCached));
				}
				else
				{
					ToolTip.TextToShow = TranslationManager.Get("LotType_" + lotTypeByGUID.DisplayName);
				}
			}
			else
			{
				AssetData asset = AssetManager.Instance.GetAsset(_lotPerimeterZone.HouseholdOwnerGUID);
				if (asset != null)
				{
					AssetHouseholdData data = (asset as AssetHousehold).Data;
					ToolTip.TextToShow = TranslationManager.Get("LotType_" + lotTypeByGUID.DisplayName) + " : " + data.GetHouseholdName();
				}
			}
			OwnedLotBackdrop.SetActive(flag2);
			Vector3 averagePosition = _lotPerimeterZone.AveragePosition;
			float num = 3f;
			num = ((_lot.ImpostorObject != null) ? (num + (TerrainManager.Instance.GetHeightAtWorldPosition(averagePosition) + (float)(_lot.Data.LayerOffset * _wallSetting.DefaultWallHeightSteps) * _wallSetting.StepHeight)) : ((!WallHeightManager.Instance.LotHasLayers(LotGUID)) ? (num + TerrainManager.Instance.GetHeightAtWorldPosition(averagePosition)) : (num + WallHeightManager.Instance.GetFloorWorldY(LotGUID, _lot.Data.LayerOffset))));
			averagePosition.y = num;
			Vector3 vector = _uiTownMap.PlayerOwnerOrDefault.HybridCamera.Camera.WorldToViewportPoint(averagePosition);
			base.transform.localPosition = Vector3.zero;
			RectTransform.anchoredPosition = Vector2.zero;
			RectTransform.anchorMin = vector;
			RectTransform.anchorMax = vector;
		}
	}

	public void Clicked()
	{
		UI.Get<UILotInfo>(_uiTownMap.PlayerOwnerIndex).ShowLotData(_lotPerimeterZone);
	}
}
