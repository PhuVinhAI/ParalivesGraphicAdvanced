using Setting;
using UnityEngine;

public class UIColorWidgetWheelBar : UIColorWidgetBase
{
	public RectTransform ImageColorWheel;

	public RectTransform ImageColorWheelCursor;

	public RectTransform ImageDarknessWheel;

	public RectTransform ImageDarknessWheelCursor;

	public Texture2D TextureColorWheel;

	private bool _draggedWheel;

	private bool _draggedBar;

	public override void UpdateColor(HSVColor color)
	{
		base.UpdateColor(color);
		ImageColorWheelCursor.anchoredPosition = ColorWheelUtility.GetColorWheelNormalizedCoordsFromColor(color) * 250f;
		ImageDarknessWheelCursor.anchoredPosition = new Vector3(ImageDarknessWheelCursor.localPosition.x, (1f - color.V) * -242f);
	}

	public void OnColorWheelDragged()
	{
		if (!Input.GetMouseButton(0))
		{
			return;
		}
		Vector2 localPoint = Vector2.zero;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(ImageColorWheel, Input.mousePosition, base.UICamera, out localPoint))
		{
			float num = 122f;
			if (localPoint.magnitude > num)
			{
				localPoint = localPoint.normalized * num;
			}
			Color colorWheelPixel = ColorWheelUtility.GetColorWheelPixel(new Vector2(localPoint.x / num / 2f + 0.5f, localPoint.y / num / 2f + 0.5f));
			colorWheelPixel.a = 1f;
			if (colorWheelPixel != Color.black)
			{
				Color.RGBToHSV(colorWheelPixel, out var H, out var S, out var _);
				OnUserChangedHSV(H, S);
			}
			_draggedWheel = true;
		}
	}

	public void OnDarknessBarDragged()
	{
		if (Input.GetMouseButton(0))
		{
			Vector2 localPoint = Vector2.zero;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(ImageDarknessWheel, Input.mousePosition, base.UICamera, out localPoint))
			{
				float num = 242f;
				float newV = Mathf.Clamp((localPoint.y + num * 0.5f) / num, 0f, 1f);
				OnUserChangedHSV(-1f, -1f, newV);
				_draggedBar = true;
			}
		}
	}

	private void Update()
	{
		float num = ImageColorWheelCursor.anchoredPosition.magnitude / 122f;
		if (_draggedWheel)
		{
			Settings.Get<Audio>().Swatches.AudioDragColorWheel.Play(new AudioUserActionData
			{
				Float = num,
				Vector2 = ImageColorWheelCursor.anchoredPosition
			});
		}
		if (_draggedBar)
		{
			Settings.Get<Audio>().Swatches.AudioDragDarknessBar.Play(new AudioUserActionData
			{
				Float = base.UIColorWidget.LastHSVColor.V,
				Vector2 = ImageDarknessWheelCursor.anchoredPosition
			});
		}
		_draggedWheel = (_draggedBar = false);
	}
}
