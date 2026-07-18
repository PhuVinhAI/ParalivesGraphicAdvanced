using System;
using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
[InspectorComponentHeader(true, "https://paralives.wiki.gg/wiki/Adding_Texture_Assets_to_Create_Surfaces")]
public class Surfaces : SettingBase
{
	public Surface[] AllSurfaces;

	[Header("Walls and Floors")]
	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public ulong DefaultWallSurface;

	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public ulong DefaultWallTopSurface;

	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public ulong DefaultFloorSurface;

	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public ulong DefaultCeilingSurface;

	public ulong DefaultCeilingSwatch;

	[Header("Surface Groups")]
	public SurfaceGroup[] SurfaceGroups;

	[Header("Global values")]
	public ShaderLightingMethod DefaultLightingMethod;

	public float DefaultSmoothness;

	public float DefaultNoiseScale;

	[Header("Optimisation")]
	public Action ActionGenerateTextureQualitiesAndMipMapsForAllSurfaces;

	public bool EnableMaterialBatching = true;

	[Header("Thumbnails")]
	public Action RegenerateAllThumbnails;

	public Action GenerateNewThumbnails;

	private Dictionary<ulong, Surface> _surfaceDictionary = new Dictionary<ulong, Surface>();

	public List<Surface> Ceilings { get; set; } = new List<Surface>();

	public List<Surface> Floors { get; set; } = new List<Surface>();

	public List<Surface> Walls { get; set; } = new List<Surface>();

	public List<Surface> Roofs { get; set; } = new List<Surface>();

	public Surface GetSurfaceByGUID(ulong guid)
	{
		if (_surfaceDictionary.ContainsKey(guid))
		{
			return _surfaceDictionary[guid];
		}
		return null;
	}

	public (Surface surface, int index) GetSurfaceAndIndexByGUID(ulong GUID)
	{
		for (int i = 0; i < AllSurfaces.Length; i++)
		{
			if (AllSurfaces[i].GUID == GUID)
			{
				return (surface: AllSurfaces[i], index: i);
			}
		}
		return (surface: null, index: -1);
	}

	public SurfaceGroup GetSurfaceGroupByGUID(ulong GUID)
	{
		SurfaceGroup[] surfaceGroups = SurfaceGroups;
		foreach (SurfaceGroup surfaceGroup in surfaceGroups)
		{
			if (surfaceGroup.GUID == GUID)
			{
				return surfaceGroup;
			}
		}
		return null;
	}

	public override void Start()
	{
		SetupAll();
	}

	public override void OnCompiled()
	{
		SetupAll();
	}

	public override void UpdateWhenDirty()
	{
		SetupAll();
	}

	private void SetupAll()
	{
		RefreshDictionnariesAndLists();
		SetThumbnailRefreshAction();
		SetTextureQualityAndMipMapsAction();
		MaterialBuilder.ResetBatching();
	}

	private void SetThumbnailRefreshAction()
	{
		RegenerateAllThumbnails = delegate
		{
			GenerateSurfaceThumbnails(force: true);
		};
		GenerateNewThumbnails = delegate
		{
			GenerateSurfaceThumbnails(force: false);
		};
	}

	private void GenerateSurfaceThumbnails(bool force)
	{
		Surfaces surfaces = Settings.Get<Surfaces>();
		foreach (Swatch item in SwatchManager.Instance.GetAllSwatchesForGroup(surfaces.GetSurfaceByGUID(surfaces.DefaultWallSurface).DefaultSwatchGroup))
		{
			foreach (Surface wall in Walls)
			{
				if (force || !ThumbnailManager.Instance.ThumbnailExistAtPath(ThumbnailManager.GetSurfaceThumbnailPath(wall.GUID)))
				{
					SurfaceThumbnailManager.Instance.CreateRequest(wall.GUID, null, item.GetColors());
				}
			}
		}
		foreach (Swatch item2 in SwatchManager.Instance.GetAllSwatchesForGroup(surfaces.GetSurfaceByGUID(surfaces.DefaultFloorSurface).DefaultSwatchGroup))
		{
			foreach (Surface floor in Floors)
			{
				if (force || !ThumbnailManager.Instance.ThumbnailExistAtPath(ThumbnailManager.GetSurfaceThumbnailPath(floor.GUID)))
				{
					SurfaceThumbnailManager.Instance.CreateRequest(floor.GUID, null, item2.GetColors());
				}
			}
		}
		foreach (Swatch item3 in SwatchManager.Instance.GetAllSwatchesForGroup(surfaces.GetSurfaceByGUID(surfaces.DefaultCeilingSurface).DefaultSwatchGroup))
		{
			foreach (Surface ceiling in Ceilings)
			{
				if (force || !ThumbnailManager.Instance.ThumbnailExistAtPath(ThumbnailManager.GetSurfaceThumbnailPath(ceiling.GUID)))
				{
					SurfaceThumbnailManager.Instance.CreateRequest(ceiling.GUID, null, item3.GetColors());
				}
			}
		}
	}

