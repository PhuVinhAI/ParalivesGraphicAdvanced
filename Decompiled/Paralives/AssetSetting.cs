using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

public class AssetSetting : AssetData
{
	public const string SettingFileExtension = "setting";

	private List<ManifestItem> _allRootItems;

	public override AssetType AssetType => AssetType.Setting;

	public ManifestItem RootManifestItem => AllRootItems[0];

	public bool IsSettingType { get; set; }

	public Type SettingType { get; set; }

	public List<ManifestItem> AllRootItems
	{
		get
		{
			if (!base.IsLoaded)
			{
				base.IsLoaded = true;
				ReadSettingManifestFile();
				AssetUpdaterService.Instance.UpdateAssetSettingManifest(this);
			}
			return _allRootItems;
		}
	}

	public AssetSetting(string filePath)
	{
		base.FilePath = filePath;
		if (new FileInfo(base.FilePath).Length > 0)
		{
			ManifestItem manifestItem = new ManifestItem(File.ReadLines(base.FilePath).First());
			IsSettingType = manifestItem.Operation == ManifestOperation.Object;
			if (IsSettingType)
			{
				SettingType = Type.GetType(manifestItem.FieldName);
			}
		}
	}

	public override void TriggerLoadProcess()
	{
		base.TriggerLoadProcess();
		_ = AllRootItems;
	}

	public void ReadSettingManifestFile()
	{
		int num = 0;
		ManifestItem manifestItem = null;
		ManifestItem manifestItem2 = null;
		List<ManifestItem> list = new List<ManifestItem>();
		_allRootItems = new List<ManifestItem>();
		foreach (string item in File.ReadLines(base.FilePath))
		{
			if (item.Length == 0)
			{
				continue;
			}
			ManifestItem manifestItem3 = new ManifestItem(item);
			if (manifestItem3.Indendation == 0)
			{
				_allRootItems.Add(manifestItem3);
			}
			if (num == 0)
			{
				manifestItem = RootManifestItem;
			}
			if (manifestItem2 != null)
			{
				if (manifestItem3.Indendation > manifestItem2.Indendation)
				{
					manifestItem = manifestItem2;
					manifestItem.Children.Add(manifestItem3);
					manifestItem3.Parent = manifestItem;
				}
				else if (manifestItem3.Indendation == manifestItem2.Indendation)
				{
					manifestItem.Children.Add(manifestItem3);
					manifestItem3.Parent = manifestItem;
				}
				else if (manifestItem3.Indendation < manifestItem2.Indendation)
				{
					manifestItem = null;
					for (int num2 = list.Count - 1; num2 >= 0; num2--)
					{
						ManifestItem manifestItem4 = list[num2];
						if (manifestItem4.Indendation == manifestItem3.Indendation - 1)
						{
							manifestItem = manifestItem4;
							break;
						}
					}
					if (manifestItem != null)
					{
						manifestItem.Children.Add(manifestItem3);
						manifestItem3.Parent = manifestItem;
					}
					else
					{
						manifestItem = manifestItem3;
					}
				}
			}
			manifestItem2 = manifestItem3;
			list.Add(manifestItem3);
			num++;
		}
	}

	public override void TriggerSave()
	{
		base.TriggerSave();
		WriteSettingFile();
	}

	public void WriteSettingFile()
	{
		StringBuilder stringBuilder = new StringBuilder();
		WriteSettingFileRecursive(RootManifestItem, stringBuilder, 0);
		using StreamWriter streamWriter = new StreamWriter(base.FilePath);
		streamWriter.Write(stringBuilder.ToString());
	}

	private void WriteSettingFileRecursive(ManifestItem currentItem, StringBuilder sb, int currentHierarchyDepth)
	{
		currentItem.AddToStringBuilder(sb, currentHierarchyDepth);
		if (currentItem != null)
		{
			for (int i = 0; i < currentItem.Children.Count; i++)
			{
				WriteSettingFileRecursive(currentItem.Children[i], sb, currentHierarchyDepth + 1);
			}
		}
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (IsSettingType)
		{
			textWriter.WriteLine("IsSettingType:{0}", IsSettingType.ToString());
		}
		if (SettingType != null)
		{
			textWriter.WriteLine("SettingType:{0}", SettingType.ToString());
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		switch (key)
		{
		case "IsSettingType":
			IsSettingType = bool.Parse(value.Trim());
			break;
		case "SettingType":
			SettingType = Type.GetType(value.Trim());
			break;
		}
	}
}
