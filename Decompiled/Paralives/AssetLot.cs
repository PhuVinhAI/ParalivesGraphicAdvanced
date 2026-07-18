using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Setting;
using UnityEngine;

public class AssetLot : AssetJSONBase<AssetLotData>, IWorkshopAsset
{
	public const string LotFileExtension = "lot";

	private string _previewPath = "";

	public Dictionary<int, ZoneWallPlatformObject> LoadedPlatforms = new Dictionary<int, ZoneWallPlatformObject>();

	public Dictionary<int, SegmentWallSectionObject> LoadedWallSections = new Dictionary<int, SegmentWallSectionObject>();

	public Dictionary<int, SegmentObject> LoadedWalls = new Dictionary<int, SegmentObject>();

	public Dictionary<int, ItemObjectRoot> LoadedItems = new Dictionary<int, ItemObjectRoot>();

	public Dictionary<ItemObjectRoot, AssetLotDataItemPlacement> PlacementItemDatas = new Dictionary<ItemObjectRoot, AssetLotDataItemPlacement>();

	public Dictionary<ItemObjectRoot, List<int>> AttachementItemDatas = new Dictionary<ItemObjectRoot, List<int>>();

	public List<AssetLotDataItem> UnloadedItems = new List<AssetLotDataItem>();

	public override AssetType AssetType => AssetType.Lot;

	public override bool LoadAtStart => true;

	public AssetLotGridData TempGridData { get; set; } = new AssetLotGridData();

	public List<ItemObjectRoot> LotItems { get; set; } = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> ItemsWithUsageLevel { get; set; } = new List<ItemObjectRoot>();

	public List<ItemObjectPlacementSlot> ItemPlacementSlots { get; set; } = new List<ItemObjectPlacementSlot>();

	public List<ItemObjectChairSlot> ItemChairSlots { get; set; } = new List<ItemObjectChairSlot>();

	public Dictionary<ulong, List<ItemObjectRoot>> ItemsByTag { get; set; } = new Dictionary<ulong, List<ItemObjectRoot>>();

	public Dictionary<int, List<ParticleEffectInstance>> ItemInstanceOnFire { get; set; } = new Dictionary<int, List<ParticleEffectInstance>>();

	public Dictionary<ulong, int> ItemsByCatalogueGUID { get; set; } = new Dictionary<ulong, int>();

	public bool IsPremadeLot { get; set; }

	public string PremadeLotName { get; set; }

	public ulong PremadeLoadedGUID { get; set; }

	public bool MultiplePremadesLoaded { get; set; }

	public bool IsProxyLot { get; set; }

	public bool ForceImpostor { get; set; }

	public bool IsTownProxyLot { get; set; }

	public Vector3 OverridePosition { get; set; }

	public long LastUploadTime { get; set; }

	public bool IsFromWorkshop { get; set; }

	public ulong PublishedFileId { get; set; }

	public string CreatorId { get; set; }

	public string WorkshopDescription { get; set; }

	public bool UserCreated { get; set; }

	public bool WorkshopOwnership { get; set; }

	public long LatestFileWriteTime { get; set; } = -1L;

	public string WorkshopTitle => PremadeLotName;

	public float ItemFireTimer { get; set; }

	public string WorkshopTag { get; set; } = "Lot";

	public string[] WorkshopUserTags { get; set; }

	public bool LoadingFromImpostor { get; set; }

	public GameObject ImpostorObject { get; set; }

	public List<ulong> ImpostorTextures { get; set; }

	public bool HasLotZone { get; set; }

	public ulong RealLotGUID { get; set; }

	public bool IsImpostorDirty { get; set; }

	public bool ReplacedByImpostor { get; set; }

	public bool SavingFromProxy { get; set; }

