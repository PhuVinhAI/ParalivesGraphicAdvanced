using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGenericSkinChoiceButton : UIListItemBase
{
	public TextMeshProUGUI Label;

	public Image ButtonBackground;

	public Color EnabledColor;

	public Color DisabledColor;

	private ulong _skinGUID;

	private List<ulong> _groupSkins = new List<ulong>();

	private UIGenericSkinChoices _ui;

	public void Init(UIGenericSkinChoices ui, string label, int price, ulong skinGUID)
	{
		_skinGUID = skinGUID;
		_groupSkins.Clear();
		_ui = ui;
		Label.text = label;
		base.Interactable = MoneyManager.Instance.CanPurchase(price);
		ButtonBackground.color = (base.Interactable ? EnabledColor : DisabledColor);
	}

	public void InitGroup(UIGenericSkinChoices ui, string label, int price, List<ulong> skinsGUID)
	{
		_skinGUID = 0uL;
		_groupSkins = skinsGUID;
		_ui = ui;
		Label.text = label;
		base.Interactable = MoneyManager.Instance.CanPurchase(price);
		ButtonBackground.color = (base.Interactable ? EnabledColor : DisabledColor);
	}

	public void Clicked()
	{
		if (_skinGUID != 0L)
		{
			_ui.SelectSkin(_skinGUID);
		}
		if (_groupSkins.Count > 0)
		{
			_ui.SelectSubgroupSkin(_groupSkins);
		}
	}
}
