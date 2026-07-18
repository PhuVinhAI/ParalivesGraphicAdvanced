using System;
using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
[ClassFilters(new InspectorFilterTypes[]
{
	InspectorFilterTypes.CharacterModelGUID,
	InspectorFilterTypes.CharacterCreatorTag,
	InspectorFilterTypes.CharacterYOffset
})]
[InspectorComponentHeader(true, "https://paralives.wiki.gg/wiki/Creating_a_Clothing_Item")]
public class Equipment : SettingBase
{
	[GenerateDuplicationAPI("")]
	public EquipmentItem[] EquipmentItems;

	[IgnoreGenerateSettingAPI]
	public EquipmentSlot[] EquipmentSlots;

	[IgnoreGenerateSettingAPI]
	public EquipmentConflict[] EquipmentConflictProcessing;

	[IgnoreGenerateSettingAPI]
	public EquipmentTextureCondition[] EquipmentTextureConditions;

	[IgnoreGenerateSettingAPI]
	public CharacterYOffset[] CharacterYOffsets;

	[IgnoreGenerateSettingAPI]
	public ZOrderLayer[] ZOrderLayers;

	[IgnoreGenerateSettingAPI]
	public ZOrderIconMapping[] ZOrderIconMappings;

	[Tooltip("Global color tag for calculation of default opacity of some equipments")]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong SkinTagForDefaultOpacityOverrideCaculation;

	[Header("Equipment UI")]
	[IgnoreGenerateSettingAPI]
	public int NumberOfEquipmentPerRowInLayersUI;

	[IgnoreGenerateSettingAPI]
	public int MaxNumberOfRowsInLayersUI;

	[Header("Optimization")]
	[Tooltip("Make all equipment textures cropped and regenerate their texture qualities. This will trigger a texture reimport.")]
	[IgnoreGenerateSettingAPI]
	public Action ActionRefreshTextures;

	private Dictionary<ulong, EquipmentItem> _equipmentDictionary = new Dictionary<ulong, EquipmentItem>();

	[Header("Thumbnails")]
	[Tooltip("Generate all equipment thumbnails, even if they already exist.")]
	[IgnoreGenerateSettingAPI]
	public Action ActionGenerateAllThumbnails;

	[Tooltip("Generate only new inexistent thumbnails")]
	[IgnoreGenerateSettingAPI]
	public Action ActionGenerateNewThumbnails;

	public override void Start()
	{
		SetEquipmentTestAction();
		SetRefreshTexturesAction();
		RefreshDictionary();
		SetThumbnailActions();
		SetEquipmentDuplicateAction();
	}

	public override void UpdateWhenDirty()
	{
		SetEquipmentTestAction();
		SetRefreshTexturesAction();
		RefreshDictionary();
		SetThumbnailActions();
		SetEquipmentDuplicateAction();
	}

	private void SetEquipmentDuplicateAction()
	{
		EquipmentItem[] equipmentItems = EquipmentItems;
		foreach (EquipmentItem equipment in equipmentItems)
		{
			equipment.ActionDuplicate = delegate
			{
				EquipmentItemDuplicator.Duplicate(equipment);
				UIInspector[] array = UnityEngine.Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
				SetEquipmentDuplicateAction();
			};
		}
	}

