using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIColorWidgetSpecializedColorWheelItem : MonoBehaviour
{
	public GameObject Selected;

	public Image Image;

	private UIColorWidgetSpecializedColorWheel _uiColorWidgetSpecializedColorWheel;

	private SpecializedColor _color;

	public void Init(UIColorWidgetSpecializedColorWheel uiSpecializedColorWheel, SpecializedColor color, bool selected = false)
	{
		Selected.SetActive(selected);
		_uiColorWidgetSpecializedColorWheel = uiSpecializedColorWheel;
		_color = color;
		Image.color = color.DisplayColor;
	}

	public void OnColorClicked()
	{
		_uiColorWidgetSpecializedColorWheel.SpecializedColorClicked(_color);
		Selected.SetActive(value: true);
	}
}
