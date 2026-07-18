using UnityEngine;
using UnityEngine.UI;

public class UIFieldColor : UIField
{
	public Color CurrentColor { get; private set; }

	public override void SetValue(object fieldObject)
	{
		CurrentColor = (Color)fieldObject;
		UIFieldGameObject.ButtonActionLabel.text = "#" + ColorUtility.ToHtmlStringRGBA(CurrentColor);
		Color color = new Color(CurrentColor.r, CurrentColor.g, CurrentColor.b, 1f);
		UIFieldGameObject.ButtonAction.GetComponent<Image>().color = color;
		UIFieldGameObject.ButtonActionLabel.color = color;
	}

	public override void OnActionButtonClicked()
	{
		UI.Get<UIColorPicker>(base.ComponentVisual.UIInspector.PlayerOwnerIndex).Show(CurrentColor, OnColorChanged, forceAlphaTo1: true);
	}

	public void OnColorChanged(Color color, ulong paletteColorID)
	{
		CurrentColor = color;
		SetFieldValue(color);
	}

	public override void DestroyField()
	{
		base.DestroyField();
		UIColorPicker orNull = UI.GetOrNull<UIColorPicker>(base.ComponentVisual.UIInspector.PlayerOwnerIndex);
		if (orNull != null)
		{
			orNull.Hide();
		}
	}
}