	private void RefreshDictionary()
	{
		_equipmentDictionary.Clear();
		EquipmentItem[] equipmentItems = EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			if (!_equipmentDictionary.ContainsKey(equipmentItem.GUID))
			{
				_equipmentDictionary.Add(equipmentItem.GUID, equipmentItem);
			}
		}
	}

	private void SetThumbnailActions()
	{
		ActionGenerateAllThumbnails = delegate
		{
			EquipmentManager.Instance.StartCoroutine(EquipmentManager.Instance.GenerateAllThumbnails(force: true, EquipmentItems));
		};
		ActionGenerateNewThumbnails = delegate
		{
			EquipmentManager.Instance.StartCoroutine(EquipmentManager.Instance.GenerateAllThumbnails(force: false, EquipmentItems));
		};
	}

	private void SetEquipmentTestAction()
	{
		EquipmentItem[] equipmentItems = EquipmentItems;
		foreach (EquipmentItem equipment in equipmentItems)
		{
			if (equipment.Meshes == null)
			{
				continue;
			}
			EquipmentMesh[] meshes = equipment.Meshes;
			foreach (EquipmentMesh mesh in meshes)
			{
				mesh.ActionTestDeformations = delegate
				{
					DeformationTestManager.Instance.TestEquipmentDeformation(mesh.MeshGUID, equipment.CharacterModelGUID);
				};
			}
		}
	}

	private void SetRefreshTexturesAction()
	{
		ActionRefreshTextures = delegate
		{
			int num = 0;
			EquipmentItem[] equipmentItems = EquipmentItems;
			foreach (EquipmentItem equipmentItem in equipmentItems)
			{
				if (equipmentItem.Textures != null && !equipmentItem.IsStandalone && !equipmentItem.IsDecal)
				{
					EquipmentTexture[] textures = equipmentItem.Textures;
					foreach (EquipmentTexture equipmentTexture in textures)
					{
						AssetTexture assetTexture = (AssetTexture)AssetManager.Instance.GetAsset(equipmentTexture.TextureGUID);
						if (assetTexture != null)
						{
							assetTexture.GenerateTextureQualities = GenerateTextureQualityTypes.YesWithCharacterSettings;
							assetTexture.IsClampTextureWrapMode = true;
							assetTexture.IsCropped = true;
							assetTexture.IsImportDirty = true;
							AssetManager.Instance.WriteMetaFile(assetTexture);
							AssetManager.Instance.ReimportNeeded = true;
							num++;
						}
						AssetTexture assetTexture2 = (AssetTexture)AssetManager.Instance.GetAsset(equipmentTexture.MaskTextureGUID);
						if (assetTexture2 != null)
						{
							assetTexture2.GenerateTextureQualities = GenerateTextureQualityTypes.YesWithCharacterSettings;
							assetTexture2.IsClampTextureWrapMode = true;
							assetTexture2.IsCropped = true;
							assetTexture2.IsImportDirty = true;
							AssetManager.Instance.WriteMetaFile(assetTexture2);
							AssetManager.Instance.ReimportNeeded = true;
							num++;
						}
					}
				}
			}
			if (num == 0)
			{
				UI.Get<UIPrompt>().ShowOk("UIPrompt_TextureCropping", "UIPrompt_TextureCroppingMessage", null, 0uL);
			}
		};
	}

	public ZOrderLayer GetZOrderLayerByGUID(ulong zOrderGUID)
	{
		ZOrderLayer[] zOrderLayers = ZOrderLayers;
		foreach (ZOrderLayer zOrderLayer in zOrderLayers)
		{
			if (zOrderLayer.GUID == zOrderGUID)
			{
				return zOrderLayer;
			}
		}
		return null;
	}

	public EquipmentTextureCondition GetTextureConditionByGUID(ulong conditionGUID)
	{
		EquipmentTextureCondition[] equipmentTextureConditions = EquipmentTextureConditions;
		foreach (EquipmentTextureCondition equipmentTextureCondition in equipmentTextureConditions)
		{
			if (equipmentTextureCondition.GUID == conditionGUID)
			{
				return equipmentTextureCondition;
			}
		}
		return null;
	}

	public EquipmentItem GetEquipmentByGUID(ulong equipmentItemGUID)
	{
		if (_equipmentDictionary.ContainsKey(equipmentItemGUID))
		{
			return _equipmentDictionary[equipmentItemGUID];
		}
		return null;
	}

	public (EquipmentItem equipment, int index) GetEquipmentAndIndexByGUID(ulong equipmentItemGUID)
	{
		for (int i = 0; i < EquipmentItems.Length; i++)
		{
			if (EquipmentItems[i].GUID == equipmentItemGUID)
			{
				return (equipment: EquipmentItems[i], index: i);
			}
		}
		return (equipment: null, index: -1);
	}

	public CharacterYOffset GetCharacterYOffsetByGUID(ulong characterOffsetGUID)
	{
		CharacterYOffset[] characterYOffsets = CharacterYOffsets;
		foreach (CharacterYOffset characterYOffset in characterYOffsets)
		{
			if (characterYOffset.GUID == characterOffsetGUID)
			{
				return characterYOffset;
			}
		}
		return null;
	}

	public Sprite GetIconByZOrder(ulong zOrderGUID)
	{
		ZOrderIconMapping[] zOrderIconMappings = ZOrderIconMappings;
		foreach (ZOrderIconMapping zOrderIconMapping in zOrderIconMappings)
		{
			if (zOrderIconMapping.ZOrderGUID == zOrderGUID)
			{
				return AssetManager.Instance.GetSprite(zOrderIconMapping.TextureIconGUID);
			}
		}
		return null;
	}
}
