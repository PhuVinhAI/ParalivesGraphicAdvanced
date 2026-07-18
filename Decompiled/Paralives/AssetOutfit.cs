using System.IO;

public class AssetOutfit : AssetJSONBase<AssetOutfitData>
{
	public const string OutfitFileExtension = "outfit";

	public string OutfitName;

	public int SellPrice = 50;

	public override AssetType AssetType => AssetType.Outfit;

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (OutfitName != null)
		{
			textWriter.WriteLine("OutfitName:" + OutfitName);
		}
		if (SellPrice != 0)
		{
			textWriter.WriteLine("SellPrice:" + SellPrice);
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		switch (key)
		{
		case "OutfitName":
			OutfitName = value.Trim();
			break;
		case "SellPrice":
			SellPrice = int.Parse(value.Trim());
			break;
		}
	}
}
