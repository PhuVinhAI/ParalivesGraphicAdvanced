using TMPro;

public class UIWorldMapItem : UIListItemBase
{
	public TextMeshProUGUI LabelTownName;

	private UIWorldMap _uiWorldMap;

	private AssetTown _assetTown;

	public void Init(UIWorldMap uiWorldMap, AssetTown assetTown)
	{
		_uiWorldMap = uiWorldMap;
		_assetTown = assetTown;
		LabelTownName.text = _assetTown.Name;
	}

	public override void OnDeactivateForPool()
	{
	}

	protected override void OnTurnedOn()
	{
	}

	protected override void OnTurnedOff()
	{
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		_uiWorldMap.LoadTown(_assetTown.GUID);
	}
}
