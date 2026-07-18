using System.Collections.Generic;
using UnityEngine;

public class UIKeyBindingTips : UIWindow
{
	[Header("References")]
	public UIList UIList;

	private List<BindingTipItemData> _data = new List<BindingTipItemData>();

	private void Update()
	{
		int index = 0;
		foreach (BindingTipItemData datum in _data)
		{
			UIList.GetItemAtIndex<UIKeyBindingTipsItem>(index++).Init(this, datum);
		}
		UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		for (int i = 0; i < _data.Count; i++)
		{
			if (Time.frameCount > _data[i].AddedAtFrame + 2)
			{
				_data.RemoveAt(i);
				i--;
			}
		}
		base.IsVisible = _data.Count > 0 && base.PlayerOwner.Player.ShowUI;
	}

	public void AddBindingTip(string translationKey, string inputActionNameOrSpriteName)
	{
		foreach (BindingTipItemData datum in _data)
		{
			if (datum.TranslationKey == translationKey)
			{
				datum.AddedAtFrame = Time.frameCount;
				return;
			}
		}
		BindingTipItemData bindingTipItemData = new BindingTipItemData();
		bindingTipItemData.TranslationKey = translationKey;
		bindingTipItemData.InputActionNameOrSpriteName = inputActionNameOrSpriteName;
		bindingTipItemData.AddedAtFrame = Time.frameCount;
		_data.Add(bindingTipItemData);
	}
}
