using System;
using System.Collections.Generic;
using System.IO;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CharacterThumbnailManager : RequestManagerBase<CharacterThumbnailCreationRequest>
{
	[Header("References")]
	public Camera ThumbnailCamera;

	public GameObject CharacterObject;

	public Light DirectionalLight;

	private CharacterVisual _visual;

	private bool _meshCreated;

	private bool _textureApplied;

	public ulong CurrentCharacterWaitingForThumbnail { get; set; }

	public static CharacterThumbnailManager Instance { get; private set; }

	private void Awake()
	{
		_visual = CharacterObject.GetComponent<CharacterVisual>();
		Instance = this;
	}

	private ulong GetCharacterModelFromEquipmentOrPreset(ulong equipmentGUID, ulong presetGUID)
	{
		ulong result = 0uL;
		if (equipmentGUID != 0L)
		{
			EquipmentItem[] equipmentItems = Settings.Get<Equipment>().EquipmentItems;
			foreach (EquipmentItem equipmentItem in equipmentItems)
			{
				if (equipmentItem.GUID == equipmentGUID)
				{
					return equipmentItem.CharacterModelGUID;
				}
			}
		}
		if (presetGUID != 0L)
		{
			PresetItem[] presets = Settings.Get<Preset>().Presets;
			foreach (PresetItem presetItem in presets)
			{
				if (presetItem.GUID == presetGUID)
				{
					return presetItem.CharacterModelGUID;
				}
			}
		}
		return result;
	}

	private ulong[] GetTagsFromEquipmentOrPreset(ulong equipmentGUID, ulong presetGUID)
	{
		if (equipmentGUID != 0L)
		{
			EquipmentItem[] equipmentItems = Settings.Get<Equipment>().EquipmentItems;
			foreach (EquipmentItem equipmentItem in equipmentItems)
			{
				if (equipmentItem.GUID == equipmentGUID)
				{
					return equipmentItem.Tags.ToUlongArray();
				}
			}
		}
		if (presetGUID != 0L)
		{
			PresetItem[] presets = Settings.Get<Preset>().Presets;
			foreach (PresetItem presetItem in presets)
			{
				if (presetItem.GUID == presetGUID)
				{
					return new ulong[1] { presetItem.CharacterCreatorTag };
				}
			}
		}
		return new ulong[0];
	}

	public CharacterThumbnailCreationRequest CreateDebugRequest(CharacterCreatorThumbnails.ThumbnailFramingRule thumbnailRule)
	{
		ulong gUID = thumbnailRule.GUID;
		CharacterCreatorThumbnails characterCreatorThumbnails = Settings.Get<CharacterCreatorThumbnails>();
		DirectionalLight.transform.localEulerAngles = characterCreatorThumbnails.DirectionalLightAngle;
		DirectionalLight.color = characterCreatorThumbnails.DirectionalLightColor;
		DirectionalLight.intensity = characterCreatorThumbnails.DirectionalLightIntensity;
		ulong defaultThumbnailModel = Settings.Get<CharacterModels>().GetModelByGUID(thumbnailRule.CharacterModels[0]).DefaultThumbnailModel;
		ulong num = CheckForThumbnailCharacters(defaultThumbnailModel);
		if (num == 0L)
		{
			Debug.LogWarning("Cannot find dummy for model " + defaultThumbnailModel + ", aborting");
			return null;
		}
		_visual.CharacterGUID = num;
		CharacterThumbnailCreationRequest characterThumbnailCreationRequest = CreateRequest();
		characterThumbnailCreationRequest.CharacterAssetGUID = num;
		characterThumbnailCreationRequest.EquipmentGUID = 0uL;
		characterThumbnailCreationRequest.PresetGUID = 0uL;
		characterThumbnailCreationRequest.ThumbnailRuleGUID = gUID;
		characterThumbnailCreationRequest.Debug = true;
		return characterThumbnailCreationRequest;
	}

	public CharacterThumbnailCreationRequest CreateRequest(ulong characterGUID, ulong equipmentGUID, ulong presetGUID, ulong outfitGUID, CharacterThumbnailCreationRequest.ThumbnailCreated onThumbnailCreated = null, Color[] overrideColors = null, ulong overridePatternGUID = 0uL, ulong overrideSecondaryLayerGUID = 0uL, ulong decalSectionGUID = 0uL, bool writeOnDisk = true, Color[] overrideSecondaryColors = null, ulong overrideSecondaryPatternGUID = 0uL, ulong overrideGlobalColorTag = 0uL, Color[] overrideGlobalColors = null)
	{
		string text = "";
		string text2 = "";
		if (equipmentGUID != 0L)
		{
			text = Settings.Get<Equipment>().GetEquipmentByGUID(equipmentGUID).DisplayName;
		}
		if (presetGUID != 0L)
		{
			text2 = Settings.Get<Preset>().GetPresetByGUID(presetGUID).DisplayName;
		}
		ulong num = 0uL;
		CharacterCreatorThumbnails characterCreatorThumbnails = Settings.Get<CharacterCreatorThumbnails>();
		DirectionalLight.transform.localEulerAngles = characterCreatorThumbnails.DirectionalLightAngle;
		DirectionalLight.color = characterCreatorThumbnails.DirectionalLightColor;
		DirectionalLight.intensity = characterCreatorThumbnails.DirectionalLightIntensity;
		ulong originalCharacterAssetGUID = 0uL;
		if (characterGUID == 0L)
		{
			ulong characterModelFromEquipmentOrPreset = GetCharacterModelFromEquipmentOrPreset(equipmentGUID, presetGUID);
			if (characterModelFromEquipmentOrPreset == 0L)
			{
				Debug.LogError("Cannot find model for equipment or preset " + text + text2 + ", aborting");
				return null;
			}
			CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(characterModelFromEquipmentOrPreset);
			ulong defaultThumbnailModel = modelByGUID.DefaultThumbnailModel;
			characterGUID = CheckForThumbnailCharacters(defaultThumbnailModel);
			if (characterGUID == 0L)
			{
				Debug.LogError("Cannot find dummy for model " + modelByGUID.DisplayName + ", aborting");
				return null;
			}
			ulong[] tagsFromEquipmentOrPreset = GetTagsFromEquipmentOrPreset(equipmentGUID, presetGUID);
			num = Settings.Get<CharacterCreatorThumbnails>().GetRuleByModelAndTags(characterModelFromEquipmentOrPreset, tagsFromEquipmentOrPreset);
			if (num == 0L)
			{
				Debug.LogError("Cannot find a suitable thumbnail rule for character model " + modelByGUID.DisplayName + " and equipment or preset " + text + text2 + ", aborting");
				return null;
			}
		}
		else if (outfitGUID != 0L)
		{
			originalCharacterAssetGUID = characterGUID;
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterGUID);
			characterGUID = CheckForThumbnailCharacters(characterByGUID.PremadeGUID);
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(characterGUID);
			characterByGUID2.Data.CurrentCharacterModelGUID = characterByGUID.Data.CurrentCharacterModelGUID;
			num = ((Settings.Get<CharacterModels>().DefaultModel != characterByGUID2.Data.CurrentCharacterModelGUID) ? Settings.Get<CharacterOutfits>().ThumbnailPositionForToddlerModelOutfit : Settings.Get<CharacterOutfits>().ThumbnailPositionForAdultModelOutfit);
		}
		else
		{
			num = Settings.Get<CharacterModels>().GetModelByGUID(AssetManager.Instance.GetCharacter(characterGUID).Data.CurrentCharacterModelGUID).ThumbnailPositionForHeadshot;
		}
		ulong objectGUID = ((equipmentGUID != 0L) ? equipmentGUID : ((presetGUID != 0L) ? presetGUID : ((outfitGUID != 0L) ? outfitGUID : characterGUID)));
		CharacterThumbnailCreationRequest characterThumbnailCreationRequest = CreateRequest(objectGUID, removePending: true);
		characterThumbnailCreationRequest.CharacterAssetGUID = characterGUID;
		characterThumbnailCreationRequest.OriginalCharacterAssetGUID = originalCharacterAssetGUID;
		characterThumbnailCreationRequest.EquipmentGUID = equipmentGUID;
		characterThumbnailCreationRequest.PresetGUID = presetGUID;
		characterThumbnailCreationRequest.OutfitGUID = outfitGUID;
		characterThumbnailCreationRequest.ThumbnailRuleGUID = num;
		characterThumbnailCreationRequest.OnThumbnailCreated += onThumbnailCreated;
		characterThumbnailCreationRequest.Debug = false;
		characterThumbnailCreationRequest.OverrideColors = overrideColors;
		characterThumbnailCreationRequest.OverridePatternGUID = overridePatternGUID;
		characterThumbnailCreationRequest.DecalSectionGUID = decalSectionGUID;
		characterThumbnailCreationRequest.OverrideSecondaryLayerGUID = overrideSecondaryLayerGUID;
		characterThumbnailCreationRequest.OverrideSecondaryColors = overrideSecondaryColors;
		characterThumbnailCreationRequest.OverrideSecondaryPatternGUID = overrideSecondaryPatternGUID;
		characterThumbnailCreationRequest.GlobalColorTag = overrideGlobalColorTag;
		characterThumbnailCreationRequest.GlobalColors = overrideGlobalColors;
		characterThumbnailCreationRequest.WriteOnDisk = writeOnDisk;
		return characterThumbnailCreationRequest;
	}

	private ulong CheckForThumbnailCharacters(ulong dummyGUID)
	{
		if (dummyGUID == 0L)
		{
			return 0uL;
		}
		(AssetData[] assets, int count) assetsOfTypeInPackage = AssetManager.Instance.GetAssetsOfTypeInPackage<AssetCharacter>(SavedGameManager.Instance.CurrentSavedGameGUID);
		AssetData[] item = assetsOfTypeInPackage.assets;
		int item2 = assetsOfTypeInPackage.count;
		for (int i = 0; i < item2; i++)
		{
			AssetCharacter assetCharacter = (AssetCharacter)item[i];
			if (assetCharacter.IsThumbnailDummy && !assetCharacter.Visual.Data.IsMeshCompositionDirty && !assetCharacter.Visual.Data.IsTextureDirty)
			{
				if (assetCharacter.PremadeGUID == dummyGUID)
				{
					return assetCharacter.GUID;
				}
				CharacterManager.Instance.Characters.Remove(assetCharacter);
				AssetManager.Instance.DeleteAsset(assetCharacter);
			}
		}
		if (dummyGUID == 0L)
		{
			return 0uL;
		}
		AssetCharacter assetCharacter2 = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(dummyGUID);
		assetCharacter2.IsVisibleInWorld = false;
		assetCharacter2.IsThumbnailDummy = true;
		assetCharacter2.IsVisualLoaded = true;
		AssetManager.Instance.WriteMetaFile(assetCharacter2);
		return assetCharacter2.GUID;
	}

	public void SetMesh(Mesh mesh)
	{
		_visual.SetMesh(mesh);
		_meshCreated = true;
	}

	public void SetSkinTexture(string key, Texture texture)
	{
		_visual.SetSkinTexture(key, texture);
		if (key == "_MainTex")
		{
			_textureApplied = true;
		}
	}

	protected override void UpdateRequest(CharacterThumbnailCreationRequest request)
	{
		if (request.IsCancelled)
		{
			DeactivateCharacter(request);
			request.CurrentPhase = CharacterThumbnailCreationPhase.Finalize;
		}
		else if (request.CurrentPhase == CharacterThumbnailCreationPhase.LoadCharacter)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(request.CharacterAssetGUID);
			if (characterByGUID == null || !characterByGUID.IsVisualLoaded)
			{
				request.IsCancelled = true;
				request.CurrentPhase = CharacterThumbnailCreationPhase.Finalize;
				return;
			}
			_visual.CharacterGUID = request.CharacterAssetGUID;
			AssetCharacterVisualData data = characterByGUID.Visual.Data;
			SaveDataCharacterModel currentCharacterModel = characterByGUID.GetCurrentCharacterModel();
			request.OldOutfit = currentCharacterModel.CurrentOutfit;
			request.OldEquipment = new List<SaveDataCharacterEquipment>(currentCharacterModel.CurrentEquipment);
			request.OldGlobalColors = new List<SaveDataCharacterGlobalColor>();
			foreach (SaveDataCharacterGlobalColor globalColor in data.GlobalColors)
			{
				request.OldGlobalColors.Add(globalColor.Copy());
			}
			request.OldSliderValues = new Dictionary<ulong, float>();
			foreach (SaveDataCharacterSlider sliderValue in currentCharacterModel.SliderValues)
			{
				request.OldSliderValues.Add(sliderValue.SliderGUID, sliderValue.SliderValue);
			}
			if (request.EquipmentGUID != 0L)
			{
				EquipmentManager.Instance.EquipOrUnequipEquipment(characterByGUID, request.EquipmentGUID, toEquip: true, BodySides.Unspecified, request.DecalSectionGUID, request.OverrideColors, request.OverridePatternGUID, -1, 0uL, 0uL, null, 0uL);
			}
			if (request.PresetGUID != 0L)
			{
				PresetManager.Instance.ApplyPresetItem(Settings.Get<Preset>().GetPresetByGUID(request.PresetGUID), characterByGUID);
			}
			if (request.OverrideSecondaryLayerGUID != 0L)
			{
				EquipmentManager.Instance.EquipOrUnequipEquipment(characterByGUID, request.OverrideSecondaryLayerGUID, toEquip: true, BodySides.Unspecified, request.DecalSectionGUID, request.OverrideSecondaryColors, request.OverrideSecondaryPatternGUID, -1, request.EquipmentGUID, 0uL, null, 0uL);
			}
			if (request.OutfitGUID != 0L)
			{
				AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(request.OriginalCharacterAssetGUID);
				SaveDataCharacterOutfit outfit = OutfitManager.Instance.GetOutfit(characterByGUID2, request.OutfitGUID);
				if (outfit != null)
				{
					EquipmentManager.Instance.SetEquipments(characterByGUID, outfit.Equipments);
				}
			}
			if (request.GlobalColorTag != 0L)
			{
				GlobalColorManager.Instance.SetGlobalColor(characterByGUID, request.GlobalColorTag, request.GlobalColors, BodySides.Unspecified, 0, 0, 0uL);
				GlobalColorManager.Instance.SetGlobalColor(characterByGUID, request.GlobalColorTag, request.GlobalColors, BodySides.Left, 0, 0, 0uL);
				GlobalColorManager.Instance.SetGlobalColor(characterByGUID, request.GlobalColorTag, request.GlobalColors, BodySides.Right, 0, 0, 0uL);
				GlobalColorManager.Instance.SetGlobalRecoloringStatus(data, request.GlobalColorTag, newStatus: false);
			}
			data.IsAutoEquipedDirty = true;
			data.IsMeshCompositionDirty = true;
			data.IsTextureDirty = true;
			data.IsStandaloneItemsDirty = true;
			data.ForThumbnail = true;
			data.AreBoneDeformationsDirty = true;
			CurrentCharacterWaitingForThumbnail = request.CharacterAssetGUID;
			_meshCreated = false;
			_textureApplied = false;
			CharacterObject.SetActive(value: true);
			request.CurrentPhase = CharacterThumbnailCreationPhase.WaitingForCharacter;
		}
		else if (request.CurrentPhase == CharacterThumbnailCreationPhase.WaitingForCharacter)
		{
			if (_meshCreated && _textureApplied)
			{
				SetThumbnailLayer(_visual.transform);
				request.CurrentPhase = CharacterThumbnailCreationPhase.PlayAnimation;
			}
		}
		else if (request.CurrentPhase == CharacterThumbnailCreationPhase.PlayAnimation)
		{
			CurrentCharacterWaitingForThumbnail = 0uL;
			CharacterCreatorThumbnails.ThumbnailFramingRule ruleByGUID = Settings.Get<CharacterCreatorThumbnails>().GetRuleByGUID(request.ThumbnailRuleGUID);
			if (_visual.CharacterAnimator != null)
			{
				request.TimeToWait = _visual.CharacterAnimator.PlayAnimation(ruleByGUID.PoseAnimation, null, 0f).Length;
				if (ruleByGUID.AnimationDurationOverride != 0f)
				{
					request.TimeToWait = ruleByGUID.AnimationDurationOverride;
				}
			}
			request.CurrentPhase = CharacterThumbnailCreationPhase.MoveCamera;
		}
		else if (request.CurrentPhase == CharacterThumbnailCreationPhase.MoveCamera)
		{
			if (request.TimeToWait > 0f)
			{
				request.TimeToWait -= Time.unscaledDeltaTime;
				return;
			}
			CharacterCreatorThumbnails.ThumbnailFramingRule ruleByGUID2 = Settings.Get<CharacterCreatorThumbnails>().GetRuleByGUID(request.ThumbnailRuleGUID);
			Transform transform = ThumbnailCamera.transform;
			if (_visual.BoneTransformByName != null && _visual.BoneTransformByName.ContainsKey(ruleByGUID2.BoneName))
			{
				transform.position = _visual.BoneTransformByName[ruleByGUID2.BoneName].Transform.position + ruleByGUID2.OffsetFromBone;
				transform.localEulerAngles = ruleByGUID2.LocalEulerAngle + new Vector3(0f, 180f, 0f);
				transform.position -= transform.forward * ruleByGUID2.DistanceFromBone;
				ThumbnailCamera.fieldOfView = ruleByGUID2.CameraFieldOfViewOverride;
			}
			request.CurrentPhase = CharacterThumbnailCreationPhase.GenerateThumbnail;
		}
		else if (request.CurrentPhase == CharacterThumbnailCreationPhase.GenerateThumbnail)
		{
			LightManager.Instance.ToggleSkybox(isOn: false);
			ThumbnailCamera.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = false;
			DirectionalLight.enabled = true;
			CaptureThumbnail(request);
			DirectionalLight.enabled = false;
			ThumbnailCamera.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
			LightManager.Instance.ToggleSkybox(isOn: true);
			request.CurrentPhase = CharacterThumbnailCreationPhase.DeactivateCharacter;
		}
		else if (request.CurrentPhase == CharacterThumbnailCreationPhase.DeactivateCharacter)
		{
			DeactivateCharacter(request);
			request.CurrentPhase = CharacterThumbnailCreationPhase.Wait;
		}
		else if (request.CurrentPhase == CharacterThumbnailCreationPhase.Wait)
		{
			request.CurrentPhase = CharacterThumbnailCreationPhase.Finalize;
		}
		else
		{
			_ = request.CurrentPhase;
			_ = 7;
		}
	}

	private void SetThumbnailLayer(Transform transform)
	{
		int layer = LayerMask.NameToLayer("ThumbnailGeneration");
		transform.gameObject.layer = layer;
		foreach (Transform item in transform)
		{
			SetThumbnailLayer(item);
		}
	}

	private void DeactivateCharacter(CharacterThumbnailCreationRequest request)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(request.CharacterAssetGUID);
		if (characterByGUID == null)
		{
			return;
		}
		AssetCharacterVisual visual = characterByGUID.Visual;
		SaveDataCharacterModel currentCharacterModel = characterByGUID.GetCurrentCharacterModel();
		if (currentCharacterModel.CurrentOutfit == request.OldOutfit)
		{
			EquipmentManager.Instance.SetEquipments(characterByGUID, request.OldEquipment);
		}
		visual.Data.GlobalColors.Clear();
		foreach (SaveDataCharacterGlobalColor oldGlobalColor in request.OldGlobalColors)
		{
			visual.Data.GlobalColors.Add(oldGlobalColor);
		}
		foreach (SaveDataCharacterSlider sliderValue in currentCharacterModel.SliderValues)
		{
			if (request.OldSliderValues.ContainsKey(sliderValue.SliderGUID) && request.OldSliderValues[sliderValue.SliderGUID] != sliderValue.SliderValue)
			{
				sliderValue.SliderValue = request.OldSliderValues[sliderValue.SliderGUID];
			}
		}
		visual.Data.ForThumbnail = false;
		visual.Data.IsMeshCompositionDirty = true;
		visual.Data.IsTextureDirty = true;
		_visual.ResetObjects();
		CharacterObject.SetActive(value: false);
	}

	private CharacterCreatorThumbnails.ThumbnailTypeData GetThumbnailData(CharacterThumbnailCreationRequest request)
	{
		CharacterCreatorThumbnails characterCreatorThumbnails = Settings.Get<CharacterCreatorThumbnails>();
		if (request.EquipmentGUID != 0L)
		{
			return characterCreatorThumbnails.EquipmentData;
		}
		if (request.PresetGUID != 0L)
		{
			return characterCreatorThumbnails.PresetData;
		}
		if (request.OutfitGUID != 0L)
		{
			return characterCreatorThumbnails.OutfitData;
		}
		return characterCreatorThumbnails.HeadshotData;
	}

	private void CaptureThumbnail(CharacterThumbnailCreationRequest request)
	{
		CharacterCreatorThumbnails.ThumbnailTypeData thumbnailData = GetThumbnailData(request);
		int2 thumbnailSize = thumbnailData.ThumbnailSize;
		Color backgroundColor = thumbnailData.BackgroundColor;
		RenderTexture renderTexture = new RenderTexture(thumbnailSize.x, thumbnailSize.y, 24);
		ThumbnailCamera.targetTexture = renderTexture;
		ThumbnailCamera.backgroundColor = backgroundColor;
		ThumbnailCamera.Render();
		Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, mipChain: false);
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		renderTexture.Release();
		UnityEngine.Object.Destroy(renderTexture);
		request.ThumbnailTexture = texture2D;
		if (request.Debug)
		{
			string text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/ParalivesDebugImages/";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string text2 = text + "TestThumbnail.png";
			File.WriteAllBytes(text2, request.ThumbnailTexture.EncodeToPNG());
			Debug.Log("Thumbnail image was saved on disk at path: " + text2);
		}
		else if (request.EquipmentGUID != 0L || request.PresetGUID != 0L)
		{
			if (request.WriteOnDisk)
			{
				_ = request.GlobalColors;
				_ = SwatchManager.Instance.GetSwatchByColor(request.OverrideColors, 0uL)?.GUID;
				if (request.EquipmentGUID != 0L)
				{
					ThumbnailManager.Instance.SavePNG(request.ThumbnailTexture, ThumbnailManager.GetFilePath(request.EquipmentGUID), "_GeneratedThumbnails/Equipments/");
				}
				else if (request.PresetGUID != 0L)
				{
					ThumbnailManager.Instance.SavePNG(request.ThumbnailTexture, ThumbnailManager.GetFilePath(request.PresetGUID), "_GeneratedThumbnails/Presets/");
				}
			}
		}
		else if (request.OutfitGUID == 0L)
		{
			foreach (AssetCharacter character in CharacterManager.Instance.Characters)
			{
				if (character.GUID == request.CharacterAssetGUID)
				{
					character.SaveThumbnailTexture(texture2D);
				}
			}
		}
		request.OnThumbnailCreatedCallback();
	}

	protected override bool IsCompleted(CharacterThumbnailCreationRequest request)
	{
		return request.CurrentPhase == CharacterThumbnailCreationPhase.Finalize;
	}
}
