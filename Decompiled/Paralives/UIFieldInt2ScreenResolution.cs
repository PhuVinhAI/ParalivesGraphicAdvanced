using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class UIFieldInt2ScreenResolution : UIField
{
	public override void SetValue(object fieldObject)
	{
		UIFieldGameObject.ButtonActionLabel.text = $"{Screen.width} x {Screen.height}";
	}

	public override void OnActionButtonClicked()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		Resolution[] resolutions = Screen.resolutions;
		int2 int5 = new int2(0, 0);
		for (int i = 0; i < resolutions.Length; i++)
		{
			Resolution resolution = resolutions[i];
			if (resolution.width != int5.x || resolution.height != int5.y)
			{
				bool isOn = Screen.width == resolution.width && Screen.height == resolution.height;
				list.Add(new UIContextMenuItemData
				{
					ItemName = $"{resolution.width} x {resolution.height}",
					ItemIndex = i,
					IsOn = isOn
				});
				int5 = new int2(resolution.width, resolution.height);
			}
		}
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>();
		uIContextMenuWidget.Show(UIFieldGameObject.ButtonAction.GetComponent<RectTransform>(), list.ToArray());
		uIContextMenuWidget.ActionUserSelectedItems += OnItemsSelected;
	}

	private void OnItemsSelected(UIContextMenuItemData[] selectedItems)
	{
		int itemIndex = selectedItems[0].ItemIndex;
		Resolution resolution = Screen.resolutions[itemIndex];
		Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
		SetFieldValue(new int2(resolution.width, resolution.height));
	}
}