	public override AssetLotData Data
	{
		get
		{
			if (!base.IsLoaded)
			{
				base.IsLoaded = true;
				string text = File.ReadAllText(base.FilePath);
				if (text.Length <= 1)
				{
					_data = new AssetLotData();
				}
				else
				{
					try
					{
						_data = JsonUtility.FromJson<AssetLotData>(text);
					}
					catch (Exception)
					{
						_data = new AssetLotData();
						Debug.LogError("Corrupted Lot JSON file at path: " + base.ImportFilePath);
					}
				}
				OnJSONLoaded();
			}
			return _data;
		}
		set
		{
			_data = value;
		}
	}

	public bool ImpostorFileExists()
	{
		return File.Exists(base.ImportFilePath);
	}

	public void DeleteImpostorFile()
	{
		File.Delete(base.ImportFilePath);
	}

	protected override void OnJSONLoaded()
	{
		base.OnJSONLoaded();
		LotManager.Instance.RegisterLot(this);
	}

	public override void TriggerSave()
	{
		base.TriggerSave();
		if (SavingFromProxy)
		{
			SavingFromProxy = false;
		}
		else
		{
			if (ImpostorObject != null || _thumbnailSprite != null)
			{
				return;
			}
			LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(GUID);
			if (!(lotPerimeterZoneObjectByGUID != null) || !(lotPerimeterZoneObjectByGUID.CameraPositionForThumbnail != Vector3.zero) || !(lotPerimeterZoneObjectByGUID.CameraRotationForThumbnail != Quaternion.identity))
			{
				PremadeLotThumbnailManager.Instance.CreateRequest(GUID, delegate
				{
					SaveThumbnailTexture(PremadeLotThumbnailManager.Instance.CurrentThumbnail);
				});
			}
		}
	}

	public (bool createdByUser, bool createdByParalivesTeam, bool fromWorkshop) GetCreatedByStatus()
	{
		(bool, bool, bool) result = (false, false, false);
		if (UserCreated)
		{
			switch (SteamworksService.GetAssetWorkshopStatus(this))
			{
			case SteamworksService.ModWorkshopStatus.Local:
				result.Item1 = true;
				break;
			case SteamworksService.ModWorkshopStatus.WorkshopLocal:
			case SteamworksService.ModWorkshopStatus.WorkshopSubscribedAndOwner:
				result.Item1 = true;
				if (!base.VisibilityStatusIsInitialized)
				{
					SteamworksService.Instance.QueryLotVisibility(this);
				}
				break;
			case SteamworksService.ModWorkshopStatus.WorkshopSubscribed:
				result.Item3 = true;
				break;
			}
		}
		else
		{
			result.Item2 = true;
		}
		return result;
	}

