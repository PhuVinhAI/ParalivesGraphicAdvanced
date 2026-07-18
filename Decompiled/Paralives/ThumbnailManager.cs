using System;
using System.IO;
using UnityEngine;

public class ThumbnailManager
{
	private static readonly Lazy<ThumbnailManager> lazy = new Lazy<ThumbnailManager>(() => new ThumbnailManager());

	public const string ThumbnailFileExtension = "png";

	public const string EquipmentFolder = "Equipments/";

	public const string PresetFolder = "Presets/";

	public const string ItemFolder = "Items/";

	public const string SkinFolder = "Skins/";

	public const string SurfaceFolder = "Surfaces/";

	public const string FenceFolder = "Fences/";

	public const string MoldingFolder = "Moldings/";

	public const string TerrainFolder = "Terrain/";

	public const string BaseFolder = "_GeneratedThumbnails/";

	public static ThumbnailManager Instance => lazy.Value;

	public static string BasePath => ModManager.Instance.MainModPath + "/_GeneratedThumbnails/";

	public static string GetItemThumbnailPath(ulong itemGUID)
	{
		return BasePath + "Items/" + GetFilePath(itemGUID);
	}

	public static string GetSkinThumbnailPath(ulong itemGUID)
	{
		return BasePath + "Skins/" + GetFilePath(itemGUID);
	}

	public static string GetPresetThumbnailPath(ulong presetGUID)
	{
		return BasePath + "Presets/" + GetFilePath(presetGUID);
	}

	public static string GetEquipmentThumbnailPath(ulong equipmentGUID)
	{
		return BasePath + "Equipments/" + GetFilePath(equipmentGUID);
	}

	public static string GetSurfaceThumbnailPath(ulong surfaceThumbnail)
	{
		return BasePath + "Surfaces/" + GetFilePath(surfaceThumbnail);
	}

	public static string GetFenceThumbnailPath(ulong fenceGUID)
	{
		return BasePath + "Fences/" + GetFilePath(fenceGUID);
	}

	public static string GetMoldingThumbnailPath(ulong moldingGUID)
	{
		return BasePath + "Moldings/" + GetFilePath(moldingGUID);
	}

	public static string GetTerrainPaintThumbnailPath(byte terrainPaintGUID)
	{
		return BasePath + "Terrain/" + GetFilePath(terrainPaintGUID);
	}

	public static string GetFilePath(ulong GUID)
	{
		return GUID + ".png";
	}

	public bool DeleteThumbnailAtPath(string path)
	{
		if (!File.Exists(path))
		{
			return false;
		}
		File.Delete(path);
		return true;
	}

	public Sprite GetThumbnailAtPath(string path)
	{
		Texture2D texture2D = LoadPNG(path);
		if (texture2D == null)
		{
			return null;
		}
		return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), 100f);
	}

	public bool ThumbnailExistAtPath(string path)
	{
		return File.Exists(path);
	}

	public void SavePNG(Texture2D texture, string fileName, string subFolder)
	{
		string text = ModManager.Instance.GetModFolderPath(ModManager.Instance.ModBeingEdited) + "/" + subFolder;
		string path = text + fileName;
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		File.WriteAllBytes(path, texture.EncodeToPNG());
	}

	private Texture2D LoadPNG(string filePath)
	{
		Texture2D texture2D = null;
		if (File.Exists(filePath))
		{
			byte[] data = File.ReadAllBytes(filePath);
			texture2D = new Texture2D(2, 2, TextureFormat.ARGB32, mipChain: false);
			texture2D.wrapMode = TextureWrapMode.Repeat;
			texture2D.LoadImage(data);
		}
		return texture2D;
	}
}
