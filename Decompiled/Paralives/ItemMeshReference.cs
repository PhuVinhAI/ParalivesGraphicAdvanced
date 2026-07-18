using System;
using System.Collections.Generic;
using System.Text;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class ItemMeshReference : ItemObjectComponent
{
	[Header("Mesh and Surfaces")]
	[AssetInspector(AssetType.Mesh)]
	public ulong AssetMesh;

	public Action SetEditedPrefabSizeToMeshSize;

	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public List<UlongAndGuid> Surfaces = new List<UlongAndGuid>();

	[AssetInspector(AssetType.Texture)]
	public ulong ColorZoneMap;

	[Tooltip("If true, the collider will use MeshForCollision intead of AssetMesh for collision. Rendering will still use AssetMesh")]
	public bool OverrideMeshForCollision;

	[VisibilityBasedOnBoolField("OverrideMeshForCollision", true)]
	[AssetInspector(AssetType.Mesh)]
	[Tooltip("This mesh will be used for collision instead of AssetMesh. A null value will fallback to using AssetMesh for collision.")]
	public ulong MeshForCollision;

	[Tooltip("If true, an outline will be shown when the mouse is over the object. Meshes like trees, bushes and other meshes using Triangle alpha cards should have this disabled.")]
	public bool ShowOutlineOnMouseOver = true;

	[Tooltip("Force this object to be rendered in the AfterStencilBuffer layer. Useful for objects with transparent materials.")]
	public bool ForceUseAfterStencilBufferLayer;

	public ShadowCastingMode ShadowCastingMode = ShadowCastingMode.On;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public List<UlongAndGuid> PaintableZoneTag = new List<UlongAndGuid>();

	[Header("Per-mesh texture maps")]
	[AssetInspector(AssetType.Texture)]
	public ulong DetailMap;

	[AssetInspector(AssetType.Texture)]
	public ulong DecalMap;

	[AssetInspector(AssetType.Texture)]
	public ulong DirtyOverlay;

	[Header("Mesh Resizing")]
	public bool3 IsResizable;

	public bool HasUserPadding;

	[VisibilityBasedOnBoolField("HasUserPadding", true)]
	public Vector3 PaddingMin;

	[VisibilityBasedOnBoolField("HasUserPadding", true)]
	public Vector3 PaddingMax;

	[VisibilityBasedOnBoolField("HasUserPadding", true)]
	public Vector3 DefaultPadding;

	[VisibilityBasedOnBoolField("HasUserPadding", true)]
	public bool CanUnlock;

	public bool HasMetadataPadding;

	[Header("Auto Tiling")]
	[SettingItemReference(typeof(ItemAutoTiling), "AutoTilingPresets", true)]
	public ulong AutoTiling;

	[Header("Indexes")]
	public int MeshIndex;

	[Header("Layers")]
	public int LayerOffset;

	public MeshFilter MeshFilter { get; private set; }

	public MeshRenderer MeshRenderer { get; private set; }

	public MeshCollider MeshCollider { get; private set; }

	public RaycastTarget RaycastTarget { get; private set; }

	public bool WasResized { get; set; }

	public bool IsGlass { get; set; }

	public List<SurfaceSkinOverride> SurfacesOverrides { get; set; }

	public bool HasComponentStencilBufferHole { get; set; }

	private void Awake()
	{
		SetEditedPrefabSizeToMeshSize = delegate
		{
			if (MeshFilter.mesh != null)
			{
				Vector3 size = MeshFilter.mesh.bounds.size;
				base.Item.Root.CubeTransform.Size = size;
			}
		};
		if (MeshFilter == null)
		{
			MeshFilter = base.gameObject.GetOrAddComponent<MeshFilter>();
		}
		if (MeshRenderer == null)
		{
			MeshRenderer = base.gameObject.GetOrAddComponent<MeshRenderer>();
		}
		if (MeshCollider == null)
		{
			MeshCollider = base.gameObject.GetOrAddComponent<MeshCollider>();
		}
		base.gameObject.layer = HybridReferences.Instance.LayerObject;
		if (IsGlass || ForceUseAfterStencilBufferLayer)
		{
			base.gameObject.layer = UnityLayersManager.Instance.GameObjects.AfterStencilBuffer;
		}
	}

	private void Start()
	{
		IsGlass = HasOneGlassSurface();
		if (IsGlass || ForceUseAfterStencilBufferLayer)
		{
			base.gameObject.layer = UnityLayersManager.Instance.GameObjects.AfterStencilBuffer;
		}
		HasComponentStencilBufferHole = GetComponent<ItemObjectWithStencilBufferHole>() != null;
	}

	private void OnDestroy()
	{
		UnityEngine.Object.Destroy(MeshFilter);
		UnityEngine.Object.Destroy(MeshRenderer);
		UnityEngine.Object.Destroy(MeshCollider);
	}

	private void OnEnable()
	{
		MeshCollider.enabled = true;
	}

	public void AddRaycastTarget(bool forEdition, GameObject forImpostor = null)
	{
		if (RaycastTarget == null)
		{
			RaycastTarget = base.gameObject.AddComponent<RaycastTarget>();
			if (forEdition)
			{
				RaycastTarget.RaycastObject = base.gameObject;
				RaycastTarget.ColliderType = ColliderType.None;
			}
			else
			{
				RaycastTarget.RaycastObject = base.Item.Root.gameObject;
				RaycastTarget.ColliderType = ColliderType.Object;
			}
		}
		if (forImpostor != null)
		{
			RaycastTarget.RaycastObject = forImpostor;
			RaycastTarget.ColliderType = ColliderType.Object;
		}
	}

	public bool SetMesh(ulong meshGUID)
	{
		if (meshGUID == AssetMesh || (meshGUID == 0L && OverrideMeshForCollision))
		{
			return false;
		}
		WasResized = false;
		AssetMesh = meshGUID;
		if (AssetMesh == 0L)
		{
			if (OverrideMeshForCollision)
			{
				Mesh mesh = AssetManager.Instance.GetMesh(MeshForCollision);
				SetMesh(null, mesh);
			}
			else
			{
				SetMesh(null, null);
			}
		}
		else
		{
			Mesh mesh2 = AssetManager.Instance.GetMesh(AssetMesh);
			Mesh colliderMesh = mesh2;
			if (OverrideMeshForCollision)
			{
				colliderMesh = AssetManager.Instance.GetMesh(MeshForCollision);
			}
			SetMesh(mesh2, colliderMesh);
		}
		return true;
	}

	public void SetMesh(Mesh renderingMesh, Mesh colliderMesh)
	{
		MeshFilter.mesh = renderingMesh;
		MeshCollider.sharedMesh = colliderMesh;
		IsGlass = HasOneGlassSurface();
		if (IsGlass || ForceUseAfterStencilBufferLayer)
		{
			base.gameObject.layer = UnityLayersManager.Instance.GameObjects.AfterStencilBuffer;
		}
	}

	public void SetShadowCastingMode()
	{
		GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode;
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemMeshReference:");
		if (MeshIndex != 0)
		{
			yaml.AppendLine(" MeshIndex:" + MeshIndex);
		}
		if (!IsResizable.Equals(default(bool3)))
		{
			bool3 isResizable = IsResizable;
			yaml.AppendLine(" IsResizable:" + isResizable.ToString());
		}
		if (HasUserPadding)
		{
			yaml.AppendLine(" HasUserPadding:" + HasUserPadding);
		}
		if (HasUserPadding)
		{
			if (PaddingMin != default(Vector3))
			{
				yaml.AppendLine("  PaddingMin:" + PaddingMin.ToString("F4"));
			}
			if (PaddingMax != default(Vector3))
			{
				yaml.AppendLine("  PaddingMax:" + PaddingMax.ToString("F4"));
			}
			if (CanUnlock)
			{
				yaml.AppendLine("  CanUnlock:" + CanUnlock);
			}
			if (DefaultPadding != default(Vector3))
			{
				Vector3 defaultPadding = DefaultPadding;
				yaml.AppendLine("  DefaultPadding:" + defaultPadding.ToString());
			}
		}
		if (HasMetadataPadding)
		{
			yaml.AppendLine(" HasMetadataPadding:" + HasMetadataPadding);
		}
		AppendPrimitiveList(yaml, Surfaces, "Surfaces:", "Surface:", 1);
		if (ColorZoneMap != 0L)
		{
			yaml.AppendLine(" ColorZoneMap:" + ColorZoneMap);
		}
		if (ShadowCastingMode != ShadowCastingMode.On)
		{
			yaml.AppendLine(" ShadowCastingMode:" + ShadowCastingMode);
		}
		AppendPrimitiveList(yaml, PaintableZoneTag, "PaintableZoneTag:", "PaintableZoneTag:", 1);
		if (OverrideMeshForCollision)
		{
			yaml.AppendLine(" OverrideMeshForCollision:" + OverrideMeshForCollision);
		}
		if (OverrideMeshForCollision)
		{
			yaml.AppendLine(" MeshForCollision:" + MeshForCollision);
		}
		if (!ShowOutlineOnMouseOver)
		{
			yaml.AppendLine(" ShowOutlineOnMouseOver:" + ShowOutlineOnMouseOver);
		}
		if (ForceUseAfterStencilBufferLayer)
		{
			yaml.AppendLine(" ForceUseAfterStencilBufferLayer:" + ForceUseAfterStencilBufferLayer);
		}
		if (DecalMap != 0L)
		{
			yaml.AppendLine(" DecalMap:" + DecalMap);
		}
		if (DetailMap != 0L)
		{
			yaml.AppendLine(" DetailMap:" + DetailMap);
		}
		if (DirtyOverlay != 0L)
		{
			yaml.AppendLine(" DirtyOverlay:" + DirtyOverlay);
		}
		if (AutoTiling != 0L)
		{
			yaml.AppendLine(" AutoTiling:" + AutoTiling);
		}
		if (Skinnable)
		{
			yaml.AppendLine(" Skinnable:" + Skinnable);
			if (SkinTagGUID != 0L)
			{
				yaml.AppendLine("  SkinTagGUID: " + SkinTagGUID);
			}
		}
		if (LayerOffset != 0)
		{
			yaml.AppendLine(" LayerOffset:" + LayerOffset);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " MeshIndex")
			{
				Put(ref MeshIndex);
			}
			if (text == " IsResizable")
			{
				Put(ref IsResizable);
			}
			if (text == " HasUserPadding")
			{
				Put(ref HasUserPadding);
			}
			if (HasUserPadding)
			{
				if (text == "  PaddingMin")
				{
					Put(ref PaddingMin);
				}
				if (text == "  PaddingMax")
				{
					Put(ref PaddingMax);
				}
				if (text == "  CanUnlock")
				{
					Put(ref CanUnlock);
				}
			}
			if (text == " HasMetadataPadding")
			{
				Put(ref HasMetadataPadding);
			}
			if (text == " Surfaces")
			{
				PutPrimitiveList(lines, Surfaces, ref i, "  Surface");
			}
			if (text == " ColorZoneMap")
			{
				Put(ref ColorZoneMap);
			}
			if (text == " ShadowCastingMode")
			{
				ShadowCastingMode = EnumService.Parse<ShadowCastingMode>(base.Value);
			}
			if (text == " PaintableZoneTag")
			{
				PutPrimitiveList(lines, PaintableZoneTag, ref i, "  PaintableZoneTag");
			}
			if (text == " OverrideMeshForCollision")
			{
				Put(ref OverrideMeshForCollision);
			}
			if (OverrideMeshForCollision && text == " MeshForCollision")
			{
				Put(ref MeshForCollision);
			}
			if (text == " ShowOutlineOnMouseOver")
			{
				Put(ref ShowOutlineOnMouseOver);
			}
			if (text == " ForceUseAfterStencilBufferLayer")
			{
				Put(ref ForceUseAfterStencilBufferLayer);
			}
			if (text == " DecalMap")
			{
				Put(ref DecalMap);
			}
			if (text == " DetailMap")
			{
				Put(ref DetailMap);
			}
			if (text == " DirtyOverlay")
			{
				Put(ref DirtyOverlay);
			}
			if (text == " AutoTiling")
			{
				Put(ref AutoTiling);
			}
			if (text == " Skinnable")
			{
				Put(ref Skinnable);
			}
			if (Skinnable && text == "  SkinTagGUID")
			{
				Put(ref SkinTagGUID);
			}
			if (text == " LayerOffset")
			{
				Put(ref LayerOffset);
			}
		}
	}

	private bool HasOneGlassSurface()
	{
		Surfaces surfaces = Settings.Get<Surfaces>();
		foreach (UlongAndGuid surface in Surfaces)
		{
			Surface surfaceByGUID = surfaces.GetSurfaceByGUID(surface);
			if (surfaceByGUID != null && (surfaceByGUID.ShaderDefiner.ShaderType == ShaderType.GlassObjects || surfaceByGUID.ShaderDefiner.ShaderType == ShaderType.GlassPanes))
			{
				return true;
			}
		}
		return false;
	}

	public override void ProcessSkinProperty(SkinProperty property)
	{
		if (!Skinnable || SkinTagGUID != property.Tag)
		{
			return;
		}
		if (property.Mesh != 0L)
		{
			base.Item.Root.MeshReferences[base.Item.GUID].AssetMesh = property.Mesh;
			SetMesh(property.Mesh);
		}
		if (property.DecalMap != 0L)
		{
			DecalMap = property.DecalMap;
		}
		if (property.DetailMap != 0L)
		{
			DetailMap = property.DetailMap;
		}
		if (property.Surfaces.Count > 0)
		{
			UlongAndGuid[] array = new UlongAndGuid[Mathf.Max(property.Surfaces.Count, Surfaces.Count)];
			SurfacesOverrides = property.Surfaces;
			for (int i = 0; i < Mathf.Max(property.Surfaces.Count, Surfaces.Count); i++)
			{
				if (property.Surfaces.Count > i && property.Surfaces[i] != null)
				{
					array[i] = property.Surfaces[i].Surface;
				}
				else
				{
					array[i] = Surfaces[i];
				}
			}
			Surfaces.Clear();
			Surfaces.AddRange(array);
		}
		if (property.SwatchGUID != 0L || property.SwatchGroup != 0L)
		{
			Swatch swatchForObject = SwatchManager.Instance.GetSwatchForObject(property.SwatchGroup, property.SwatchGUID);
			if (swatchForObject != null)
			{
				base.Item.Root.Colors = swatchForObject.GetColors();
			}
		}
		foreach (ItemMeshReference child in base.Item.Root.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.Add(child);
		}
	}
}
