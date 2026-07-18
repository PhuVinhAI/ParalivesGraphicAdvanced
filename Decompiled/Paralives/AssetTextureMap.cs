using System.IO;
using Unity.Mathematics;
using UnityEngine;

public class AssetTextureMap : AssetTexture
{
	public override AssetType AssetType => AssetType.TextureMap;

	public override bool IsReimportable => true;

	public int TextureMapMinX { get; set; }

	public int TextureMapMinY { get; set; }

	public int TextureMapMaxX { get; set; }

	public int TextureMapMaxY { get; set; }

	public override bool IsReimportNeeded()
	{
		if (File.Exists(base.ImportFilePath))
		{
			return DidSourceFileChange();
		}
		return true;
	}

	public override void Reimport()
	{
		(Texture2D, int2, int2) tuple = CropTexture(base.Texture);
		TextureMapMinX = tuple.Item2.x;
		TextureMapMinY = tuple.Item2.y;
		TextureMapMaxX = tuple.Item3.x;
		TextureMapMaxY = tuple.Item3.y;
		File.WriteAllBytes(base.ImportFilePath, tuple.Item1.EncodeToPNG());
		ReimportCompleted();
	}

	public Color[] GetTextureMap()
	{
		if (File.Exists(base.ImportFilePath))
		{
			return LoadPNG(base.ImportFilePath, IsClampTextureWrapMode, IsCursor, IsLinear).GetPixels();
		}
		Debug.LogError("Import file " + base.FileName + " does not exist. Asset needs reimporting.");
		return new Color[0];
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (TextureMapMinX != 0)
		{
			textWriter.WriteLine("TextureMapMinX:{0}", TextureMapMinX);
		}
		if (TextureMapMinY != 0)
		{
			textWriter.WriteLine("TextureMapMinY:{0}", TextureMapMinY);
		}
		if (TextureMapMaxX != 0)
		{
			textWriter.WriteLine("TextureMapMaxX:{0}", TextureMapMaxX);
		}
		if (TextureMapMaxY != 0)
		{
			textWriter.WriteLine("TextureMapMaxY:{0}", TextureMapMaxY);
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		switch (key)
		{
		case "TextureMapMinX":
			TextureMapMinX = int.Parse(value.Trim());
			break;
		case "TextureMapMinY":
			TextureMapMinY = int.Parse(value.Trim());
			break;
		case "TextureMapMaxX":
			TextureMapMaxX = int.Parse(value.Trim());
			break;
		case "TextureMapMaxY":
			TextureMapMaxY = int.Parse(value.Trim());
			break;
		}
	}
}
