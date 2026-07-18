using System.IO;

public class AssetTown : AssetPackage
{
	public const string TownFileExtension = "town";

	public override AssetType AssetType => AssetType.Town;

	public override bool LoadAtStart => true;

	public string Name { get; set; }

	public ulong TownLotGUID { get; set; }

	public bool IsUsingProxyPremadeLot { get; set; }

	public ulong ProxyPremadeLotGUID { get; set; }

	public AssetTerrain Terrain => AssetManager.Instance.GetAssetOfTypeInPackage<AssetTerrain>(GUID);

	public AssetLotPerimeters LotPerimeters => AssetManager.Instance.GetAssetOfTypeInPackage<AssetLotPerimeters>(GUID);

	public AssetRoads Roads => AssetManager.Instance.GetAssetOfTypeInPackage<AssetRoads>(GUID);

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (Name != null)
		{
			textWriter.WriteLine("Name:{0}", Name);
		}
		if (TownLotGUID != 0L)
		{
			textWriter.WriteLine("TownLotGUID:{0}", TownLotGUID);
		}
		if (IsUsingProxyPremadeLot)
		{
			textWriter.WriteLine("IsUsingProxyPremadeLot:{0}", IsUsingProxyPremadeLot);
		}
		if (ProxyPremadeLotGUID != 0L)
		{
			textWriter.WriteLine("ProxyPremadeLotGUID:{0}", ProxyPremadeLotGUID);
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		switch (key)
		{
		case "Name":
			Name = value.Trim();
			break;
		case "TownLotGUID":
			TownLotGUID = ulong.Parse(value.Trim());
			break;
		case "IsUsingProxyPremadeLot":
			IsUsingProxyPremadeLot = bool.Parse(value.Trim());
			break;
		case "ProxyPremadeLotGUID":
			ProxyPremadeLotGUID = ulong.Parse(value.Trim());
			break;
		}
	}
}
