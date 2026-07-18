using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIClassicSliderItem : UIListItemBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[Header("References")]
	public TextMeshProUGUI Label;

	public TranslatedText translatedText;

	public TMP_InputField InputField;

	public Slider UISlider;

	private BodySlider _bodySlider;

	private float _startDragValue;

	public DeformationSlider DeformationSlider { get; set; }

	public int PlayerOwnerIndex { get; set; }

	public AssetCharacter AssetCharacter { get; set; }

	public void Init(DeformationSlider deformationSlider, ulong currentCharacterID, BodySlider bodySlider)
	{
		DeformationSlider = deformationSlider;
		AssetCharacter = AssetManager.Instance.GetCharacter(currentCharacterID);
		if (translatedText != null)
		{
			translatedText.Key = deformationSlider.TranslationKey;
		}
		else
		{
			Label.text = FormatService.AddSpacesBetweenUpperCamelCaseWords(deformationSlider.DisplayName, onlyCapitalizeFirstLetter: true);
		}
		_bodySlider = bodySlider;
	}

	private void LateUpdate()
	{
		RefreshItemVisual();
	}

	private void RefreshItemVisual()
	{
		if (AssetCharacter.IsLoaded)
		{
			float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(AssetCharacter.Visual.Data, DeformationSlider.GUID);
			UISlider.SetValueWithoutNotify(characterSliderValue);
			if (!InputField.isFocused)
			{
				InputField.text = Mathf.Round(characterSliderValue * 100f).ToString() ?? "";
			}
		}
	}

	public void OnSliderDragged()
	{
		if (AssetCharacter != null)
		{
			CharacterDeformationSliderManager.Instance.SetCharacterSlider(AssetCharacter, DeformationSlider.GUID, UISlider.value);
		}
		Settings.Get<Audio>().CharacterCreator.AudioDragBodySlider.Play(new AudioUserActionData
		{
			Float = UISlider.value
		});
	}

	public void OnInputValueSet()
	{
		float num = float.Parse(InputField.text);
		if (num >= 0f && num <= 100f)
		{
			float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(AssetCharacter, DeformationSlider.GUID);
			CharacterDeformationSliderManager.Instance.SetCharacterSlider(AssetCharacter, DeformationSlider.GUID, num / 100f);
			UndoRedoManager.Instance.AddAction(new SetSliderAction
			{
				AssetCharacterGUID = AssetCharacter.GUID,
				Difference = num / 100f - characterSliderValue,
				SliderGUID = DeformationSlider.GUID
			}, PlayerOwnerIndex);
		}
	}

	public void OnStartDrag()
	{
		_startDragValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(AssetCharacter, DeformationSlider.GUID);
		CharacterCreatorCamera characterCreatorCamera = Settings.Get<CharacterCreatorCamera>();
		if (_bodySlider.GUID == characterCreatorCamera.HeightSliderGUID)
		{
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
			HybridCameraCharacterCreator characterCreatorCamera2 = hybridPlayer.HybridCamera.CharacterCreatorCamera;
			characterCreatorCamera2.IsChangingHeightSlider = true;
			characterCreatorCamera2.StartingHeightSliderHeight = AssetCharacter.Visual.Data.CharacterHeight;
			CharacterCreatorHeightChart heightChart = characterCreatorCamera2.HeightChart;
			ulong currentCharacterModelGUID = AssetCharacter.Data.CurrentCharacterModelGUID;
			CharacterCreatorCameraItem cameraSettingsByModelID = characterCreatorCamera.GetCameraSettingsByModelID(currentCharacterModelGUID);
			LimitedCreatorAccess limitedCreatorAccessByGUID = Settings.Get<CharacterCreatorAccess>().GetLimitedCreatorAccessByGUID(PlayerManager.Instance.Players[0].LimitedCharacterCreatorAccess);
			heightChart.Init(characterCreatorCamera2.LookTarget, characterCreatorCamera.GetEditInPlaceInfo(cameraSettingsByModelID).editsInPlace || (limitedCreatorAccessByGUID?.EditInPlace ?? false), hybridPlayer);
		}
		Settings.Get<CharacterCreatorCamera>().AutozoomCharacterCreatorCamera(0, _bodySlider.ZoomRange, _bodySlider.IsCloseZoom);
	}

	public void OnEndDrag()
	{
		UndoRedoManager.Instance.AddAction(new SetSliderAction
		{
			AssetCharacterGUID = AssetCharacter.GUID,
			Difference = UISlider.value - _startDragValue,
			SliderGUID = DeformationSlider.GUID
		}, PlayerOwnerIndex);
		HybridCameraCharacterCreator characterCreatorCamera = PlayerManager.Instance.GetHybridPlayer(0).HybridCamera.CharacterCreatorCamera;
		if (_bodySlider.GUID == Settings.Get<CharacterCreatorCamera>().HeightSliderGUID)
		{
			characterCreatorCamera.HeightChart.gameObject.SetActive(value: false);
		}
		characterCreatorCamera.IsChangingHeightSlider = false;
		characterCreatorCamera.StartingHeightSliderHeight = 0f;
	}
}
