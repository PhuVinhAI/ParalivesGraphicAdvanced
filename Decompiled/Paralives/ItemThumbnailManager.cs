using Setting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ItemThumbnailManager : RequestManagerBase<ItemThumbnailRequest>
{
	[Header("References")]
	public Camera ThumbnailCamera;

	public Light DirectionalLight;

	public static ItemThumbnailManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public ItemThumbnailRequest CreateRequest(ulong itemCatalogGUID, ItemThumbnailRequest.ThumbnailCreatedIndex onThumbnailCreatedIndex = null, Color[] colors = null, int alternateMeshIndex = -1, ulong alternateMeshGUID = 0uL, int imageIndex = 0)
	{
		ItemThumbnailRequest itemThumbnailRequest = CreateRequest();
		itemThumbnailRequest.ItemCatalogGUID = itemCatalogGUID;
		itemThumbnailRequest.Colors = colors;
		itemThumbnailRequest.OnThumbnailCreatedIndex += onThumbnailCreatedIndex;
		itemThumbnailRequest.AlternateMeshIndex = alternateMeshIndex;
		itemThumbnailRequest.AlternateMeshGUID = alternateMeshGUID;
		itemThumbnailRequest.ImageIndex = imageIndex;
		return itemThumbnailRequest;
	}

	public ItemThumbnailRequest CreateRequest(ulong itemCatalogGUID, ItemThumbnailRequest.ThumbnailCreated onThumbnailCreated = null, Color[] colors = null, int sizeVariantIndex = 0, bool writeFile = true)
	{
		ulong objectGUID = itemCatalogGUID + (ulong)sizeVariantIndex;
		ItemThumbnailRequest itemThumbnailRequest = CreateRequest(objectGUID, removePending: true);
		itemThumbnailRequest.ItemCatalogGUID = itemCatalogGUID;
		itemThumbnailRequest.Colors = colors;
		itemThumbnailRequest.OnThumbnailCreated += onThumbnailCreated;
		itemThumbnailRequest.SizeVariants = ItemManager.Instance.GetSizeVariants(Settings.Get<Items>().GetItemByGUID(itemCatalogGUID));
		itemThumbnailRequest.SizeVariantIndex = sizeVariantIndex;
		itemThumbnailRequest.WriteThumbnailFile = writeFile;
		return itemThumbnailRequest;
	}

	public ItemThumbnailRequest CreateRequest(ulong itemCatalogGUID, ulong skinGUID, ItemThumbnailRequest.SkinnedThumbnailCreated onSkinnedThumbnailCreated = null, bool writeFile = true)
	{
		ItemThumbnailRequest itemThumbnailRequest = CreateRequest(itemCatalogGUID + skinGUID, removePending: true);
		itemThumbnailRequest.ItemCatalogGUID = itemCatalogGUID;
		itemThumbnailRequest.SkinGUID = skinGUID;
		itemThumbnailRequest.OnSkinnedThumbnailCreated += onSkinnedThumbnailCreated;
		itemThumbnailRequest.WriteThumbnailFile = writeFile;
		return itemThumbnailRequest;
	}

	protected override void UpdateRequest(ItemThumbnailRequest request)
	{
		if (request.IsCancelled)
		{
			DeleteItem();
			request.CurrentPhase = ItemThumbnailCreationPhase.Finalize;
		}
		else if (request.CurrentPhase == ItemThumbnailCreationPhase.SpawnItem)
		{
			ItemObjectRoot itemObjectRoot = ItemManager.Instance.SpawnItemForThumbnail(request.ItemCatalogGUID);
			if (itemObjectRoot == null)
			{
				request.IsCancelled = true;
				return;
			}
			itemObjectRoot.CannotBatch = true;
			request.IsWallItem = itemObjectRoot.IsWallItem;
			request.IsCeilingItem = itemObjectRoot.IsCeilingItem;
			request.ItemHasCutouts = itemObjectRoot.GetComponentInChildren<ItemCutoutObject>() != null;
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(request.ItemCatalogGUID);
			Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(itemByGUID.DefaultSwatch);
			if (request.Colors != null)
			{
				itemObjectRoot.Colors = request.Colors;
			}
			else if (itemByGUID.DefaultSwatch != 0L && swatchByGUID != null)
			{
				itemObjectRoot.Colors = swatchByGUID.GetColors();
			}
			else if (itemByGUID.SwatchGroup != 0L)
			{
				itemObjectRoot.Colors = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(itemByGUID.SwatchGroup).GetColors();
			}
			else
			{
				itemObjectRoot.Colors = SwatchManager.Instance.GetNullColors();
			}
			GameObject gameObject = itemObjectRoot.gameObject;
			AssetPrefabUtils.FinishItemCreation(gameObject, request.ItemCatalogGUID);
			foreach (ulong key in itemObjectRoot.StateValues.Keys)
			{
				ItemManager.Instance.DirtyStates.AddUnique((itemObjectRoot, key, ItemStateEvent.OnEnter, 0f, true, true));
			}
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			ItemCubeTransform cubeTransform = itemObjectRoot.CubeTransform;
			if (request.SizeVariants != null && request.SizeVariantIndex < request.SizeVariants.Length)
			{
				cubeTransform.Size = ItemManager.Instance.GetBoundedSizeVariant(itemObjectRoot, request.SizeVariants[request.SizeVariantIndex]);
				foreach (ItemCubeTransform child in itemObjectRoot.GetChildren<ItemCubeTransform>())
				{
					ItemManager.Instance.DirtyCubeTransforms.AddUnique(child);
					ItemManager.Instance.DirtySizes.AddUnique(child);
				}
			}
			ItemManager.Instance.ItemForThumbnail = gameObject;
			ItemManager.Instance.ItemForThumbnail.transform.localPosition = Vector3.zero;
			if (request.AlternateMeshIndex != -1)
			{
				CatalogueItemMeshPart[] meshParts = Settings.Get<Items>().GetItemByGUID(request.ItemCatalogGUID).MeshParts;
				foreach (ItemMeshReference child2 in itemObjectRoot.GetChildren<ItemMeshReference>())
				{
					child2.LayerOffset = 0;
					if (child2.MeshIndex == request.AlternateMeshIndex)
					{
						itemObjectRoot.MeshReferences[child2.Item.GUID].AssetMesh = request.AlternateMeshGUID;
						ItemManager.Instance.DirtyMeshes.AddUnique(child2);
						ItemManager.Instance.DirtyMaterials.AddUnique(child2);
						ItemManager.Instance.DirtySizes.AddUnique(child2.Item.CubeTransform);
						continue;
					}
					CatalogueItemMeshPart[] array = meshParts;
					foreach (CatalogueItemMeshPart catalogueItemMeshPart in array)
					{
						if (catalogueItemMeshPart.UsesIndexOfAnotherMeshGroup && catalogueItemMeshPart.IndexOfAnotherMeshGroup == request.AlternateMeshIndex && catalogueItemMeshPart.MeshReferenceIndex == child2.MeshIndex)
						{
							itemObjectRoot.MeshReferences[child2.Item.GUID].AssetMesh = catalogueItemMeshPart.GetAlternateMeshes()[request.ImageIndex].MeshGUID;
							ItemManager.Instance.DirtyMeshes.AddUnique(child2);
							ItemManager.Instance.DirtyMaterials.AddUnique(child2);
							ItemManager.Instance.DirtySizes.AddUnique(child2.Item.CubeTransform);
						}
					}
				}
			}
			Bounds itemBounds = new Bounds(gameObject.transform.position, cubeTransform.FinalSize.Equals(Vector3.zero) ? new Vector3(1f, 1f, 1f) : cubeTransform.FinalSize);
			request.ItemBounds = itemBounds;
			if (request.SkinGUID != 0L)
			{
				request.CurrentPhase = ItemThumbnailCreationPhase.SetupSkin;
			}
			else
			{
				request.CurrentPhase = ItemThumbnailCreationPhase.MoveItem;
			}
		}
		else if (request.CurrentPhase == ItemThumbnailCreationPhase.SetupSkin)
		{
			ItemManager.Instance.ItemForThumbnail.GetComponent<ItemObjectRoot>().SetupSkin(request.SkinGUID);
			request.CurrentPhase = ItemThumbnailCreationPhase.MoveItem;
		}
		else if (request.CurrentPhase == ItemThumbnailCreationPhase.MoveItem)
		{
			request.CurrentPhase = ItemThumbnailCreationPhase.CaptureThumbnailScreenshot;
		}
		else if (request.CurrentPhase == ItemThumbnailCreationPhase.CaptureThumbnailScreenshot)
		{
			if (!request.IsCancelled)
			{
				LightManager.Instance.ToggleSkybox(isOn: false);
				ItemManager.Instance.ItemForThumbnail.SetLayerRecursively(UnityLayersManager.Instance.GameObjects.ThumbnailGeneration);
				PostProcessingManager.Instance.AddFilter(Settings.Get<PostProcessingPresets>().ThumbnailPostProcessing, isOnlyFilter: true);
				DirectionalLight.enabled = true;
				CaptureItemThumbnail(request);
				PostProcessingManager.Instance.AddFilter(Settings.Get<Accessibility>().DefaultPostProcessingPreset, isOnlyFilter: true);
				DirectionalLight.enabled = false;
				request.CurrentPhase = ItemThumbnailCreationPhase.DestroyItem;
				LightManager.Instance.ToggleSkybox(isOn: true);
			}
		}
		else if (request.CurrentPhase == ItemThumbnailCreationPhase.DestroyItem)
		{
			DeleteItem();
			request.CurrentPhase = ItemThumbnailCreationPhase.Finalize;
		}
		else
		{
			_ = request.CurrentPhase;
			_ = 5;
		}
	}

	private void DeleteItem()
	{
		if (!(ItemManager.Instance.ItemForThumbnail == null))
		{
			ItemManager.Instance.RemoveItem(ItemManager.Instance.ItemForThumbnail.GetComponent<ItemObjectRoot>());
			Object.Destroy(ItemManager.Instance.ItemForThumbnail);
			ItemManager.Instance.ItemForThumbnail = null;
		}
	}

	private void CaptureItemThumbnail(ItemThumbnailRequest request)
	{
		BuildModeThumbnails buildModeThumbnails = Settings.Get<BuildModeThumbnails>();
		ItemThumbnailCameraSettings itemThumbnailCameraSettings = ((request.SkinGUID == 0L) ? buildModeThumbnails.DefaultItemThumbnailSettings : buildModeThumbnails.SkinItemThumbnailSettings);
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(request.ItemCatalogGUID);
		if (itemByGUID != null && buildModeThumbnails.OverrideItemThumbnailSettings != null && itemByGUID.Tag != null)
		{
			UlongAndGuid[] array = itemByGUID.Tag;
			foreach (UlongAndGuid ulongAndGuid in array)
			{
				ItemThumbnailOverrideCameraSettings[] overrideItemThumbnailSettings = buildModeThumbnails.OverrideItemThumbnailSettings;
				foreach (ItemThumbnailOverrideCameraSettings itemThumbnailOverrideCameraSettings in overrideItemThumbnailSettings)
				{
					UlongAndGuid[] overrideTags = itemThumbnailOverrideCameraSettings.OverrideTags;
					for (int k = 0; k < overrideTags.Length; k++)
					{
						if (overrideTags[k] == ulongAndGuid)
						{
							itemThumbnailCameraSettings = itemThumbnailOverrideCameraSettings.CameraSettings;
						}
					}
				}
			}
		}
		DirectionalLight.transform.localEulerAngles = itemThumbnailCameraSettings.DirectionalLightAngle;
		DirectionalLight.color = buildModeThumbnails.DirectionalLightColor;
		DirectionalLight.intensity = itemThumbnailCameraSettings.DirectionalLightIntensity;
		ThumbnailCamera.orthographic = true;
		float magnitude = request.ItemBounds.extents.magnitude;
		ThumbnailCamera.orthographicSize = magnitude + itemThumbnailCameraSettings.CameraOrthographicSizeOffset;
		ThumbnailCamera.transform.localPosition = itemThumbnailCameraSettings.CameraPosition;
		float num = ((request.IsWallItem || request.ItemHasCutouts) ? (0f - request.ItemBounds.size.y / 2f) : (request.IsCeilingItem ? (0f - request.ItemBounds.size.y) : 0f));
		Vector3 vector = new Vector3(0f, request.ItemBounds.extents.y + itemThumbnailCameraSettings.CameraOrthographicSizeOffset * ItemManager.Instance.ItemForThumbnail.GetComponent<ItemCubeTransform>().Pivot.y + num, 0f) + itemThumbnailCameraSettings.LookAtOffset;
		ThumbnailCamera.transform.LookAt(ItemManager.Instance.ItemForThumbnail.transform.position + vector);
		int width = ((request.SkinGUID == 0L) ? buildModeThumbnails.ThumbnailWidth : buildModeThumbnails.SkinThumbnailWidth);
		int thumbnailHeight = buildModeThumbnails.ThumbnailHeight;
		UniversalAdditionalCameraData component = ThumbnailCamera.GetComponent<UniversalAdditionalCameraData>();
		RenderTexture renderTexture = (RenderTexture.active = RenderTexture.GetTemporary(width, thumbnailHeight, 24, RenderTextureFormat.ARGB32));
		ThumbnailCamera.targetTexture = renderTexture;
		component.renderPostProcessing = false;
		ThumbnailCamera.Render();
		Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, mipChain: false);
		texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		texture2D.Apply();
		component.renderPostProcessing = true;
		ThumbnailCamera.Render();
		Texture2D texture2D2 = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, mipChain: false);
		texture2D2.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		texture2D2.Apply();
		Color[] pixels = texture2D.GetPixels();
		Color[] pixels2 = texture2D2.GetPixels();
		for (int l = 0; l < pixels.Length; l++)
		{
			pixels2[l].a = pixels[l].a;
		}
		texture2D2.SetPixels(pixels2);
		texture2D2.Apply();
		RenderTexture.ReleaseTemporary(renderTexture);
		request.ThumbnailTexture = texture2D2;
		if (request.AlternateMeshGUID == 0L && request.WriteThumbnailFile)
		{
			if (request.SkinGUID == 0L)
			{
				ThumbnailManager.Instance.SavePNG(request.ThumbnailTexture, ThumbnailManager.GetFilePath(request.ItemCatalogGUID), "_GeneratedThumbnails/Items/");
			}
			else
			{
				ThumbnailManager.Instance.SavePNG(request.ThumbnailTexture, ThumbnailManager.GetFilePath(request.SkinGUID), "_GeneratedThumbnails/Skins/");
			}
		}
		request.OnThumbnailCreatedCallback();
	}

	protected override bool IsCompleted(ItemThumbnailRequest request)
	{
		return request.CurrentPhase == ItemThumbnailCreationPhase.Finalize;
	}
}
