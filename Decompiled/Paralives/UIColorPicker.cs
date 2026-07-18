using UnityEngine;

public class UIColorPicker : UIWindow
{
	public delegate void UserChangedColor(Color newColor, ulong paletteColorID);

	[Header("References")]
	public UIColorWidget UIColorWidget;

	private HSVColor _currentColor;

	public event UserChangedColor ActionUserChangedColor;

	public void Show(Color currentColor, UserChangedColor userChangedColorCallback, bool forceAlphaTo1 = false, ColorWidgetAllowed allowedColorWidgets = ColorWidgetAllowed.All)
	{
		this.ActionUserChangedColor = userChangedColorCallback.Invoke;
		_currentColor = new HSVColor(currentColor);
		UIColorWidget.SetCurrentWidgetFromPlayerPrefs();
		UIColorWidget.ColorWidgetAllowed = allowedColorWidgets;
		UIColorWidget.UpdateColor(_currentColor);
		UIColorWidget.AddColorChangedObserver(ValidateColor);
		UIColorWidget.AlphaForcedTo1 = forceAlphaTo1;
		UIStyleCreation uIStyleCreation = UI.Get<UIStyleCreation>(base.PlayerOwnerIndex);
		if (uIStyleCreation.IsVisible)
		{
			uIStyleCreation.Hide();
		}
		Show();
	}

	public void ValidateColor(Color color, ulong paletteColorID)
	{
		this.ActionUserChangedColor?.Invoke(color, paletteColorID);
	}

	public override void Back()
	{
		Hide();
	}
}
