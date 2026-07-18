using System.Collections.Generic;

namespace Setting;

[GenerateSettingAPI]
public class DeformationSliders : SettingBase
{
	public DeformationSlider[] Sliders;

	public float MinConsideredDeformationMagnitude;

	public float MaxImportUVDifferenceMagnitude;

	public int DeformationTexturePadding;

	[Tooltip("This is an optimization that improves the performance of UpdateCharacterBoneDeformations so it should be set to true.")]
	public bool CacheBoneDeformationTransformationsForEachCharacter;

	public DeformationRangeLimiter[] DeformationRangeLimiters;

	public Dictionary<ulong, DeformationSlider> DeformationsDictionary { get; set; } = new Dictionary<ulong, DeformationSlider>();

	public override void OnCompiled()
	{
		RefreshSliderDictionary();
	}

	public override void Start()
	{
		InitTestSliderValues();
		SetEquipDeformationMapThumbnailTextureAction();
	}

	public override void UpdateWhenDirty()
	{
		UpdateTestSliderValuesOnSelectedCharacter();
		SetEquipDeformationMapThumbnailTextureAction();
		RefreshSliderDictionary();
	}

	private void InitTestSliderValues()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID());
		if (character == null)
		{
			return;
		}
		SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
		if (currentCharacterModel == null)
		{
			return;
		}
		DeformationSlider[] sliders = Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if (deformationSlider.CharacterModelGUID == currentCharacterModel.CharacterModelGUID)
			{
				SaveDataCharacterSlider orCreateCharacterSlider = GetOrCreateCharacterSlider(character, currentCharacterModel, deformationSlider);
				deformationSlider.TestValue = orCreateCharacterSlider.SliderValue;
				orCreateCharacterSlider.LastSliderValue = deformationSlider.TestValue;
			}
		}
	}

	private void SetEquipDeformationMapThumbnailTextureAction()
	{
		DeformationSlider[] sliders = Sliders;
		foreach (DeformationSlider slider in sliders)
		{
			slider.ActionDisable = delegate
			{
				if (slider.MeshDeformationSliderItems != null)
				{
					MeshDeformationSliderItem[] meshDeformationSliderItems2 = slider.MeshDeformationSliderItems;
					for (int j = 0; j < meshDeformationSliderItems2.Length; j++)
					{
						meshDeformationSliderItems2[j].Multiplier = 0f;
					}
				}
				if (slider.BoneDeformationSliderItems != null)
				{
					BoneDeformationSliderItem[] boneDeformationSliderItems = slider.BoneDeformationSliderItems;
					for (int j = 0; j < boneDeformationSliderItems.Length; j++)
					{
						boneDeformationSliderItems[j].DeformationMultiplier = 0f;
					}
				}
				slider.TestValue = slider.DefaultValue;
				ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
				AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
				CharacterDeformationSliderManager.Instance.SetCharacterSlider(character, slider.GUID, slider.TestValue);
			};
			if (slider.MeshDeformationSliderItems == null)
			{
				continue;
			}
			MeshDeformationSliderItem[] meshDeformationSliderItems = slider.MeshDeformationSliderItems;
			foreach (MeshDeformationSliderItem sliderItem in meshDeformationSliderItems)
			{
				AssetMeshDeformationTarget deformationAsset = (AssetMeshDeformationTarget)AssetManager.Instance.GetAsset(sliderItem.DeformationTargetGUID);
				AssetMeshDeformationTarget alternateDeformationAsset = (AssetMeshDeformationTarget)AssetManager.Instance.GetAsset(sliderItem.AlternateDeformationGUID);
				sliderItem.ActionEquipDeformationMapTexture = delegate
				{
					DeformationTestManager.Instance.EquipDeformationTexture(deformationAsset, slider);
				};
				sliderItem.ActionTestDeformation = delegate
				{
					DeformationTestManager.Instance.ValidateDeformation(sliderItem.DeformationTargetGUID);
				};
				sliderItem.ActionEquipAlternateDeformationMapTexture = delegate
				{
					DeformationTestManager.Instance.EquipDeformationTexture(alternateDeformationAsset, slider);
				};
				sliderItem.ActionTestAlternateDeformation = delegate
				{
					DeformationTestManager.Instance.ValidateDeformation(sliderItem.AlternateDeformationGUID);
				};
			}
		}
	}

	private void UpdateTestSliderValuesOnSelectedCharacter()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID());
		if (character == null)
		{
			return;
		}
		SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
		if (currentCharacterModel == null)
		{
			return;
		}
		DeformationSlider[] sliders = Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if (deformationSlider.CharacterModelGUID == currentCharacterModel.CharacterModelGUID)
			{
				SaveDataCharacterSlider orCreateCharacterSlider = GetOrCreateCharacterSlider(character, currentCharacterModel, deformationSlider);
				if (deformationSlider.TestValue != orCreateCharacterSlider.LastSliderValue)
				{
					orCreateCharacterSlider.LastSliderValue = deformationSlider.TestValue;
					CharacterDeformationSliderManager.Instance.SetCharacterSlider(character, deformationSlider.GUID, deformationSlider.TestValue);
				}
			}
		}
	}

	public SaveDataCharacterSlider GetOrCreateCharacterSlider(AssetCharacter assetCurrentCharacter, SaveDataCharacterModel characterModelSaveData, DeformationSlider slider)
	{
		foreach (SaveDataCharacterSlider sliderValue in characterModelSaveData.SliderValues)
		{
			if (sliderValue.SliderGUID == slider.GUID)
			{
				return sliderValue;
			}
		}
		SaveDataCharacterSlider saveDataCharacterSlider = new SaveDataCharacterSlider
		{
			SliderGUID = slider.GUID,
			SliderValue = slider.DefaultValue,
			LastSliderValue = slider.DefaultValue
		};
		characterModelSaveData.SliderValues.Add(saveDataCharacterSlider);
		assetCurrentCharacter.Visual.IsSaveDirty = true;
		return saveDataCharacterSlider;
	}

	private void RefreshSliderDictionary()
	{
		DeformationsDictionary.Clear();
		DeformationSlider[] sliders = Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if (!DeformationsDictionary.ContainsKey(deformationSlider.GUID))
			{
				DeformationsDictionary.Add(deformationSlider.GUID, deformationSlider);
			}
		}
	}

	public DeformationSlider GetDeformationSliderByGUID(ulong guid)
	{
		if (DeformationsDictionary.TryGetValue(guid, out var value))
		{
			return value;
		}
		return null;
	}

	public DeformationRangeLimiter GetRangeLimiterByGUID(ulong rangeLimiterGUID)
	{
		DeformationRangeLimiter[] deformationRangeLimiters = DeformationRangeLimiters;
		foreach (DeformationRangeLimiter deformationRangeLimiter in deformationRangeLimiters)
		{
			if (deformationRangeLimiter.GUID == rangeLimiterGUID)
			{
				return deformationRangeLimiter;
			}
		}
		return null;
	}

	public string GetSliderNameByID(ulong ID)
	{
		return GetDeformationSliderByGUID(ID)?.DisplayName;
	}
}
