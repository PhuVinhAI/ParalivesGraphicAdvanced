using System.Globalization;
using System.IO;
using UnityEngine;

public class AssetSavedGame : AssetPackage
{
	public const string SavedGameFileExtension = "saved";

	private AssetSavedGameData _data;

	private AssetSavedGameStats _assetSavedGameStats;

	public override AssetType AssetType => AssetType.SavedGame;

	public bool IsNewGameTemplate { get; set; }

	public long CreationTime { get; set; }

	public long LastSaveTime { get; set; }

	public float Playtime { get; set; }

	public bool IsTown { get; set; }

	public bool DoNotAutoSave { get; set; }

	public bool IsAutosave => base.FileName.Contains("(autosave");

	public AssetSavedGameStats AssetSavedGameStats
	{
		get
		{
			if (_assetSavedGameStats == null)
			{
				_assetSavedGameStats = AssetManager.Instance.GetAssetOfTypeInPackage<AssetSavedGameStats>(GUID);
				if (_assetSavedGameStats == null)
				{
					_assetSavedGameStats = (AssetSavedGameStats)AssetManager.Instance.CreateNewAssetFile(base.FilePath, "gamestats", GUID, "Stats", 0uL);
				}
			}
			return _assetSavedGameStats;
		}
	}

	public AssetSavedGameData Data
	{
		get
		{
			if (_data == null)
			{
				if (!File.Exists(base.ImportFilePath))
				{
					_data = new AssetSavedGameData();
					string contents = JsonUtility.ToJson(_data, prettyPrint: false);
					AssetManager.WriteAllText(base.ImportFilePath, contents);
				}
				else
				{
					string json = File.ReadAllText(base.ImportFilePath);
					_data = JsonUtility.FromJson<AssetSavedGameData>(json);
				}
			}
			return _data;
		}
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (IsNewGameTemplate)
		{
			textWriter.WriteLine("IsNewGameTemplate:{0}", IsNewGameTemplate.ToString(CultureInfo.InvariantCulture));
		}
		if (CreationTime != 0L)
		{
			textWriter.WriteLine("CreationTime:{0}", CreationTime.ToString(CultureInfo.InvariantCulture));
		}
		if (LastSaveTime != 0L)
		{
			textWriter.WriteLine("LastSaveTime:{0}", LastSaveTime.ToString(CultureInfo.InvariantCulture));
		}
		if (Playtime != 0f)
		{
			textWriter.WriteLine("Playtime:{0}", Playtime.ToString(CultureInfo.InvariantCulture));
		}
		if (IsTown)
		{
			textWriter.WriteLine("IsTown:{0}", IsTown.ToString(CultureInfo.InvariantCulture));
		}
		if (DoNotAutoSave)
		{
			textWriter.WriteLine("DoNotAutoSave:{0}", DoNotAutoSave.ToString(CultureInfo.InvariantCulture));
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		switch (key)
		{
		case "IsNewGameTemplate":
			IsNewGameTemplate = bool.Parse(value.Trim());
			break;
		case "CreationTime":
			CreationTime = long.Parse(value.Trim(), CultureInfo.InvariantCulture);
			break;
		case "LastSaveTime":
			LastSaveTime = long.Parse(value.Trim(), CultureInfo.InvariantCulture);
			break;
		case "Playtime":
			Playtime = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
			break;
		case "IsTown":
			IsTown = bool.Parse(value.Trim());
			break;
		case "DoNotAutoSave":
			DoNotAutoSave = bool.Parse(value.Trim());
			break;
		}
	}

	public override void Unload()
	{
		base.Unload();
		_assetSavedGameStats = null;
		_data = null;
	}

	public override void TriggerLoadProcess()
	{
		base.TriggerLoadProcess();
		_ = Data;
	}

	public override void TriggerSave()
	{
		base.TriggerSave();
		string contents = JsonUtility.ToJson(_data, prettyPrint: false);
		AssetManager.WriteAllText(base.ImportFilePath, contents);
	}
}
