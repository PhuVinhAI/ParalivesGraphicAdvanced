using System;
using TMPro;
using UnityEngine;

public class UIContextMenuWidgetItem : UIListItemBase
{
	[Header("References")]
	public TextMeshProUGUI LabelName;

	public TooltipOpenerSimple TooltipOpener;

	private Action _onClicked;

	private UIContextMenuWidget _uiContextMenuWidget;

	public UIContextMenuItemData Data { get; set; }

	public void Init(UIContextMenuWidget uiContextMenuWidget, UIContextMenuItemData itemData)
	{
		Data = itemData;
		_uiContextMenuWidget = uiContextMenuWidget;
		LabelName.text = itemData.ItemName;
		_onClicked = itemData.ClickAction;
		SetIsOnNoCallback(itemData.IsOn);
		TooltipOpener.TextToShow = itemData.ItemDescriptionToDisplayInFooterAndTooltip;
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		base.ParentUIList.DeselectAllItems();
		base.IsOn = true;
		_uiContextMenuWidget.ShouldTriggerSelectionCallback = true;
		_uiContextMenuWidget.Hide();
		_onClicked?.Invoke();
	}

	protected override void OnTurnedOn()
	{
		Data.IsOn = true;
		_uiContextMenuWidget.ShouldTriggerSelectionCallback = true;
	}

	protected override void OnTurnedOff()
	{
		Data.IsOn = false;
		_uiContextMenuWidget.ShouldTriggerSelectionCallback = true;
	}
}
