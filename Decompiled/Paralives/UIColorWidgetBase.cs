using UnityEngine;

public class UIColorWidgetBase : MonoBehaviour
{
	public delegate void UserChangedColor(HSVColor newColor, ulong paletteColorID);

	public Sprite IconWidget;

	protected UIColorWidget UIColorWidget { get; private set; }

	protected Camera UICamera { get; private set; }

	public event UserChangedColor ActionUserChangedColor;

	public void Init(UIColorWidget uiColorWidget, UserChangedColor userChangedColorCallback)
	{
		UIColorWidget = uiColorWidget;
		ActionUserChangedColor += userChangedColorCallback.Invoke;
		UICamera = GetComponentInParent<Canvas>().worldCamera;
	}

	public virtual void UpdateColor(HSVColor color)
	{
	}

	protected void OnUserChangedRGB(Color newColor, ulong paletteColorID = 0uL)
	{
		this.ActionUserChangedColor?.Invoke(new HSVColor(newColor), paletteColorID);
	}

	protected void OnUserChangedHSV(HSVColor newColor, ulong paletteColorID = 0uL)
	{
		this.ActionUserChangedColor?.Invoke(newColor, paletteColorID);
	}

	protected void OnUserChangedHSV(float newH = -1f, float newS = -1f, float newV = -1f)
	{
		float h = UIColorWidget.LastHSVColor.H;
		float s = UIColorWidget.LastHSVColor.S;
		float v = UIColorWidget.LastHSVColor.V;
		if (newH != -1f)
		{
			h = newH;
		}
		if (newS != -1f)
		{
			s = newS;
		}
		if (newV != -1f)
		{
			v = newV;
		}
		HSVColor newColor = new HSVColor(h, s, v, UIColorWidget.LastHSVColor.A);
		this.ActionUserChangedColor?.Invoke(newColor, 0uL);
	}
}
