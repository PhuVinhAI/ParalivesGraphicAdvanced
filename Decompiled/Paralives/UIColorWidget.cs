using System.Text.RegularExpressions;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIColorWidget : MonoBehaviour
{
	public delegate void UserChangedColor(Color newColor, ulong paletteColorID);

	[Header("References")]
	public TMP_InputField LabelHEXColorCode;

	public Image ImagePreviousColor;

	public Image ImageCurrentColor;

	public Image ImageButtonCurrentWidget;

	public GameObject ButtonChangeColorWidget;

	[Header("All different color interfaces")]
	public UIColorWidgetBase[] ColorWidgets;

	public int PlayerOwnerIndex = -1;

	private SpecializedColorWheel _specializedColorWheel;

	private const string _colorWidgetTypePrefKey = "ColorWidgetType";

	public HSVColor PreviousColor { get; set; } = new HSVColor(Color.white);

	public HSVColor LastHSVColor { get; set; }

	public ColorWidgetTypes CurrentWidgetIndex { get; set; }

	public UIColorWidgetBase CurrentWidget => ColorWidgets[(int)CurrentWidgetIndex];

	public ColorWidgetAllowed ColorWidgetAllowed { get; set; }

	public bool AlphaForcedTo1 { get; set; }

	public event UserChangedColor ActionUserChangedColor;

	public void AddColorChangedObserver(UserChangedColor userChangedColorCallback)
	{
		this.ActionUserChangedColor = userChangedColorCallback.Invoke;
	}

	private void Awake()
	{
		UIColorWidgetBase[] colorWidgets = ColorWidgets;
		for (int i = 0; i < colorWidgets.Length; i++)
		{
			colorWidgets[i].Init(this, OnUserChangedColor);
		}
		Update();
	}

	private void Update()
	{
		UIColorWidgetBase[] colorWidgets = ColorWidgets;
		foreach (UIColorWidgetBase uIColorWidgetBase in colorWidgets)
		{
			bool flag = CurrentWidget == uIColorWidgetBase;
			uIColorWidgetBase.gameObject.SetActive(flag);
			if (flag)
			{
				ImageButtonCurrentWidget.sprite = CurrentWidget.IconWidget;
			}
		}
		if (CurrentWidgetIndex == ColorWidgetTypes.SpecializedColorWheel && _specializedColorWheel == null)
		{
			NextWidget();
		}
	}

	public void UpdateColor(HSVColor color)
	{
		if (AlphaForcedTo1)
		{
			color.A = 1f;
		}
		PreviousColor = color;
		LastHSVColor = color;
		ImageCurrentColor.color = color.AsRGB();
		LabelHEXColorCode.text = ColorUtility.ToHtmlStringRGB(color.AsRGB());
		ButtonChangeColorWidget.SetActive(ColorWidgetAllowed == ColorWidgetAllowed.All);
		if (ColorWidgetAllowed == ColorWidgetAllowed.PalettesOnly)
		{
			CurrentWidgetIndex = ColorWidgetTypes.Palettes;
		}
		else if (ColorWidgetAllowed == ColorWidgetAllowed.NoPalettes && CurrentWidgetIndex == ColorWidgetTypes.Palettes)
		{
			CurrentWidgetIndex = ColorWidgetTypes.SquareWheel;
		}
		if (CurrentWidgetIndex == ColorWidgetTypes.SpecializedColorWheel && _specializedColorWheel == null)
		{
			CurrentWidgetIndex = ColorWidgetTypes.SquareWheel;
		}
		UIColorWidgetBase[] colorWidgets = ColorWidgets;
		for (int i = 0; i < colorWidgets.Length; i++)
		{
			colorWidgets[i].UpdateColor(color);
		}
	}

	public void SetCurrentWidgetFromPlayerPrefs()
	{
		if (PlayerPrefs.HasKey("ColorWidgetType"))
		{
			CurrentWidgetIndex = (ColorWidgetTypes)PlayerPrefs.GetInt("ColorWidgetType");
		}
	}

	public void EndColorHEX()
	{
		Regex regex = new Regex("^[a-fA-F0-9]+");
		string text = LabelHEXColorCode.text;
		if (text[0] == '#')
		{
			text = text.Substring(1);
			LabelHEXColorCode.text = text;
		}
		if (!regex.IsMatch(text))
		{
			text = ColorUtility.ToHtmlStringRGB(PreviousColor.AsRGB());
		}
		Color color = Color.white;
		HSVColor hSVColor = new HSVColor(1f, 1f, 1f);
		if (!ColorUtility.TryParseHtmlString("#" + text, out color))
		{
			hSVColor = PreviousColor;
			color = PreviousColor.AsRGB();
		}
		else
		{
			hSVColor = new HSVColor(color);
		}
		UIColorWidgetBase[] colorWidgets = ColorWidgets;
		for (int i = 0; i < colorWidgets.Length; i++)
		{
			colorWidgets[i].UpdateColor(hSVColor);
		}
		ImageCurrentColor.color = color;
		OnUserChangedColor(hSVColor, 0uL);
	}

	private void OnUserChangedColor(HSVColor newColor, ulong paletteColorID)
	{
		UpdateColor(newColor);
		this.ActionUserChangedColor?.Invoke(newColor.AsRGB(), paletteColorID);
	}

	public void SetToPreviousColor()
	{
	}

	public void CarouselCurrentWidget()
	{
		Settings.Get<Audio>().Swatches.AudioSwitchColorWidget.Play();
		NextWidget();
		if (CurrentWidgetIndex == ColorWidgetTypes.SpecializedColorWheel && _specializedColorWheel == null)
		{
			NextWidget();
		}
	}

	public UIColorWidgetSpecializedColorWheel GetSpecializedColorWheel()
	{
		return (UIColorWidgetSpecializedColorWheel)ColorWidgets[3];
	}

	public UIColorWidgetSpecializedColorWheel GetSquareColorWheel()
	{
		return (UIColorWidgetSpecializedColorWheel)ColorWidgets[0];
	}

	private void NextWidget()
	{
		CurrentWidgetIndex = (ColorWidgetTypes)((int)(CurrentWidgetIndex + 1) % ColorWidgets.Length);
		if (CurrentWidgetIndex != ColorWidgetTypes.SpecializedColorWheel)
		{
			PlayerPrefs.SetInt("ColorWidgetType", (int)CurrentWidgetIndex);
			PlayerPrefs.Save();
		}
	}

	public void SetSpecializedWheel(SpecializedColorWheel specializedWheel, SpecializedColor startingcolor, Vector2? startingPosition)
	{
		_specializedColorWheel = specializedWheel;
		if (specializedWheel != null)
		{
			GetSpecializedColorWheel().InitSpecializedWheel(_specializedColorWheel, startingcolor, startingPosition);
		}
	}
}
