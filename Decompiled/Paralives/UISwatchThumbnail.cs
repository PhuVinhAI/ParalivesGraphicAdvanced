using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UISwatchThumbnail : MonoBehaviour
{
	public GameObject ThumbnailHair;

	public GameObject ThumbnailOneColor;

	public GameObject ThumbnailTwoColors;

	public GameObject ThumbnailThreeColors;

	public GameObject ThumbnailFourColors;

	public GameObject ThumbnailPattern;

	[Header("Icons")]
	public GameObject DefaultSwatchIcon;

	public GameObject UserSwatchIcon;

	public GameObject FromWorkshopModIcon;

	public GameObject LocalModIcon;

	private GameObject _activeThumbnail;

	private bool _isThumbnailAuto;

	private bool _isUserCreated;

	private ulong _swatchGroupGUID;

	private ulong _currentPattern;

	private Image _patternImage;

	private Material _material;

	private List<Image> _images = new List<Image>();

	public void ShowThumbnail(SwatchThumbnailType type, ulong groupGUID, bool isDefault = false, bool isUserCreated = false, bool fromWorkshop = false, bool fromLocalMod = false)
	{
		ThumbnailHair.SetActive(value: false);
		ThumbnailOneColor.SetActive(value: false);
		ThumbnailTwoColors.SetActive(value: false);
		ThumbnailThreeColors.SetActive(value: false);
		ThumbnailFourColors.SetActive(value: false);
		ThumbnailPattern.SetActive(value: false);
		_ = _activeThumbnail;
		switch (type)
		{
		case SwatchThumbnailType.Hair:
			_activeThumbnail = ThumbnailHair;
			ThumbnailHair.SetActive(value: true);
			break;
		case SwatchThumbnailType.OneColor:
			_activeThumbnail = ThumbnailOneColor;
			ThumbnailOneColor.SetActive(value: true);
			break;
		case SwatchThumbnailType.TwoColors:
			_activeThumbnail = ThumbnailTwoColors;
			ThumbnailTwoColors.SetActive(value: true);
			break;
		case SwatchThumbnailType.ThreeColors:
			_activeThumbnail = ThumbnailThreeColors;
			ThumbnailThreeColors.SetActive(value: true);
			break;
		default:
			_activeThumbnail = ThumbnailFourColors;
			ThumbnailFourColors.SetActive(value: true);
			break;
		}
		_isThumbnailAuto = type == SwatchThumbnailType.Auto;
		_isUserCreated = isUserCreated;
		_swatchGroupGUID = groupGUID;
		bool flag = ModManager.Instance.ModBeingEdited != 0;
		DefaultSwatchIcon.SetActive(isDefault && flag);
		UserSwatchIcon.SetActive(isUserCreated && !fromWorkshop);
		FromWorkshopModIcon.SetActive(fromWorkshop && !fromLocalMod);
		LocalModIcon.SetActive(fromLocalMod && !fromWorkshop);
	}

	public void UpdateThumbnailColors(Color[] colors, ulong patternGUID = 0uL)
	{
		SwatchGroup item = SwatchManager.SwatchSettings.GetSwatchGroupAndIndexByGUID(_swatchGroupGUID).swatchGroup;
		bool flag = patternGUID != 0L && patternGUID != Settings.Get<Patterns>().DefaultPattern;
		_activeThumbnail.SetActive(!flag);
		ThumbnailPattern.SetActive(flag);
		if (flag)
		{
			PatternItem patternByGUID = Settings.Get<Patterns>().GetPatternByGUID(patternGUID);
			if (_patternImage == null)
			{
				_patternImage = ThumbnailPattern.transform.GetChild(0).GetChild(0).GetComponentInChildren<Image>();
			}
			Color[] array = new Color[patternByGUID.NbColors];
			for (int i = 0; i < patternByGUID.NbColors; i++)
			{
				array[i] = _patternImage.material.GetColor("_Color" + (i + 1));
			}
			if (_currentPattern == patternGUID && SwatchManager.Instance.CompareColorsBasedOnFirstArray(array, colors))
			{
				return;
			}
			_currentPattern = patternGUID;
			if (_material == null)
			{
				_material = new Material(_patternImage.material);
			}
			_material.SetTexture("_PatternMask", AssetManager.Instance.GetTexture(patternByGUID.TextureGUID));
			for (int j = 0; j < patternByGUID.NbColors; j++)
			{
				if (colors.Length > j)
				{
					_material.SetColor("_Color" + (j + 1), colors[j]);
				}
			}
			_patternImage.material = _material;
			return;
		}
		_activeThumbnail.GetComponentsInChildren(_images);
		Color[] array2 = new Color[_images.Count];
		for (int k = 0; k < _images.Count; k++)
		{
			array2[k] = _images[k].color;
		}
		if (SwatchManager.Instance.CompareColors(colors, array2))
		{
			return;
		}
		if (_isThumbnailAuto)
		{
			switch (colors.Length)
			{
			case 1:
				ShowThumbnail(SwatchThumbnailType.OneColor, _swatchGroupGUID, _isUserCreated);
				break;
			case 2:
				ShowThumbnail(SwatchThumbnailType.TwoColors, _swatchGroupGUID, _isUserCreated);
				break;
			case 3:
				ShowThumbnail(SwatchThumbnailType.ThreeColors, _swatchGroupGUID, _isUserCreated);
				break;
			default:
				ShowThumbnail(SwatchThumbnailType.FourColors, _swatchGroupGUID, _isUserCreated);
				break;
			}
		}
		List<Color> list = new List<Color>();
		for (int l = 0; l < colors.Length; l++)
		{
			if (item == null || item.ColorsVisibility.HasFlag((ColorsVisibility)(1 << l)))
			{
				list.Add(colors[l]);
			}
		}
		for (int m = 0; m < list.Count; m++)
		{
			if (m < _images.Count)
			{
				_images[m].color = list[m];
			}
		}
	}

	public void UpdateDefaultIcon(bool active)
	{
		DefaultSwatchIcon.SetActive(active);
	}
}
