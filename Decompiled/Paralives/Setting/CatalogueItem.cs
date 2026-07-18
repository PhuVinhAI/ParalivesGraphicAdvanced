using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "CustomModGUID")]
public class CatalogueItem
{
	public ulong GUID;

	[AlwaysHidden]
	public ulong CustomModGUID;

	[TranslatedText("Item_", "")]
	public string DisplayName;

	[AssetInspector(AssetType.Prefab)]
	public ulong Prefab;

	public bool OverrideInteractionGroup;

	[VisibilityBasedOnBoolField("OverrideInteractionGroup", true)]
	[SettingItemReference(typeof(Interactions), "InteractionGroups", true)]
	public ulong Interaction;

	[Tooltip("If checked, this item will be interactable even when placed on an impostor")]
	public bool OverrideImpostorInteractions;

	public bool HideFromCatalog;

	[Header("Tags")]
	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] Tag;

	[Header("Swatch")]
	public bool HasSwatches = true;

	[VisibilityBasedOnBoolField("HasSwatches", true)]
	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong SwatchGroup;

	[VisibilityBasedOnBoolField("HasSwatches", true)]
	public ulong DefaultSwatch;

	[VisibilityBasedOnBoolField("HasSwatches", true)]
	public SwatchColorZoneCount SwatchColorZoneCount;

	[VisibilityBasedOnBoolField("HasSwatches", true)]
	public SwatchThumbnailType SwatchThumbnailType = SwatchThumbnailType.OneColor;

	[VisibilityBasedOnBoolField("HasSwatches", true)]
	[SettingItemReference(typeof(Swatches), "ColorZoneNames", true)]
	public UlongAndGuid[] ColorZoneNames;

	[Header("Nested Prefab")]
	public bool OverrideNestedPrefabToSpawn;

	[VisibilityBasedOnBoolField("OverrideNestedPrefabToSpawn", true)]
	[AssetInspector(AssetType.Prefab)]
	public ulong NestedPrefabToSpawn;

	[Header("Placement")]
	public int PriceOverride;

	public float PriceMultiplier = 1f;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong PriceSkinProperty;

	public MultipurchaseOverride MultipurchaseOverride;

	[VisibilityBasedOnEnumField("MultipurchaseOverride", new int[] { 0, 2 }, false, false)]
	[Tooltip("When placing the items, auto select it")]
	public bool AutoSelect;

	[SettingItemReference(typeof(ItemResizeSnapProfiles), "SnapProfiles", true)]
	public UlongAndGuid[] ResizeSnapProfiles;

	[SettingItemReference(typeof(AnimationTweens), "AllAnimationTweens", true)]
	public ulong ItemPlacementTweenOverride;

	public CatalogueItemMeshPart[] MeshParts;

	[Tooltip("Rope items that should appear between intances of this item when placing it. Useful for electric poles, for instance.")]
	public CatalogueItemRope[] RopeItems;

	[Header("Snapping")]
	public bool OverrideSnap;

	[VisibilityBasedOnBoolField("OverrideSnap", true)]
	public ItemPlacementProfile SnapProfile;

	public RotateToSnapOverride RotateToSnapOverride;

	[Header("Rendering")]
	public bool AlwaysVisibleOnWalls;

	public bool RenderAsWall;

	public bool OverrideItemFadingFromCamera;

	[VisibilityBasedOnBoolField("OverrideItemFadingFromCamera", true)]
	[Tooltip("If true, the item will fade out when the camera is too close to it. If false, the item will not fade out when the camera is too close to it.")]
	public bool ItemShouldFadeFromCamera;

	public bool CannotBatch;

	[Header("Animation")]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong OverrideItemForAnimation;

	[Header("Bills")]
	public bool IgnoreUsageLevelFromTags;

	[VisibilityBasedOnBoolField("IgnoreUsageLevelFromTags", true)]
	[SettingItemReference(typeof(Bills), "UsageLevels", true)]
	public UlongAndGuid[] UsageLevels;

	[Header("Dirtyness")]
	[SettingItemReference(typeof(ItemDirtiness), "DirtinessSpeedTiers", true)]
	public ulong DirtinessSpeedTier;

	[Header("Brokenness")]
	[SettingItemReference(typeof(ItemBrokenness), "BreakingSpeedTiers", true)]
	public ulong BreakingSpeedTier;

	[Header("Variants in UI")]
	public ItemVariant[] ItemVariants;

	public bool SynchronizeSwatchAmongVariants;

	public bool IgnoreRememberIndexForCategory;

	public bool HasSizeVariantsOverrides;

	[VisibilityBasedOnBoolField("HasSizeVariantsOverrides", true)]
	public Vector3AndGuid[] SizeVariants;

	[Header("Collectability")]
	[SettingItemReference(typeof(Collectibles), "AllCollectibleCollections", true)]
	public ulong CollectibleCollection;

	[Header("Patreon")]
	public string PatreonName;

	private Dictionary<int, CatalogueItemMeshPart> _meshParts = new Dictionary<int, CatalogueItemMeshPart>();

	public string TranslationKey => "Item_" + DisplayName;

	public CatalogueItemMeshPart GetPartForIndex(int index)
	{
		if (_meshParts.Count == 0 && MeshParts != null)
		{
			CatalogueItemMeshPart[] meshParts = MeshParts;
			foreach (CatalogueItemMeshPart catalogueItemMeshPart in meshParts)
			{
				_meshParts.Add(catalogueItemMeshPart.MeshReferenceIndex, catalogueItemMeshPart);
			}
		}
		if (!_meshParts.ContainsKey(index))
		{
			return null;
		}
		return _meshParts[index];
	}

	public void SpawnNestedPrefabs(ItemObjectRoot root)
	{
		if (OverrideNestedPrefabToSpawn)
		{
			if (NestedPrefabToSpawn != 0L)
			{
				ItemManager.Instance.SetupNestedGameObject(root, root.transform, NestedPrefabToSpawn);
			}
		}
		else
		{
			if (Tag == null || Tag.Length == 0)
			{
				return;
			}
			BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
			UlongAndGuid[] tag = Tag;
			foreach (UlongAndGuid ulongAndGuid in tag)
			{
				BuildModeCatalogTag tagByGUID = buildModeCatalogTags.GetTagByGUID(ulongAndGuid);
				if (tagByGUID != null && tagByGUID.NestedPrefabToSpawn != 0L)
				{
					ItemManager.Instance.SetupNestedGameObject(root, root.transform, tagByGUID.NestedPrefabToSpawn);
				}
			}
		}
	}

	public bool IsMultipurchasable()
	{
		MultipurchaseOverride multipurchase = MultipurchaseOverride;
		BuildModeCatalogTags tagSetting;
		if (multipurchase == MultipurchaseOverride.NoOverride)
		{
			tagSetting = Settings.Get<BuildModeCatalogTags>();
			if (Tag == null || Tag.Length == 0)
			{
				Debug.LogWarning("Item " + DisplayName + " has no tag and no multipurchase override");
				return false;
			}
			multipurchase = GetFromTags(Tag.ToUlongArray());
		}
		return multipurchase == MultipurchaseOverride.Multipurchasable;
		MultipurchaseOverride GetFromTags(ulong[] tags)
		{
			if (tags == null || tags.Length == 0)
			{
				return MultipurchaseOverride.NoOverride;
			}
			MultipurchaseOverride multipurchaseOverride = MultipurchaseOverride.NoOverride;
			foreach (ulong guid in tags)
			{
				BuildModeCatalogTag tagByGUID = tagSetting.GetTagByGUID(guid);
				if (tagByGUID != null)
				{
					if (tagByGUID.Multipurchase != MultipurchaseOverride.NoOverride)
					{
						if (tagByGUID.Multipurchase != multipurchase && multipurchase != MultipurchaseOverride.NoOverride && Application.isEditor)
						{
							Debug.LogWarning("Item " + DisplayName + " has multiple tags with different multipurchase overrides");
						}
						multipurchaseOverride = tagByGUID.Multipurchase;
					}
					else
					{
						MultipurchaseOverride multipurchaseOverride2 = GetFromTags(tagSetting.GetParentTags(tagByGUID.GUID).ToArray());
						if (multipurchaseOverride2 != MultipurchaseOverride.NoOverride && multipurchaseOverride == MultipurchaseOverride.NoOverride)
						{
							multipurchaseOverride = multipurchaseOverride2;
						}
					}
				}
			}
			return multipurchaseOverride;
		}
	}

	public bool IsAutoSelect()
	{
		bool autoSelect = AutoSelect;
		if (MultipurchaseOverride == MultipurchaseOverride.Multipurchasable)
		{
			return false;
		}
		if (autoSelect)
		{
			return AutoSelect;
		}
		BuildModeCatalogTags tagSetting = Settings.Get<BuildModeCatalogTags>();
		if (Tag == null || Tag.Length == 0)
		{
			Debug.LogWarning("Item " + DisplayName + " has no tag and no autoselect");
			return false;
		}
		return GetFromTags(Tag.ToUlongArray());
		bool GetFromTags(ulong[] tags)
		{
			if (tags == null || tags.Length == 0)
			{
				return false;
			}
			bool flag = false;
			foreach (ulong guid in tags)
			{
				BuildModeCatalogTag tagByGUID = tagSetting.GetTagByGUID(guid);
				if (tagByGUID != null)
				{
					if (tagByGUID.AutoSelect)
					{
						flag = tagByGUID.AutoSelect;
					}
					else
					{
						bool flag2 = GetFromTags(tagSetting.GetParentTags(tagByGUID.GUID).ToArray());
						if (flag2 && flag)
						{
							flag = flag2;
						}
					}
				}
			}
			return flag;
		}
	}

	public bool RotatesToSnap()
	{
		RotateToSnapOverride rotatesToSnap = RotateToSnapOverride;
		BuildModeCatalogTags tagSetting = Settings.Get<BuildModeCatalogTags>();
		if (rotatesToSnap == RotateToSnapOverride.NoOverride)
		{
			if (Tag == null || Tag.Length == 0)
			{
				Debug.LogWarning("Item " + DisplayName + " has no tag and no multipurchase override");
				return true;
			}
			rotatesToSnap = GetFromTags(Tag.ToUlongArray());
		}
		return rotatesToSnap != RotateToSnapOverride.DoesNotRotateToSnap;
		RotateToSnapOverride GetFromTags(ulong[] tags)
		{
			if (tags == null || tags.Length == 0)
			{
				return RotateToSnapOverride.NoOverride;
			}
			RotateToSnapOverride rotateToSnapOverride = RotateToSnapOverride.NoOverride;
			foreach (ulong guid in tags)
			{
				BuildModeCatalogTag tagByGUID = tagSetting.GetTagByGUID(guid);
				if (tagByGUID != null)
				{
					if (tagByGUID.RotateToSnapOverride != RotateToSnapOverride.NoOverride)
					{
						if (tagByGUID.RotateToSnapOverride != rotatesToSnap && rotatesToSnap != RotateToSnapOverride.NoOverride && Application.isEditor)
						{
							Debug.LogWarning("Item " + DisplayName + " has multiple tags with different rotate to snap overrides");
						}
						rotateToSnapOverride = tagByGUID.RotateToSnapOverride;
					}
					else
					{
						RotateToSnapOverride rotateToSnapOverride2 = GetFromTags(tagSetting.GetParentTags(tagByGUID.GUID).ToArray());
						if (rotateToSnapOverride2 != RotateToSnapOverride.NoOverride && rotateToSnapOverride == RotateToSnapOverride.NoOverride)
						{
							rotateToSnapOverride = rotateToSnapOverride2;
						}
					}
				}
			}
			return rotateToSnapOverride;
		}
	}

	public ItemPlacementProfile GetSnapProfile()
	{
		if (OverrideSnap)
		{
			return SnapProfile;
		}
		SnappingAndAlignment snapSetting = Settings.Get<SnappingAndAlignment>();
		BuildModeCatalogTags tagSetting = Settings.Get<BuildModeCatalogTags>();
		return GetFromTags(Tag.ToUlongArray());
		ItemPlacementProfile GetFromTags(ulong[] tags)
		{
			if (tags == null || tags.Length == 0)
			{
				return snapSetting.DefaultSnapProfile;
			}
			ItemPlacementProfile itemPlacementProfile = null;
			foreach (ulong guid in tags)
			{
				BuildModeCatalogTag tagByGUID = tagSetting.GetTagByGUID(guid);
				if (tagByGUID != null)
				{
					if (tagByGUID.HasSnapProfile)
					{
						if (itemPlacementProfile != null && Application.isEditor)
						{
							Debug.LogWarning("Item " + DisplayName + " has multiple tags with different snap profile overrides");
						}
						itemPlacementProfile = tagByGUID.SnapProfile;
					}
					else
					{
						ItemPlacementProfile itemPlacementProfile2 = GetFromTags(tagSetting.GetParentTags(tagByGUID.GUID).ToArray());
						if (itemPlacementProfile2 != null && itemPlacementProfile == null)
						{
							itemPlacementProfile = itemPlacementProfile2;
						}
					}
				}
			}
			return itemPlacementProfile;
		}
	}

	public AnimationTween GetAnimationTween()
	{
		BuildModeCatalogTags tagSetting = Settings.Get<BuildModeCatalogTags>();
		AnimationTweens tweenSetting = Settings.Get<AnimationTweens>();
		AnimationTween defaultTween = tweenSetting.GetTweenByGUID(tweenSetting.ItemPlacementDefaultAnimationTween);
		if (ItemPlacementTweenOverride != 0L)
		{
			return tweenSetting.GetTweenByGUID(ItemPlacementTweenOverride);
		}
		return GetFromTags(Tag.ToUlongArray());
		AnimationTween GetFromTags(ulong[] tags)
		{
			if (tags == null || tags.Length == 0)
			{
				return defaultTween;
			}
			AnimationTween animationTween = defaultTween;
			foreach (ulong guid in tags)
			{
				BuildModeCatalogTag tagByGUID = tagSetting.GetTagByGUID(guid);
				if (tagByGUID != null)
				{
					if (tagByGUID.OverridesAnimationTween)
					{
						AnimationTween tweenByGUID = tweenSetting.GetTweenByGUID(tagByGUID.AnimationTween);
						if (animationTween != tweenByGUID && Application.isEditor)
						{
							Debug.LogWarning("Item " + DisplayName + " has multiple tags with different animation tween overrides");
						}
						animationTween = tweenByGUID;
					}
					else
					{
						AnimationTween animationTween2 = GetFromTags(tagSetting.GetParentTags(tagByGUID.GUID).ToArray());
						if (animationTween2 != defaultTween && animationTween == defaultTween)
						{
							animationTween = animationTween2;
						}
					}
				}
			}
			return animationTween;
		}
	}

	public int GetPrice()
	{
		if (PriceOverride != 0)
		{
			return PriceOverride;
		}
		if (Tag == null || Tag.Length == 0)
		{
			return 0;
		}
		BuildModeCatalogTags tagSetting = Settings.Get<BuildModeCatalogTags>();
		int basePrice = -1;
		basePrice = GetFromTags(Tag.ToUlongArray());
		if (basePrice == -1)
		{
			return 0;
		}
		return Mathf.RoundToInt((float)basePrice * PriceMultiplier);
		int GetFromTags(ulong[] tags)
		{
			if (tags == null || tags.Length == 0)
			{
				return 0;
			}
			foreach (ulong guid in tags)
			{
				BuildModeCatalogTag tagByGUID = tagSetting.GetTagByGUID(guid);
				if (tagByGUID != null)
				{
					if (tagByGUID.BasePrice != -1)
					{
						if (tagByGUID.BasePrice != basePrice && basePrice != -1 && Application.isEditor)
						{
							Debug.LogWarning("Item " + DisplayName + " has multiple tags with different base prices");
						}
						basePrice = tagByGUID.BasePrice;
					}
					else
					{
						int num = GetFromTags(tagSetting.GetParentTags(tagByGUID.GUID).ToArray());
						if (num != -1 && basePrice == -1)
						{
							basePrice = num;
						}
					}
				}
			}
			return basePrice;
		}
	}

	public bool OnlyCheckPivotAndNotBoundsForPlacement()
	{
		if (Tag == null || Tag.Length == 0)
		{
			return false;
		}
		BuildModeCatalogTags tagSetting = Settings.Get<BuildModeCatalogTags>();
		return CheckForTags(Tag.ToUlongArray());
		bool CheckForTags(ulong[] tags)
		{
			foreach (ulong guid in tags)
			{
				BuildModeCatalogTag tagByGUID = tagSetting.GetTagByGUID(guid);
				if (tagByGUID != null)
				{
					if (tagByGUID.OnlyCheckPivotAndNotBoundsForPlacement)
					{
						return true;
					}
					return CheckForTags(tagSetting.GetParentTags(tagByGUID.GUID).ToArray());
				}
			}
			return false;
		}
	}
}
