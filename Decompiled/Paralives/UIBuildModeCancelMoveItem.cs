using Setting;

public class UIBuildModeCancelMoveItem : UIWindow
{
	public TranslatedText ButtonSellText;

	public ParaButton ButtonCancel;

	public ParaButton ButtonSell;

	public UITooltipBuildModeCatalogItem ItemTooltip;

	public bool HasClickedCancel { get; set; }

	public ItemObjectRoot Item { get; set; }

	private void Update()
	{
		if (base.IsVisible)
		{
			if (base.PlayerOwner.Player.ItemInPlacement == null || base.PlayerOwner.Player.ItemInPlacement.Item != Item)
			{
				Hide();
				ItemTooltip.Hide();
			}
			else if (!ItemTooltip.IsVisible)
			{
				ItemTooltip.Show(BuildModeTooltipTypes.BuildModeItem, new UITooltipBuildModeCatalogData
				{
					Item = Settings.Get<Items>().GetItemByGUID(base.PlayerOwner.Player.ItemInPlacement.Item.CatalogueGUID)
				});
			}
		}
	}

	public void Init(ItemObjectRoot itemObject)
	{
		Item = itemObject;
		ButtonSell.gameObject.SetActive(!itemObject.IsLotMovementItem);
		ItemTooltip.gameObject.SetActive(!itemObject.IsLotMovementItem);
		ButtonSellText.SetParameters(itemObject.GetPrice().ToString() ?? "");
		HasClickedCancel = false;
	}

	public void OnCancel()
	{
		HasClickedCancel = true;
	}

	public void OnSell()
	{
		SystemManager.Instance.RegisterMessage(new MessageDeleteItem
		{
			ItemToDelete = Item,
			PlayerIndex = base.PlayerOwnerIndex
		});
	}

	public override void Back()
	{
		Hide();
	}
}
