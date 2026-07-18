using UnityEngine;
using UnityEngine.UI;

public class WidgetAnimationCurveGraphViewKey : MonoBehaviour
{
	public RectTransform RectTransform;

	public Image Image;

	public Color Color;

	public Color SelectedColor;

	public Vector3 HoveredScale;

	public WidgetAnimationCurveGraphView WidgetAnimationCurveGraphView { get; set; }

	public int KeyIndex { get; set; }

	public void OnKeyClicked()
	{
	}

	public void UpdateIsHoveredVisual(bool isHovered)
	{
		RectTransform.localScale = (isHovered ? HoveredScale : Vector3.one);
	}

	public void UpdateIsSelectedVisual(bool isSelected)
	{
		Image.color = (isSelected ? SelectedColor : Color);
	}
}