	private void SetTextureQualityAndMipMapsAction()
	{
		ActionGenerateTextureQualitiesAndMipMapsForAllSurfaces = delegate
		{
			List<AssetTexture> list = new List<AssetTexture>();
			List<AssetTexture> list2 = new List<AssetTexture>();
			Surface[] allSurfaces = AllSurfaces;
			foreach (Surface surface in allSurfaces)
			{
				if (surface.Texture != 0L)
				{
					list.Add(AssetManager.Instance.GetAssetOfType<AssetTexture>(surface.Texture));
				}
				if (surface.SmoothnessMap != 0L)
				{
					list.Add(AssetManager.Instance.GetAssetOfType<AssetTexture>(surface.SmoothnessMap));
				}
				if (surface.NormalAndAmbientOcclusionMap != 0L)
				{
					list.Add(AssetManager.Instance.GetAssetOfType<AssetTexture>(surface.NormalAndAmbientOcclusionMap));
				}
				if (surface.ColorZoneMap != 0L)
				{
					AssetTexture assetOfType = AssetManager.Instance.GetAssetOfType<AssetTexture>(surface.ColorZoneMap);
					list.Add(assetOfType);
					list2.Add(assetOfType);
				}
			}
			CatalogueItem[] allItems = Settings.Get<Items>().AllItems;
			foreach (CatalogueItem catalogueItem in allItems)
			{
				if (catalogueItem.Prefab != 0L)
				{
					AssetPrefab assetOfType2 = AssetManager.Instance.GetAssetOfType<AssetPrefab>(catalogueItem.Prefab);
					if (assetOfType2 != null)
					{
						GameObject gameObject = assetOfType2.Load(forEdition: false, isNestedPrefab: false, 0uL);
						if (!(gameObject == null))
						{
							ItemObjectRoot component = gameObject.GetComponent<ItemObjectRoot>();
							if (!(component == null))
							{
								foreach (ItemMeshReference child in component.GetChildren<ItemMeshReference>())
								{
									if (child.DecalMap != 0L)
									{
										list.Add(AssetManager.Instance.GetAssetOfType<AssetTexture>(child.DecalMap));
									}
									if (child.DetailMap != 0L)
									{
										list.Add(AssetManager.Instance.GetAssetOfType<AssetTexture>(child.DetailMap));
									}
									if (child.ColorZoneMap != 0L)
									{
										list.Add(AssetManager.Instance.GetAssetOfType<AssetTexture>(child.ColorZoneMap));
									}
								}
								UnityEngine.Object.Destroy(component.gameObject);
							}
						}
					}
				}
			}
			foreach (FramePicture picture in Settings.Get<FramePictures>().Pictures)
			{
				AssetTexture assetOfType3 = AssetManager.Instance.GetAssetOfType<AssetTexture>(picture.TextureGUID);
				list.Add(assetOfType3);
				list2.Add(assetOfType3);
			}
			(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetTexture>();
			for (int j = 0; j < assetsOfType.Item2; j++)
			{
				AssetTexture assetTexture = assetsOfType.Item1[j] as AssetTexture;
				if (list.Contains(assetTexture))
				{
					bool flag = false;
					if (!list2.Contains(assetTexture))
					{
						if (!assetTexture.GenerateMipMaps && !assetTexture.NeverGenerateMipMaps)
						{
							flag = true;
						}
						assetTexture.GenerateMipMaps = true;
					}
					if (assetTexture.GenerateTextureQualities != GenerateTextureQualityTypes.YesWithObjectSettings)
					{
						flag = true;
					}
					assetTexture.GenerateTextureQualities = GenerateTextureQualityTypes.YesWithObjectSettings;
					if (flag)
					{
						assetTexture.Reimport();
						AssetManager.Instance.WriteMetaFile(assetTexture);
					}
				}
			}
		};
	}

	private void RefreshDictionnariesAndLists()
	{
		_surfaceDictionary.Clear();
		Surface[] allSurfaces = AllSurfaces;
		foreach (Surface surface in allSurfaces)
		{
			if (_surfaceDictionary.ContainsKey(surface.GUID))
			{
				continue;
			}
			_surfaceDictionary.Add(surface.GUID, surface);
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			if (surface.BuildModeTags == null)
			{
				continue;
			}
			UlongAndGuid[] buildModeTags = surface.BuildModeTags;
			foreach (UlongAndGuid ulongAndGuid in buildModeTags)
			{
				BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(ulongAndGuid);
				if (tagByGUID != null)
				{
					if (tagByGUID.PaintCategory == PaintCategory.Walls)
					{
						flag = true;
					}
					if (tagByGUID.PaintCategory == PaintCategory.Ceilings)
					{
						flag2 = true;
					}
					if (tagByGUID.PaintCategory == PaintCategory.Floors)
					{
						flag3 = true;
					}
					if (tagByGUID.PaintCategory == PaintCategory.Roofs)
					{
						flag4 = true;
					}
				}
			}
			if (flag)
			{
				Walls.Add(surface);
			}
			if (flag2)
			{
				Ceilings.Add(surface);
			}
			if (flag3)
			{
				Floors.Add(surface);
			}
			if (flag4)
			{
				Roofs.Add(surface);
			}
		}
	}

	public bool IsSurfaceFloor(Surface surface)
	{
		return Floors.Contains(surface);
	}

	public bool IsSurfaceWall(Surface surface)
	{
		return Walls.Contains(surface);
	}

	public bool IsSurfaceCeiling(Surface surface)
	{
		return Ceilings.Contains(surface);
	}

	public bool IsSurfaceRoof(Surface surface)
	{
		return Roofs.Contains(surface);
	}
}
