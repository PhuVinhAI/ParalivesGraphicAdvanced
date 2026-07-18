using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class ItemMannequinCreationManager : RequestManagerBase<ItemMannequinCreationRequest>
{
	[Header("References")]
	public GameObject CharacterObject;

	private CharacterVisual _visual;

	private bool _meshCreated;

	private bool _textureApplied;

	public static ItemMannequinCreationManager Instance { get; private set; }

	public ulong CurrentCharacterForMannequinWaitingForCreation { get; set; }

	private void Awake()
	{
		_visual = CharacterObject.GetComponent<CharacterVisual>();
		Instance = this;
	}

	public ItemMannequinCreationRequest CreateRequest(ulong outfitGUID, List<ulong> tagFilters, ItemMannequinCreationRequest.CreationFinished onMaterialCreated)
	{
		ulong defaultModel = Settings.Get<CharacterModels>().DefaultModel;
		CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(defaultModel);
		if (modelByGUID == null)
		{
			return null;
		}
		ulong defaultThumbnailModel = modelByGUID.DefaultThumbnailModel;
		ulong dummyCharacter = GetDummyCharacter(defaultThumbnailModel);
		ItemMannequinCreationRequest itemMannequinCreationRequest = CreateRequest(outfitGUID, removePending: true);
		itemMannequinCreationRequest.OutfitGUID = outfitGUID;
		itemMannequinCreationRequest.DummyCharacterGUID = dummyCharacter;
		itemMannequinCreationRequest.TagFilters = tagFilters;
		itemMannequinCreationRequest.OnCreationFinished += onMaterialCreated;
		_visual.CharacterGUID = dummyCharacter;
		return itemMannequinCreationRequest;
	}

	protected override void UpdateRequest(ItemMannequinCreationRequest request)
	{
		if (request.IsCancelled)
		{
			request.CurrentPhase = ItemMannequinCreationPhase.Finalize;
		}
		else if (request.CurrentPhase == ItemMannequinCreationPhase.LoadCharacterWithOutfit)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(request.DummyCharacterGUID);
			if (characterByGUID == null)
			{
				request.IsCancelled = true;
				return;
			}
			AssetCharacterVisualData data = characterByGUID.Visual.Data;
			SaveDataCharacterModel currentCharacterModel = characterByGUID.GetCurrentCharacterModel();
			List<SaveDataCharacterEquipment> equipments = new List<SaveDataCharacterEquipment>();
			if (request.OutfitGUID != 0L)
			{
				AssetOutfit premadeOutfitByGUID = OutfitManager.Instance.GetPremadeOutfitByGUID(request.OutfitGUID);
				if (premadeOutfitByGUID == null)
				{
					request.IsCancelled = true;
					return;
				}
				equipments = premadeOutfitByGUID.Data.Equipments;
			}
			PurgeEquipmentList(equipments, request.TagFilters);
			currentCharacterModel.ToEquipForAllOutfits.Clear();
			data.AutoEquipedEquipments.Clear();
			OutfitManager.Instance.GetCurrentOutfit(characterByGUID).Equipments = equipments;
			data.IsMeshCompositionDirty = true;
			data.IsTextureDirty = true;
			data.ForThumbnail = true;
			data.ForMannequin = true;
			CurrentCharacterForMannequinWaitingForCreation = request.DummyCharacterGUID;
			_meshCreated = false;
			_textureApplied = false;
			CharacterObject.SetActive(value: true);
			request.CurrentPhase = ItemMannequinCreationPhase.WaitingForCharacter;
		}
		else if (request.CurrentPhase == ItemMannequinCreationPhase.WaitingForCharacter)
		{
			if (_meshCreated && _textureApplied)
			{
				SetThumbnailLayer(_visual.transform);
				request.CurrentPhase = ItemMannequinCreationPhase.PlayAnimation;
			}
		}
		else if (request.CurrentPhase == ItemMannequinCreationPhase.PlayAnimation)
		{
			CurrentCharacterForMannequinWaitingForCreation = 0uL;
			CharacterCreatorThumbnails.ThumbnailFramingRule ruleByGUID = Settings.Get<CharacterCreatorThumbnails>().GetRuleByGUID(Settings.Get<CharacterOutfits>().ThumbnailPositionForAdultModelOutfit);
			if (_visual.CharacterAnimator != null)
			{
				request.TimeToWait = _visual.CharacterAnimator.PlayAnimation(ruleByGUID.PoseAnimation, null, 0f).Length;
				if (ruleByGUID.AnimationDurationOverride != 0f)
				{
					request.TimeToWait = ruleByGUID.AnimationDurationOverride;
				}
			}
			request.CurrentPhase = ItemMannequinCreationPhase.GetMaterialAndMesh;
		}
		else if (request.CurrentPhase == ItemMannequinCreationPhase.GetMaterialAndMesh)
		{
			if (request.TimeToWait > 0f)
			{
				request.TimeToWait -= Time.unscaledDeltaTime;
				return;
			}
			Material material = new Material(_visual.Renderer.sharedMaterial);
			request.Material = material;
			request.Mesh = _visual.Mesh.Copy();
			request.OnItemMannequinCreatedCallback();
			request.CurrentPhase = ItemMannequinCreationPhase.DeactivateCharacter;
		}
		else if (request.CurrentPhase == ItemMannequinCreationPhase.DeactivateCharacter)
		{
			DeactivateCharacter(request);
			request.CurrentPhase = ItemMannequinCreationPhase.Finalize;
		}
		else
		{
			_ = request.CurrentPhase;
			_ = 5;
		}
	}

	protected override bool IsCompleted(ItemMannequinCreationRequest request)
	{
		return request.CurrentPhase == ItemMannequinCreationPhase.Finalize;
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

	private ulong GetDummyCharacter(ulong dummyGUID)
	{
		if (dummyGUID == 0L)
		{
			return 0uL;
		}
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			if (assetsOfType.Item1[i] is AssetCharacter { IsMannequinDummy: not false } assetCharacter)
			{
				if (assetCharacter.PremadeGUID == dummyGUID)
				{
					return assetCharacter.GUID;
				}
				AssetManager.Instance.DeleteAsset(assetCharacter);
			}
		}
		AssetCharacter assetCharacter2 = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(dummyGUID);
		assetCharacter2.IsVisibleInWorld = false;
		assetCharacter2.IsMannequinDummy = true;
		AssetManager.Instance.WriteMetaFile(assetCharacter2);
		return assetCharacter2.GUID;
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

	private void DeactivateCharacter(ItemMannequinCreationRequest request)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(request.DummyCharacterGUID);
		if (characterByGUID != null)
		{
			AssetCharacterVisual visual = characterByGUID.Visual;
			visual.Data.ForThumbnail = false;
			visual.Data.ForMannequin = false;
			_visual.TextureDictionary.Clear();
			_visual.ResetObjects();
			CharacterObject.SetActive(value: false);
		}
	}

	private void PurgeEquipmentList(List<SaveDataCharacterEquipment> equipments, List<ulong> tagFilters)
	{
		Equipment equipment = Settings.Get<Equipment>();
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		_ = OutfitManager.Instance;
		for (int num = equipments.Count - 1; num >= 0; num--)
		{
			EquipmentItem equipmentByGUID = equipment.GetEquipmentByGUID(equipments[num].EquipmentGUID);
			if (equipmentByGUID == null || equipmentByGUID.Tags == null)
			{
				continue;
			}
			bool flag = false;
			UlongAndGuid[] tags = equipmentByGUID.Tags;
			int num2 = 0;
			if (num2 < tags.Length)
			{
				UlongAndGuid ulongAndGuid = tags[num2];
				if (tagFilters.Count > 0)
				{
					if (!FilterTag(characterCreatorTags.GetTagByGUID(ulongAndGuid), tagFilters, characterCreatorTags))
					{
						goto IL_008a;
					}
				}
				else if (OutfitManager.Instance.GetMostParentWithIgnorePerOutfitType(ulongAndGuid) != null)
				{
					goto IL_008a;
				}
			}
			goto IL_0097;
			IL_008a:
			flag = true;
			goto IL_0097;
			IL_0097:
			if (flag)
			{
				equipments.RemoveAt(num);
			}
		}
	}

	private bool FilterTag(CharacterCreatorTag tag, List<ulong> tagFilters, CharacterCreatorTags tagSettings)
	{
		if (tag == null)
		{
			return false;
		}
		if (tagFilters.Contains(tag.GUID))
		{
			return true;
		}
		return FilterTag(tagSettings.GetTagByGUID(tagSettings.GetParent(tag.GUID)), tagFilters, tagSettings);
	}
}
