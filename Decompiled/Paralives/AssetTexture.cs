using System.IO;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class AssetTexture : AssetData
{
	protected Texture2D _texture;

	protected Sprite _sprite;

	[VisibleInInspector]
	public bool IsClampTextureWrapMode;

	[VisibleInInspector]
	public bool IsCursor;

	[VisibleInInspector]
	public bool IsLinear;

	[VisibleInInspector]
	public bool HasVariantMap;

	[VisibleInInspector]
	public bool HasHueshiftMap;

	[VisibleInInspector]
	public bool IsCropped;

	[VisibleInInspector]
	public GenerateTextureQualityTypes GenerateTextureQualities;

	[VisibleInInspector]
	public bool GenerateMipMaps;

	[VisibleInInspector]
	public bool NeverGenerateMipMaps;

	[VisibleInInspector]
	public bool IsPointFilter;

	public int CropMinX;

	public int CropMinY;

	public int CropMaxX;

	public int CropMaxY;

	public int OriginalWidth;

	public int OriginalHeight;

	public override AssetType AssetType => AssetType.Texture;

	public override bool IsReimportable => true;

	public Texture2D Texture
	{
		get
		{
			if (!base.IsLoaded)
			{
				if (GenerateTextureQualities != GenerateTextureQualityTypes.No)
				{
					ulong textureQualityGUID = ((GenerateTextureQualities == GenerateTextureQualityTypes.YesWithCharacterSettings) ? Settings.Get<Video>().CharacterTextureQuality : Settings.Get<Video>().EnvironmentTextureQuality);
					TextureQuality textureQualityByGUID = Settings.Get<Performance>().GetTextureQualityByGUID(textureQualityGUID);
					if (textureQualityByGUID == null || textureQualityByGUID.TextureSizeRatio == 1f)
					{
						if (IsCropped)
						{
							_texture = LoadPNG(base.ImportFilePath, IsClampTextureWrapMode, IsCursor, IsLinear);
						}
						else
						{
							_texture = LoadPNG(base.FilePath, IsClampTextureWrapMode, IsCursor, IsLinear);
						}
					}
					else
					{
						string text = base.ImportFilePath.ReplaceLast(".import", "." + textureQualityByGUID.TextureSizeRatio.ToString().Split('.')[1] + ".import");
						if (!File.Exists(text))
						{
							Debug.LogWarning("Texture " + text + " with GenerateTextureQualities at True didn't have it's resized version generated. Reimporting...");
							text = ((!IsCropped) ? base.FilePath : base.ImportFilePath);
						}
						_texture = LoadPNG(text, IsClampTextureWrapMode, IsCursor, IsLinear);
					}
				}
				else if (IsCropped)
				{
					_texture = LoadPNG(base.ImportFilePath, IsClampTextureWrapMode, IsCursor, IsLinear);
				}
				else if (base.IsAddressableAsset)
				{
					_texture = Addressables.LoadAssetAsync<Texture2D>(base.FileNameNoExtension).WaitForCompletion();
				}
				else
				{
					_texture = LoadPNG(base.FilePath, IsClampTextureWrapMode, IsCursor, IsLinear);
				}
				base.IsLoaded = true;
			}
			return _texture;
		}
	}

	public Sprite Sprite
	{
		get
		{
			if (Texture == null)
			{
				Debug.LogError("Texture is null for asset " + base.FilePath);
				return null;
			}
			if (_sprite == null)
			{
				_sprite = Sprite.Create(Texture, new Rect(0f, 0f, Texture.width, Texture.height), new Vector2(0.5f, 0.5f), 100f);
			}
			return _sprite;
		}
	}

	public override bool IsReimportNeeded()
	{
		if (!IsCropped || File.Exists(base.ImportFilePath))
		{
			return DidSourceFileChange();
		}
		return true;
	}

	public override void Reimport()
	{
		Unload();
		Texture2D texture2D = null;
		Texture2D texture2D2 = LoadPNG(base.FilePath, IsClampTextureWrapMode, IsCursor, IsLinear);
		if (IsCropped)
		{
			(Texture2D, int2, int2) tuple = CropTexture(texture2D2);
			texture2D = tuple.Item1;
			int2 item = tuple.Item2;
			int2 item2 = tuple.Item3;
			CropMinX = item.x;
			CropMinY = item.y;
			CropMaxX = item2.x;
			CropMaxY = item2.y;
			OriginalWidth = texture2D2.width;
			OriginalHeight = texture2D2.height;
			if (texture2D.width == 0 || texture2D.height == 0)
			{
				Debug.LogError("Texture " + base.FilePath + " has a width of " + texture2D.width + " and a height of " + texture2D.height + " when cropped.");
			}
		}
		if (GenerateTextureQualities != GenerateTextureQualityTypes.No)
		{
			if (texture2D == null)
			{
				texture2D = texture2D2;
			}
			TextureQuality[] textureQualities = Settings.Get<Performance>().TextureQualities;
			foreach (TextureQuality textureQuality in textureQualities)
			{
				if (textureQuality.TextureSizeRatio != 1f)
				{
					Texture2D texture2D3 = Texture2DExtensions.Scale(texture2D, textureQuality.TextureSizeRatio, textureQuality.TextureSizeRatio);
					File.WriteAllBytes(base.ImportFilePath.ReplaceLast(".import", "." + textureQuality.TextureSizeRatio.ToString().Split('.')[1] + ".import"), texture2D3.EncodeToPNG());
					Object.Destroy(texture2D3);
				}
				else if (IsCropped)
				{
					File.WriteAllBytes(base.ImportFilePath, texture2D.EncodeToPNG());
				}
			}
		}
		if (base.FileNameNoExtension.CustomEndsWith("Master"))
		{
			IsLinear = true;
			HasHueshiftMap = true;
			HasVariantMap = true;
		}
		else if (base.FileNameNoExtension.CustomStartsWith("Human"))
		{
			IsLinear = true;
		}
		else if (base.FileNameNoExtension.CustomEndsWith("GrayMask") || base.FileNameNoExtension.CustomEndsWith("Smoothness") || base.FileNameNoExtension.CustomEndsWith("NormalOcclusion"))
		{
			IsLinear = true;
		}
		else if (base.FileNameNoExtension.CustomEndsWith("ColorZone"))
		{
			IsPointFilter = true;
		}
		Object.Destroy(texture2D2);
		ReimportCompleted();
	}

	protected Texture2D LoadPNG(string filePath, bool isClampWrapMode = false, bool isCursor = false, bool isLinear = false)
	{
		Texture2D texture2D = null;
		if (File.Exists(filePath))
		{
			byte[] data = File.ReadAllBytes(filePath);
			texture2D = new Texture2D(2, 2, TextureFormat.ARGB32, GenerateMipMaps && !NeverGenerateMipMaps, isLinear);
			if (isClampWrapMode)
			{
				texture2D.wrapMode = TextureWrapMode.Clamp;
			}
			else
			{
				texture2D.wrapMode = TextureWrapMode.Repeat;
			}
			texture2D.LoadImage(data);
			if (isCursor)
			{
				Texture2D texture2D2 = new Texture2D(texture2D.width, texture2D.height, TextureFormat.RGBA32, isLinear);
				texture2D2.SetPixels(texture2D.GetPixels());
				texture2D2.Apply();
				texture2D = texture2D2;
			}
			if (IsPointFilter)
			{
				texture2D.filterMode = FilterMode.Point;
			}
		}
		return texture2D;
	}

	public override void TriggerLoadProcess()
	{
		_ = Texture;
	}

	public override void Unload()
	{
		base.Unload();
		if (_texture != null)
		{
			Object.Destroy(_texture);
			_texture = null;
		}
		if (_sprite != null)
		{
			Object.Destroy(_sprite);
			_sprite = null;
		}
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (IsClampTextureWrapMode)
		{
			textWriter.WriteLine("Clamp:{0}", IsClampTextureWrapMode.ToString());
		}
		if (IsCursor)
		{
			textWriter.WriteLine("IsCursor:{0}", IsCursor.ToString());
		}
		if (IsLinear)
		{
			textWriter.WriteLine("IsLinear:{0}", IsLinear.ToString());
		}
		if (HasVariantMap)
		{
			textWriter.WriteLine("HasVariantMap:{0}", HasVariantMap.ToString());
		}
		if (HasHueshiftMap)
		{
			textWriter.WriteLine("HasHueshiftMap:{0}", HasHueshiftMap.ToString());
		}
		if (IsCropped)
		{
			textWriter.WriteLine("IsCropped:{0}", IsCropped.ToString());
		}
		if (CropMaxX != 0)
		{
			textWriter.WriteLine("CropMaxX:{0}", CropMaxX.ToString());
		}
		if (CropMaxY != 0)
		{
			textWriter.WriteLine("CropMaxY:{0}", CropMaxY.ToString());
		}
		if (CropMinX != 0)
		{
			textWriter.WriteLine("CropMinX:{0}", CropMinX.ToString());
		}
		if (CropMinY != 0)
		{
			textWriter.WriteLine("CropMinY:{0}", CropMinY.ToString());
		}
		if (OriginalHeight != 0)
		{
			textWriter.WriteLine("OriginalHeight:{0}", OriginalHeight.ToString());
		}
		if (OriginalWidth != 0)
		{
			textWriter.WriteLine("OriginalWidth:{0}", OriginalWidth.ToString());
		}
		if (GenerateTextureQualities != GenerateTextureQualityTypes.No)
		{
			textWriter.WriteLine("GenerateTextureQualities:{0}", GenerateTextureQualities.ToString());
		}
		if (NeverGenerateMipMaps)
		{
			textWriter.WriteLine("NeverGenerateMipMaps:{0}", NeverGenerateMipMaps.ToString());
		}
		if (GenerateMipMaps)
		{
			textWriter.WriteLine("GenerateMipMaps:{0}", GenerateMipMaps.ToString());
		}
		if (IsPointFilter)
		{
			textWriter.WriteLine("IsPointFilter:{0}", IsPointFilter.ToString());
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		if (key == "Clamp")
		{
			IsClampTextureWrapMode = bool.Parse(value.Trim());
		}
		if (key == "IsCursor")
		{
			IsCursor = bool.Parse(value.Trim());
		}
		if (key == "IsLinear")
		{
			IsLinear = bool.Parse(value.Trim());
		}
		if (key == "HasVariantMap")
		{
			HasVariantMap = bool.Parse(value.Trim());
		}
		if (key == "HasHueshiftMap")
		{
			HasHueshiftMap = bool.Parse(value.Trim());
		}
		if (key == "IsCropped")
		{
			IsCropped = bool.Parse(value.Trim());
		}
		if (key == "CropMinX")
		{
			CropMinX = int.Parse(value.Trim());
		}
		if (key == "CropMinY")
		{
			CropMinY = int.Parse(value.Trim());
		}
		if (key == "CropMaxX")
		{
			CropMaxX = int.Parse(value.Trim());
		}
		if (key == "CropMaxY")
		{
			CropMaxY = int.Parse(value.Trim());
		}
		if (key == "OriginalWidth")
		{
			OriginalWidth = int.Parse(value.Trim());
		}
		if (key == "OriginalHeight")
		{
			OriginalHeight = int.Parse(value.Trim());
		}
		if (key == "GenerateTextureQualities")
		{
			if (!EnumService.TryParse<GenerateTextureQualityTypes>(value.Trim(), out var result))
			{
				GenerateTextureQualities = GenerateTextureQualityTypes.No;
			}
			else
			{
				GenerateTextureQualities = result;
			}
		}
		if (key == "NeverGenerateMipMaps")
		{
			NeverGenerateMipMaps = bool.Parse(value.Trim());
		}
		if (key == "GenerateMipMaps")
		{
			GenerateMipMaps = bool.Parse(value.Trim());
		}
		if (key == "IsPointFilter")
		{
			IsPointFilter = bool.Parse(value.Trim());
		}
	}

	public (Texture2D, int2, int2) CropTexture(Texture2D texture)
	{
		int2 item = new int2(0, 0);
		int2 item2 = new int2(texture.width, texture.height);
		Color[] pixels = texture.GetPixels();
		for (int i = 0; i < pixels.Length; i++)
		{
			int num = i % texture.width;
			int num2 = Mathf.FloorToInt(i / texture.width);
			if (pixels[i].a != 0f)
			{
				if (num < item2.x)
				{
					item2.x = num;
				}
				if (num2 < item2.y)
				{
					item2.y = num2;
				}
				if (num > item.x)
				{
					item.x = num;
				}
				if (num2 > item.y)
				{
					item.y = num2;
				}
			}
		}
		item.x++;
		item.y++;
		int num3 = item.x - item2.x;
		int num4 = item.y - item2.y;
		int num5 = 0;
		int num6 = 0;
		for (int num7 = 2; num7 <= 1024; num7 *= 2)
		{
			if (num5 == 0 && num3 <= num7)
			{
				num5 = num7;
			}
		}
		for (int num8 = 2; num8 <= 2048; num8 *= 2)
		{
			if (num6 == 0 && num4 <= num8)
			{
				num6 = num8;
			}
		}
		Color[] pixels2 = texture.GetPixels(item2.x, item2.y, item.x - item2.x, item.y - item2.y);
		Texture2D texture2D = new Texture2D(num5, num6, TextureFormat.ARGB32, mipChain: false);
		for (int j = 0; j < num5; j++)
		{
			for (int k = 0; k < num6; k++)
			{
				if (j < num3 && k < num4)
				{
					texture2D.SetPixel(j, k, pixels2[j + k * num3]);
				}
				else
				{
					texture2D.SetPixel(j, k, Color.clear);
				}
			}
		}
		item.x += num5 - num3;
		item.y += num6 - num4;
		texture2D.Apply();
		if (num5 == 0)
		{
			Debug.Log("realWidth is 0");
		}
		return (texture2D, item2, item);
	}
}
