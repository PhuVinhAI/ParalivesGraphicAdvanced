using System.IO;
using UnityEngine;

public class AssetPrefab : AssetData
{
	public const string PrefabFileExtension = "prefab";

	private (string, string)[] _splitLines;

	public override AssetType AssetType => AssetType.Prefab;

	public ulong ModGUID { get; set; }

	public bool WasRead { get; set; }

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (ModGUID != 0L)
		{
			textWriter.WriteLine("ModGUID:{0}", ModGUID);
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		if (key != null && key == "ModGUID")
		{
			ModGUID = ulong.Parse(value.Trim());
		}
	}

	public void WritePrefabData(string data)
	{
		AssetManager.WriteAllText(base.FilePath, data);
		WasRead = false;
	}

	private (string, string)[] GetPrefabData()
	{
		if (WasRead)
		{
			return _splitLines;
		}
		string[] array = File.ReadAllLines(base.FilePath);
		_splitLines = new(string, string)[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			_splitLines[i].Item1 = array2[0];
			_splitLines[i].Item2 = ((array2.Length == 2) ? array2[1] : "");
		}
		WasRead = true;
		return _splitLines;
	}

	public GameObject Load(bool forEdition = false, bool isNestedPrefab = false, ulong catalogueGUID = 0uL)
	{
		return AssetPrefabUtils.Deserialize(GetPrefabData(), forEdition, isNestedPrefab, catalogueGUID);
	}

	public void CreateNewDefault()
	{
		WritePrefabData(AssetPrefabUtils.CreateNewDefaultAndDestroy());
	}
}
