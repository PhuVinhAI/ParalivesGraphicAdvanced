using Setting;

public class UISelectedLotItemLayerSelection : UISelectedElement
{
	private ItemObjectRoot _currentRoot;

	public UISelectedLotItemLayerSelection(ItemObjectRoot currentRoot)
	{
		_currentRoot = currentRoot;
	}

	public override bool HasDelegate()
	{
		return true;
	}

	public override void ElementInteraction(int playerIndex)
	{
		Settings.Get<Audio>().BuildMode.AudioSelectItem.Play();
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>(playerIndex);
		LotItemLayer[] allLotItemLayers = Settings.Get<LotItemLayers>().AllLotItemLayers;
		UIContextMenuItemData[] array = new UIContextMenuItemData[allLotItemLayers.Length + 1];
		array[0] = new UIContextMenuItemData
		{
			ItemName = "None",
			IsOn = (_currentRoot.LotLayer == 0),
			ClickAction = delegate
			{
				OnLotLayerChanged(0uL);
			}
		};
		for (int num = 0; num < allLotItemLayers.Length; num++)
		{
			LotItemLayer lotItemLayer = allLotItemLayers[num];
			array[num + 1] = new UIContextMenuItemData
			{
				ItemName = lotItemLayer.DisplayName,
				IsOn = (_currentRoot.LotLayer == lotItemLayer.GUID),
				ClickAction = delegate
				{
					OnLotLayerChanged(lotItemLayer.GUID);
				}
			};
		}
		uIContextMenuWidget.Show(ButtonRect, array);
	}

	private void OnLotLayerChanged(ulong lotLayerGUID)
	{
		_currentRoot.LotLayer = lotLayerGUID;
	}
}
