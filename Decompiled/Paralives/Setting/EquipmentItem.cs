using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "CustomModGUID")]
[GUIDFilter(InspectorFilterTypes.CharacterCreatorTag, "Tags")]
[GUIDFilter(InspectorFilterTypes.CharacterModelGUID, "CharacterModelGUID")]
[GUIDFilter(InspectorFilterTypes.CharacterYOffset, "CharacterYOffset")]
public class EquipmentItem
{
	public ulong GUID;

	[AlwaysHidden]
	public ulong CustomModGUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModelGUID;

	[Header("Visual")]
	public EquipmentMesh[] Meshes;

	public EquipmentTexture[] Textures;

	public bool IsStandalone;

	[VisibilityBasedOnBoolField("IsStandalone", true)]
	public ShaderDefiner StandaloneShader;

	[VisibilityBasedOnBoolField("IsStandalone", true)]
	public ShaderParameters StandaloneShaderParameters;

	[Header("UI")]
	public bool VisibleInCatalog = true;

	[VisibilityBasedOnBoolField("VisibleInCatalog", true)]
	[AssetInspector(AssetType.Texture)]
	[Tooltip("Can be used to override and replace the default thumbnail that the game generates by a custom catalog image for the equipment")]
	public ulong TextureIconGUID;

	[Header("Tags")]
	[Tooltip("Each tag is associated with a UI section in the Paramaker. The equipement will appear under all the UI sections associated with the selected tags.")]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] Tags;

	[Header("Swatches")]
	public bool ShowSwatch = true;

	[VisibilityBasedOnBoolField("ShowSwatch", true)]
	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong SwatchGroup;

	[VisibilityBasedOnBoolField("ShowSwatch", true)]
	public ulong DefaultSwatch;

	[VisibilityBasedOnBoolField("ShowSwatch", true)]
	[SettingItemReference(typeof(Swatches), "ColorZoneNames", true)]
	public UlongAndGuid[] ColorZoneNames;

	[VisibilityBasedOnBoolField("ShowSwatch", true)]
	public SwatchColorZoneCount SwatchColorZoneCount;

	[VisibilityBasedOnBoolField("ShowSwatch", true)]
	public SwatchThumbnailType SwatchThumbnailType = SwatchThumbnailType.OneColor;

	[SettingItemReference(typeof(Genetics), "AllTags", true)]
	public UlongAndGuid[] GeneticsTags;

	[Header("Texture Opacity")]
	public bool CanChangeOpacity;

	[Tooltip("This default opacity might be overriden in CharacterCreatorTags depending on the skin color")]
	[VisibilityBasedOnBoolField("CanChangeOpacity", true)]
	public float DefaultOpacity = 1f;

	[VisibilityBasedOnBoolField("CanChangeOpacity", true)]
	public float OpacityAttenuationRatio = 1f;

	[Header("Variants")]
	[SettingItemReference(typeof(Equipment), "EquipmentItems", true)]
	public UlongAndGuid[] EquipmentVariants;

	[Header("Requirements")]
	[Tooltip("If not empty, this tag will only appear if the selected character meets the referenced requirements")]
	public bool OverrideCharacterRequirementTag;

	[VisibilityBasedOnBoolField("OverrideCharacterRequirementTag", true)]
	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public UlongAndGuid[] CharacterRequirements;

	[Header("Auto Equip")]
	[SettingItemReference(typeof(Equipment), "EquipmentSlots", true)]
	public ulong AutoEquipWhenSlotIsEmpty;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong AutoEquipIfTagIsEmpty;

	[VisibilityBasedOnUndefinedUlongField("AutoEquipIfTagIsEmpty", false)]
	public bool AutoEquipRandomlyIfEmptyTag;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong AutoEquipWhenLifeStageChangedIfTagIsEmpty;

	[VisibilityBasedOnUndefinedUlongField("AutoEquipWhenLifeStageChangedIfTagIsEmpty", false)]
	public bool AutoEquipRandomlyWhenLifeStageChangedIfEmptyTag;

	[Tooltip("If a single SliderLogicGroup has all it's conditions met, the equipment is equiped")]
	public AutoEquipSliderLogicGroup[] AutoEquipBasedOnSliderGroups;

	public bool AutoEquipHasAdditionalRequirements;

	[VisibilityBasedOnBoolField("AutoEquipHasAdditionalRequirements", true)]
	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong AutoEquipCharacterRequirement;

	[VisibilityBasedOnBoolField("AutoEquipHasAdditionalRequirements", true)]
	public ContextRequirement AutoEquipContextRequirement;

	[Header("Decals")]
	public bool IsDecal;

	[VisibilityBasedOnBoolField("IsDecal", true)]
	public EquipmentDecalSectionData[] DecalSectionData;

	[Header("Offset")]
	[SettingItemReference(typeof(Equipment), "CharacterYOffsets", true)]
	public ulong CharacterYOffset;

	[Header("Alternate Deformation")]
	[AssetInspector(AssetType.TextureMap)]
	public ulong AlternateDeformationTextureMap;

	[Header("Layering")]
	[SettingItemReference(typeof(Equipment), "EquipmentItems", true)]
	[Tooltip("Array of possible second layer. Item 0 will be considered default. Add \"None\" item for empty option.")]
	public UlongAndGuid[] SecondaryPiecesOfEquipment;

	[SettingItemReference(typeof(Equipment), "ZOrderLayers", true)]
	[Tooltip("Array of possible alternate z-orders, allows the use of matching EquipmentTextures AlternateZOrders")]
	public UlongAndGuid[] CompatibleWithAlternateZOrders;

	[Header("Actions")]
	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;

	public int2 GetDefaultPosition(ulong decalSectionGUID)
	{
		if (!IsDecal)
		{
			return new int2(0, 0);
		}
		if (DecalSectionData != null)
		{
			EquipmentDecalSectionData[] decalSectionData = DecalSectionData;
			foreach (EquipmentDecalSectionData equipmentDecalSectionData in decalSectionData)
			{
				if (equipmentDecalSectionData.DecalSectionGUID == decalSectionGUID || decalSectionGUID == 0L)
				{
					return equipmentDecalSectionData.DefaultPosition;
				}
			}
		}
		if (decalSectionGUID == 0L)
		{
			return new int2(0, 0);
		}
		return Settings.Get<Decals>().GetDecalSectionByGUID(decalSectionGUID).DefaultPosition;
	}

	public float GetDefaultScale(ulong decalSectionGUID)
	{
		if (!IsDecal)
		{
			return 1f;
		}
		if (DecalSectionData != null)
		{
			EquipmentDecalSectionData[] decalSectionData = DecalSectionData;
			foreach (EquipmentDecalSectionData equipmentDecalSectionData in decalSectionData)
			{
				if (equipmentDecalSectionData.DecalSectionGUID == decalSectionGUID || decalSectionGUID == 0L)
				{
					return equipmentDecalSectionData.DefaultScale;
				}
			}
		}
		if (decalSectionGUID == 0L)
		{
			return 1f;
		}
		return Settings.Get<Decals>().DefaultDecalScale;
	}

	public float GetDefaultRotation(ulong decalSectionGUID)
	{
		if (!IsDecal)
		{
			return 0f;
		}
		if (DecalSectionData != null)
		{
			EquipmentDecalSectionData[] decalSectionData = DecalSectionData;
			foreach (EquipmentDecalSectionData equipmentDecalSectionData in decalSectionData)
			{
				if (equipmentDecalSectionData.DecalSectionGUID == decalSectionGUID || decalSectionGUID == 0L)
				{
					return equipmentDecalSectionData.DefaultRotation;
				}
			}
		}
		if (decalSectionGUID == 0L)
		{
			return 0f;
		}
		return Settings.Get<Decals>().DefaultDecalRotation;
	}

	public bool2 GetDefaultFlip(ulong decalSectionGUID)
	{
		if (!IsDecal)
		{
			return new bool2(x: false, y: false);
		}
		if (DecalSectionData != null)
		{
			EquipmentDecalSectionData[] decalSectionData = DecalSectionData;
			foreach (EquipmentDecalSectionData equipmentDecalSectionData in decalSectionData)
			{
				if (equipmentDecalSectionData.DecalSectionGUID == decalSectionGUID || decalSectionGUID == 0L)
				{
					return equipmentDecalSectionData.DefaultFlip;
				}
			}
		}
		if (decalSectionGUID == 0L)
		{
			return new bool2(x: false, y: false);
		}
		return Settings.Get<Decals>().GetDecalSectionByGUID(decalSectionGUID).AutoFlip;
	}

	public Dictionary<BodySides, bool> GetOccupiedBodySides()
	{
		Dictionary<BodySides, bool> dictionary = new Dictionary<BodySides, bool>();
		if (Meshes != null)
		{
			EquipmentMesh[] meshes = Meshes;
			foreach (EquipmentMesh equipmentMesh in meshes)
			{
				if (!dictionary.ContainsKey(equipmentMesh.Side))
				{
					dictionary.Add(equipmentMesh.Side, value: false);
				}
			}
		}
		if (Textures != null)
		{
			EquipmentTexture[] textures = Textures;
			foreach (EquipmentTexture equipmentTexture in textures)
			{
				if (!dictionary.ContainsKey(equipmentTexture.Side))
				{
					dictionary.Add(equipmentTexture.Side, value: false);
				}
			}
		}
		return dictionary;
	}

	public ulong GetCurrentZOrder()
	{
		if (Textures != null)
		{
			EquipmentTexture[] textures = Textures;
			foreach (EquipmentTexture equipmentTexture in textures)
			{
				if (equipmentTexture.HasAlternateZOrder)
				{
					return equipmentTexture.ZOrderLayer;
				}
			}
		}
		return 0uL;
	}

	public ulong GetAlternateZOrder()
	{
		if (Textures != null)
		{
			EquipmentTexture[] textures = Textures;
			foreach (EquipmentTexture equipmentTexture in textures)
			{
				if (equipmentTexture.HasAlternateZOrder)
				{
					return equipmentTexture.AlternateZOrder;
				}
			}
		}
		return 0uL;
	}
}