	public override void SaveThumbnailTexture(Texture2D texture)
	{
		_thumbnailTexture = texture;
		_thumbnailSprite = null;
		if (texture != null)
		{
			File.WriteAllBytes(base.ThumbnailFilePath, texture.EncodeToPNG());
		}
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (IsPremadeLot)
		{
			textWriter.WriteLine("IsPremadeLot:{0}", IsPremadeLot.ToString(CultureInfo.InvariantCulture));
		}
		if (PremadeLotName != null)
		{
			textWriter.WriteLine("PremadeLotName:{0}", PremadeLotName);
		}
		if (PremadeLoadedGUID != 0L)
		{
			textWriter.WriteLine("PremadeLoadedGUID:{0}", PremadeLoadedGUID);
		}
		if (MultiplePremadesLoaded)
		{
			textWriter.WriteLine("MultiplePremadesLoaded:{0}", MultiplePremadesLoaded);
		}
		if (IsTownProxyLot)
		{
			textWriter.WriteLine("IsTownProxyLot:{0}", IsTownProxyLot);
		}
		textWriter.WriteLine("UserCreated:{0}", UserCreated);
		textWriter.WriteLine("LastUploadTime:{0}", LastUploadTime);
		textWriter.WriteLine("IsFromWorkshop:{0}", IsFromWorkshop);
		textWriter.WriteLine("PublishedFileId:{0}", PublishedFileId);
		textWriter.WriteLine("CreatorId:{0}", CreatorId);
		if (WorkshopUserTags != null && WorkshopUserTags.Length != 0)
		{
			string text = "";
			string[] workshopUserTags = WorkshopUserTags;
			foreach (string text2 in workshopUserTags)
			{
				text = text + text2 + ",";
			}
			text.Remove(text.Length - 1);
			textWriter.WriteLine("WorkshopUserTags:{0}", text);
		}
		textWriter.WriteLine("WorkshopDescription:{0}", WorkshopDescription);
		if (ImpostorTextures != null)
		{
			for (int j = 0; j < ImpostorTextures.Count; j++)
			{
				textWriter.WriteLine("ImpostorTexture{0}:{1}", j, ImpostorTextures[j]);
			}
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		if (key == "IsPremadeLot")
		{
			IsPremadeLot = bool.Parse(value.Trim());
		}
		if (key == "PremadeLotName")
		{
			PremadeLotName = value.Trim();
		}
		if (key == "PremadeLoadedGUID")
		{
			PremadeLoadedGUID = ulong.Parse(value.Trim());
		}
		if (key == "MultiplePremadesLoaded")
		{
			MultiplePremadesLoaded = bool.Parse(value.Trim());
		}
		if (key == "IsTownProxyLot")
		{
			IsTownProxyLot = bool.Parse(value.Trim());
		}
		if (key == "UserCreated")
		{
			UserCreated = bool.Parse(value.Trim());
		}
		if (key == "LastUploadTime")
		{
			LastUploadTime = long.Parse(value.Trim());
		}
		if (key == "IsFromWorkshop")
		{
			IsFromWorkshop = bool.Parse(value.Trim());
		}
		if (key == "PublishedFileId")
		{
			PublishedFileId = ulong.Parse(value.Trim());
		}
		if (key == "CreatorId")
		{
			CreatorId = value.Trim();
		}
		if (key == "WorkshopUserTags")
		{
			WorkshopUserTags = value.Trim().Split(',');
		}
		if (key == "WorkshopDescription")
		{
			WorkshopDescription = value.Trim();
		}
		if (key.CustomStartsWith("ImpostorTexture"))
		{
			if (ImpostorTextures == null)
			{
				ImpostorTextures = new List<ulong>();
			}
			ImpostorTextures.Add(ulong.Parse(value.Trim()));
		}
	}

	public AssetLotGridData GetGridData()
	{
		if (Data.SavedGridData.CellDimension != 0f)
		{
			return Data.SavedGridData;
		}
		if (TempGridData.CellDimension != 0f)
		{
			return TempGridData;
		}
		LotManager.Instance.GenerateTempGrid(this);
		return TempGridData;
	}

	public void LoadImpostor()
	{
		LotImpostors lotImpostors = Settings.Get<LotImpostors>();
		ImpostorObject = new GameObject("ImpostorObject" + GUID);
		ImpostorObject.layer = HybridReferences.Instance.LayerObject;
		MeshFilter meshFilter = ImpostorObject.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = ImpostorObject.AddComponent<MeshRenderer>();
		MeshCollider meshCollider = ImpostorObject.AddComponent<MeshCollider>();
		RaycastTarget raycastTarget = ImpostorObject.AddComponent<RaycastTarget>();
		ItemObjectRoot itemObjectRoot = ImpostorObject.AddComponent<ItemObjectRoot>();
		itemObjectRoot.InstanceID = InstanceIDManager.Get();
		itemObjectRoot.IsImpostorForLot = GUID;
		itemObjectRoot.CatalogueGUID = lotImpostors.CatalogueItemForImpostorLot;
		ItemManager.Instance.AllItems.Add(itemObjectRoot);
		itemObjectRoot.PathfindingImpact = PathfindingImpact.AlwaysBlock;
		raycastTarget.ColliderType = ColliderType.Object;
		raycastTarget.RaycastObject = ImpostorObject;
		Mesh item = CustomMeshFileUtils.GetMeshFromFile(base.ImportFilePath).mesh;
		int vertexCount = item.vertexCount;
		Vector2[] array = new Vector2[vertexCount];
		Vector2[] uv = item.uv2;
		for (int i = 0; i < vertexCount; i++)
		{
			int num = (int)uv[i].y;
			if (Data.ImpostorTilings.Count > num)
			{
				array[i] = Data.ImpostorTilings[num];
			}
			else
			{
				array[i] = Vector2.one * 0.5f;
			}
		}
		item.uv3 = array;
		meshFilter.mesh = item;
		meshCollider.sharedMesh = meshFilter.mesh;
		Material material = new Material(LotManager.Instance.LotImpostorMaterial);
		PathfindingManager.Instance.ClearLotSurface(GUID);
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(itemObjectRoot);
		if (ImpostorTextures != null)
		{
			for (int j = 0; j < ImpostorTextures.Count; j++)
			{
				material.SetTexture("Texture" + (j + 1), AssetManager.Instance.GetTexture(ImpostorTextures[j]));
			}
		}
		meshRenderer.material = material;
	}

	public void DestroyImpostor()
	{
		if (!(ImpostorObject == null))
		{
			UnityEngine.Object.Destroy(ImpostorObject);
			ItemObjectRoot component = ImpostorObject.GetComponent<ItemObjectRoot>();
			ItemFadingManager.Instance.ItemsFade.Remove(component.InstanceID);
			ItemManager.Instance.AllItems.Remove(component);
			LoadingFromImpostor = false;
		}
	}

	public override void Unload()
	{
		DestroyImpostor();
		base.Unload();
	}

	public bool SetNewPreviewFile(string filePath)
	{
		return ModManager.Instance.SetNewWorkshopAssetPreviewFile(this, filePath, base.ThumbnailFilePath);
	}

	public bool RefreshIfWorkshopFilesAreUpToDate()
	{
		FileInfo fileInfo = new FileInfo(base.FilePath);
		if (fileInfo == null)
		{
			Debug.LogWarning("AssetLot " + PremadeLotName + " not found at filepath " + base.FilePath);
			return false;
		}
		if (fileInfo.LastWriteTimeUtc.Ticks > LatestFileWriteTime)
		{
			LatestFileWriteTime = fileInfo.LastWriteTimeUtc.Ticks;
		}
		if (LatestFileWriteTime > LastUploadTime && LatestFileWriteTime - LastUploadTime > 50000000)
		{
			return false;
		}
		return true;
	}

	public string GetPreviewFilePath()
	{
		if (_previewPath != "")
		{
			return _previewPath;
		}
		return base.ThumbnailFilePath;
	}

	public void PreUploadFileManipulation(string workingUploadingDirectory)
	{
		try
		{
			File.Copy(base.FilePath, workingUploadingDirectory);
			File.Copy(base.MetaFilePath, workingUploadingDirectory + ".meta");
			File.Copy(base.ThumbnailFilePath, workingUploadingDirectory + ".thumbnail");
			_previewPath = workingUploadingDirectory + ".thumbnail";
			if (!File.Exists(_previewPath))
			{
				_previewPath = "";
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void PostUploadFileManipulation(string workingUploadingDirectory)
	{
		try
		{
			Directory.Delete(SteamworksService.Instance.TempUploadFolder, recursive: true);
			_previewPath = "";
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void ClearItems()
	{
		LotItems.Clear();
		ItemsWithUsageLevel.Clear();
		foreach (List<ItemObjectRoot> value in ItemsByTag.Values)
		{
			value.Clear();
		}
		ItemChairSlots.Clear();
		ItemPlacementSlots.Clear();
		ItemInstanceOnFire.Clear();
		ItemsByCatalogueGUID.Clear();
	}
}
