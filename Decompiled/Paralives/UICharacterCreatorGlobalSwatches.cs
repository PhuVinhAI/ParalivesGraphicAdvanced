using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterCreatorGlobalSwatches : UIListItemBase
{
	[Header("References")]
	public UISwatchList SwatchList;

	public RectTransform RectTransform;

	public Toggle RecolorMatchToggle;

	public TranslatedText RecolorMatchText;

	private bool _lastAsymmetricalSideSelectedIsLeft = true;

	private int _playerOwnerIndex;

	private Dictionary<BodySides, Color[]> _previousColors = new Dictionary<BodySides, Color[]>();

	private int _framesToDirty;

	public CharacterCreatorTag Tag { get; private set; }

	private HybridPlayer PlayerOwner => PlayerManager.Instance.GetHybridPlayer(_playerOwnerIndex);

	public UICharacterCreatorContextualListHeader UICharacterCreatorAsymmetricalEquipments { get; set; }

	private AssetCharacterVisual AssetCharacterVisual => AssetCharacter.Visual;

	private AssetCharacter AssetCharacter
	{
		get
		{
			ulong selectedCharacterGUID = PlayerOwner.Player.GetSelectedCharacterGUID();
			return AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		}
	}

	public void InitGlobalSwatch(CharacterCreatorTag tag, int playerOwnerIndex, UICharacterCreatorContextualListHeader asymmetricalEquipments)
	{
		UICharacterCreatorAsymmetricalEquipments = asymmetricalEquipments;
		_playerOwnerIndex = playerOwnerIndex;
		Tag = tag;
		SwatchList.gameObject.SetActive(value: true);
		InitAsymmetry();
		UpdateSwatchList();
		RecolorMatchToggle.gameObject.SetActive(Tag.CanBeAutomaticallyRecoloredByTag != 0);
		BodySides bodySide = GetBodySide();
		if (IsBothLimbs())
		{
			_previousColors[BodySides.Right] = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, BodySides.Right);
			_previousColors[BodySides.Left] = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, BodySides.Left);
		}
		else
		{
			_previousColors[bodySide] = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, bodySide);
		}
		if (Tag.CanBeAutomaticallyRecoloredByTag != 0L)
		{
			CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(Tag.CanBeAutomaticallyRecoloredByTag);
			RecolorMatchText.Key = "UICharacterCreator_MatchItemNameColor";
			RecolorMatchText.SetParameters(TranslationManager.Get(tagByGUID.TranslationKey));
			bool globalRecoloringStatus = GlobalColorManager.Instance.GetGlobalRecoloringStatus(AssetCharacterVisual.Data, Tag.GUID);
			RecolorMatchToggle.isOn = globalRecoloringStatus;
			SetRecolor(globalRecoloringStatus);
		}
	}

	public override void OnDeactivateForPool()
	{
		base.OnDeactivateForPool();
		UIStyleCreation orNull = UI.GetOrNull<UIStyleCreation>(_playerOwnerIndex);
		if (orNull != null && orNull.IsVisible)
		{
			orNull.Hide();
		}
	}

	private void InitAsymmetry()
	{
		if (UICharacterCreatorAsymmetricalEquipments != null)
		{
			Color[] globalColorColors = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, BodySides.Left);
			Color[] globalColorColors2 = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, BodySides.Right);
			if (globalColorColors[0] != globalColorColors2[0])
			{
				_lastAsymmetricalSideSelectedIsLeft = true;
				UICharacterCreatorAsymmetricalEquipments.IsLeftLimb = true;
				UICharacterCreatorAsymmetricalEquipments.IsRightLimb = false;
			}
			else
			{
				UICharacterCreatorAsymmetricalEquipments.IsLeftLimb = true;
				UICharacterCreatorAsymmetricalEquipments.IsRightLimb = true;
			}
		}
	}

	private void UpdateSwatchList()
	{
		Color[] globalColorColors = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, GetBodySide());
		ulong selectedSwatchGUID = SwatchManager.Instance.GetSwatchByColor(globalColorColors, 0uL)?.GUID ?? 0;
		SwatchList.InitList(_playerOwnerIndex, Tag.SwatchGroup, selectedSwatchGUID, Tag.SwatchColorZoneCount, Tag.SwatchThumbnailType, OnSwatchSelected, null, -1f, null, supportsPatterns: false, null, 0uL, allowAdd: true, allowEdit: true, isGlobal: true, null, globalColorColors, null, 0uL, null, "", Tag.ColorZoneNames.ToUlongArray(), OnColorZoneNameChanged);
		SwatchList.SetSwatchPreview(OnSwatchPreview);
	}

	private void Update()
	{
		if (_framesToDirty-- > 0)
		{
			AssetCharacterVisual.Data.IsTextureDirty = true;
		}
		if (UICharacterCreatorAsymmetricalEquipments == null)
		{
			return;
		}
		Color[] globalColorColors = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, BodySides.Left);
		Color[] globalColorColors2 = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, BodySides.Right);
		if (IsBothLimbs() && globalColorColors != globalColorColors2)
		{
			if (_lastAsymmetricalSideSelectedIsLeft)
			{
				GlobalColorManager.Instance.SetGlobalColor(AssetCharacter, Tag.GUID, globalColorColors, BodySides.Right, 0, 0, 0uL);
			}
			else
			{
				GlobalColorManager.Instance.SetGlobalColor(AssetCharacter, Tag.GUID, globalColorColors2, BodySides.Left, 0, 0, 0uL);
			}
			AssetCharacterVisual.IsSaveDirty = true;
			AssetCharacterVisual.Data.IsTextureDirty = true;
		}
		if (!IsBothLimbs() && _lastAsymmetricalSideSelectedIsLeft != UICharacterCreatorAsymmetricalEquipments.IsLeftLimb)
		{
			_lastAsymmetricalSideSelectedIsLeft = UICharacterCreatorAsymmetricalEquipments.IsLeftLimb;
			UpdateSwatchList();
		}
	}

	public void OnSwatchSelected(Swatch newSwatch)
	{
		int actionID = UndoRedoManager.Instance.GenerateID(_playerOwnerIndex);
		Color[] colors = newSwatch.GetColors();
		BodySides bodySide = GetBodySide();
		if (IsBothLimbs())
		{
			GlobalColorManager.Instance.SetGlobalColor(AssetCharacter, Tag.GUID, colors, BodySides.Right, _playerOwnerIndex, actionID, AssetCharacterVisual.GUID, _previousColors[BodySides.Right]);
			GlobalColorManager.Instance.SetGlobalColor(AssetCharacter, Tag.GUID, colors, BodySides.Left, _playerOwnerIndex, actionID, AssetCharacterVisual.GUID, _previousColors[BodySides.Left]);
			_previousColors[BodySides.Right] = colors;
			_previousColors[BodySides.Left] = colors;
		}
		else
		{
			GlobalColorManager.Instance.SetGlobalColor(AssetCharacter, Tag.GUID, colors, bodySide, _playerOwnerIndex, actionID, AssetCharacterVisual.GUID, _previousColors[bodySide]);
			_previousColors[bodySide] = colors;
		}
		AssetCharacterVisual.IsSaveDirty = true;
		_framesToDirty = 1;
	}

	public void OnSwatchPreview(Swatch swatch, bool fromHover, bool fromDisable)
	{
		Dictionary<BodySides, Color[]> dictionary = new Dictionary<BodySides, Color[]>();
		BodySides bodySide = GetBodySide();
		if (IsBothLimbs())
		{
			if (!fromDisable)
			{
				dictionary[BodySides.Right] = _previousColors[BodySides.Right];
				dictionary[BodySides.Left] = _previousColors[BodySides.Left];
				if (swatch != null)
				{
					dictionary[BodySides.Right] = swatch.GetColors();
					dictionary[BodySides.Left] = swatch.GetColors();
				}
			}
			else
			{
				dictionary[BodySides.Right] = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, BodySides.Right);
				dictionary[BodySides.Left] = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, BodySides.Left);
			}
			GlobalColorManager.Instance.SetGlobalColorPreview(AssetCharacterVisual.Data, Tag.GUID, dictionary[BodySides.Right], BodySides.Right);
			GlobalColorManager.Instance.SetGlobalColorPreview(AssetCharacterVisual.Data, Tag.GUID, dictionary[BodySides.Left], BodySides.Left);
		}
		else
		{
			if (!fromDisable)
			{
				dictionary[bodySide] = _previousColors[bodySide];
				if (swatch != null)
				{
					dictionary[bodySide] = swatch.GetColors();
				}
			}
			else
			{
				dictionary[bodySide] = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.GUID, bodySide);
			}
			GlobalColorManager.Instance.SetGlobalColorPreview(AssetCharacterVisual.Data, Tag.GUID, dictionary[bodySide], bodySide);
		}
		_framesToDirty = 2;
	}

	public void OnColorZoneNameChanged(ulong newName, int index)
	{
		(CharacterCreatorTag, int) tagAndIndexByGUID = Settings.Get<CharacterCreatorTags>().GetTagAndIndexByGUID(Tag.GUID);
		UlongAndGuid[] array = tagAndIndexByGUID.Item1.ColorZoneNames;
		int num = (int)(tagAndIndexByGUID.Item1.SwatchColorZoneCount + 1);
		if (tagAndIndexByGUID.Item1.ColorZoneNames == null || tagAndIndexByGUID.Item1.ColorZoneNames.Length != num)
		{
			array = new UlongAndGuid[num];
			if (tagAndIndexByGUID.Item1.ColorZoneNames != null)
			{
				for (int i = 0; i < tagAndIndexByGUID.Item1.ColorZoneNames.Length; i++)
				{
					array[i] = tagAndIndexByGUID.Item1.ColorZoneNames[i];
				}
			}
		}
		array[index] = newName;
		tagAndIndexByGUID.Item1.ColorZoneNames = array;
		Settings.CharacterCreatorTagsSetterAPI.Tags_GetArrayElement(tagAndIndexByGUID.Item2, Tag.GUID).ColorZoneNames_SetArraySize(num);
		Settings.CharacterCreatorTagsSetterAPI.Tags_GetArrayElement(tagAndIndexByGUID.Item2, Tag.GUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
	}

	public void OnMatchGlobalRecolorToggle(bool value)
	{
		if (value)
		{
			Settings.Get<Audio>().CharacterCreator.AudioMatchHairToggleON.Play();
		}
		else
		{
			Settings.Get<Audio>().CharacterCreator.AudioMatchHairToggleOFF.Play();
		}
		SetRecolor(value);
	}

	public void UpdatePreviousColors(Swatch swatch)
	{
		Color[] colors = swatch.GetColors();
		BodySides bodySide = GetBodySide();
		if (IsBothLimbs())
		{
			_previousColors[BodySides.Right] = colors;
			_previousColors[BodySides.Left] = colors;
		}
		else
		{
			_previousColors[bodySide] = colors;
		}
	}

	private void SetRecolor(bool value)
	{
		GlobalColorManager.Instance.SetGlobalRecoloringStatus(AssetCharacterVisual.Data, Tag.GUID, value);
		SwatchList.gameObject.SetActive(!value);
		Color[] globalColorColors = GlobalColorManager.Instance.GetGlobalColorColors(AssetCharacter, Tag.CanBeAutomaticallyRecoloredByTag, BodySides.Unspecified);
		Swatch swatch = SwatchManager.Instance.GetSwatchByColor(globalColorColors, 0uL);
		if (swatch == null)
		{
			swatch = SwatchManager.Instance.BuildTemporarySwatch(Tag.SwatchGroup, globalColorColors);
		}
		if (value)
		{
			OnSwatchSelected(swatch);
		}
		else
		{
			SwatchList.QuickUpdate();
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransform);
	}

	private bool IsBothLimbs()
	{
		if (UICharacterCreatorAsymmetricalEquipments != null)
		{
			return UICharacterCreatorAsymmetricalEquipments.IsBoth;
		}
		return false;
	}

	private BodySides GetBodySide()
	{
		if (UICharacterCreatorAsymmetricalEquipments == null)
		{
			return BodySides.Unspecified;
		}
		if (UICharacterCreatorAsymmetricalEquipments.IsBoth)
		{
			return BodySides.Unspecified;
		}
		if (UICharacterCreatorAsymmetricalEquipments.IsLeftLimb)
		{
			return BodySides.Left;
		}
		return BodySides.Right;
	}
}
