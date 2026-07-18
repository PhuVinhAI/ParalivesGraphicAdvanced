using System;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIColorWidgetSquare : UIColorWidgetBase
{
	public RectTransform ImageColorWheel;

	public RectTransform ImageColorWheelCursor;

	public Texture2D TextureColorWheel;

	public float CursorDistanceFromCenterOfWheel;

	public RectTransform SquareColorWheel;

	public Image SquareColorWheelImage;

	public RectTransform SquareColorWheelCursor;

	private Material _squareColorMaterial;

	private SpecializedColorWheel _colorWheel;

	private Color _color0;

	private Color _color1;

	private Color _color2;

	private Color _color3;

	private bool _dragging;

	public override void UpdateColor(HSVColor color)
	{
		base.UpdateColor(color);
		float h = color.H;
		float s = color.S;
		float v = color.V;
		Vector2 normalized = RotateVector(Vector2.up, h * -360f).normalized;
		ImageColorWheelCursor.anchoredPosition = normalized * CursorDistanceFromCenterOfWheel;
		_color0 = Color.HSVToRGB(h, 1f, 0f);
		_color1 = Color.HSVToRGB(h, 0f, 1f);
		_color2 = Color.HSVToRGB(h, 1f, 1f);
		_color3 = Color.HSVToRGB(h, 0f, 0f);
		if (_squareColorMaterial == null)
		{
			_squareColorMaterial = new Material(SquareColorWheelImage.material);
			SquareColorWheelImage.material = _squareColorMaterial;
		}
		_squareColorMaterial.SetColor("_Color0", _color0);
		_squareColorMaterial.SetColor("_Color1", _color1);
		_squareColorMaterial.SetColor("_Color2", _color2);
		_squareColorMaterial.SetColor("_Color3", _color3);
		SquareColorWheelCursor.anchoredPosition = new Vector2(SquareColorWheel.sizeDelta.x * s, SquareColorWheel.sizeDelta.y * v);
		static Vector2 RotateVector(Vector2 result, float degrees)
		{
			float num = Mathf.Sin(degrees * ((float)Math.PI / 180f));
			float num2 = Mathf.Cos(degrees * ((float)Math.PI / 180f));
			float x = result.x;
			float y = result.y;
			result.x = num2 * x - num * y;
			result.y = num * x + num2 * y;
			return result;
		}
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
			float num = CursorDistanceFromCenterOfWheel * 0.5f;
			localPoint = localPoint.normalized * num;
			Color colorWheelPixel = ColorWheelUtility.GetColorWheelPixel(new Vector2(localPoint.x / num / 2f + 0.5f, localPoint.y / num / 2f + 0.5f));
			colorWheelPixel.a = 1f;
			if (colorWheelPixel != Color.black)
			{
				Color.RGBToHSV(colorWheelPixel, out var H, out var _, out var _);
				OnUserChangedHSV(H);
			}
			_dragging = true;
		}
	}

	public void OnColorSquareDragged()
	{
		if (!Input.GetMouseButton(0))
		{
			return;
		}
		Vector2 localPoint = Vector2.zero;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(SquareColorWheel, Input.mousePosition, base.UICamera, out localPoint))
		{
			float num = SquareColorWheel.sizeDelta.x / 2f;
			float num2 = SquareColorWheel.sizeDelta.y / 2f;
			Vector2 vector = new Vector2(localPoint.x / num / 2f + 0.5f, localPoint.y / num2 / 2f + 0.5f);
			Vector2 t = new Vector2(Mathf.Clamp(vector.x, 0f, 1f), Mathf.Clamp(vector.y, 0f, 1f));
			Settings.Get<Audio>().Swatches.AudioDragSpecializedColorWheel.Play(new AudioUserActionData
			{
				Float = (vector.x + vector.y) / 2f,
				Vector2 = vector
			});
			SquareColorWheelCursor.anchoredPosition = new Vector2(SquareColorWheel.sizeDelta.x * t.x, SquareColorWheel.sizeDelta.y * t.y);
			HSVColor hSVColor = new HSVColor(ColorExtensions.BiliniearInterpolateColor(_color0, _color1, _color2, _color3, t));
			if (base.UIColorWidget.LastHSVColor.H != 0f && hSVColor.H == 0f)
			{
				hSVColor.H = base.UIColorWidget.LastHSVColor.H;
			}
			if (hSVColor.S == 0f)
			{
				hSVColor.S = t.x;
			}
			OnUserChangedHSV(hSVColor, 0uL);
			_dragging = true;
		}
	}

	private void Update()
	{
		float num = ImageColorWheelCursor.anchoredPosition.magnitude / (CursorDistanceFromCenterOfWheel * 0.5f);
		if (_dragging)
		{
			Settings.Get<Audio>().Swatches.AudioDragColorWheel.Play(new AudioUserActionData
			{
				Float = num,
				Vector2 = ImageColorWheelCursor.anchoredPosition
			});
		}
		_dragging = false;
	}

	private void OnDestroy()
	{
		UnityEngine.Object.Destroy(_squareColorMaterial);
	}
}
