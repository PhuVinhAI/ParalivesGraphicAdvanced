using System;
using System.Collections.Generic;
using System.Reflection;

public sealed class AssetUpdaterService
{
	private static readonly Lazy<AssetUpdaterService> lazy = new Lazy<AssetUpdaterService>(() => new AssetUpdaterService());

	private Dictionary<Type, List<(int, string, bool)>> _assetUpdaterMethods = new Dictionary<Type, List<(int, string, bool)>>();

	private Dictionary<Type, List<(int, string)>> _settingManifestAssetUpdaterMethods = new Dictionary<Type, List<(int, string)>>();

	public static AssetUpdaterService Instance => lazy.Value;

	private AssetUpdaterService()
	{
		MethodInfo[] methods = typeof(AssetUpdaters).GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (MethodInfo methodInfo in methods)
		{
			foreach (AssetUpdaterAttribute customAttribute in methodInfo.GetCustomAttributes(typeof(AssetUpdaterAttribute)))
			{
				Type assetType = customAttribute.AssetType;
				int startVersion = customAttribute.StartVersion;
				bool mustSave = customAttribute.MustSave;
				if (_assetUpdaterMethods.ContainsKey(assetType))
				{
					_assetUpdaterMethods[assetType].Add((startVersion, methodInfo.Name, mustSave));
					continue;
				}
				List<(int, string, bool)> value = new List<(int, string, bool)> { (startVersion, methodInfo.Name, mustSave) };
				_assetUpdaterMethods[assetType] = value;
			}
			foreach (SettingManifestAssetUpdaterAttribute customAttribute2 in methodInfo.GetCustomAttributes(typeof(SettingManifestAssetUpdaterAttribute)))
			{
				Type settingType = customAttribute2.SettingType;
				int startVersion2 = customAttribute2.StartVersion;
				if (_settingManifestAssetUpdaterMethods.ContainsKey(settingType))
				{
					_settingManifestAssetUpdaterMethods[settingType].Add((startVersion2, methodInfo.Name));
					continue;
				}
				List<(int, string)> value2 = new List<(int, string)> { (startVersion2, methodInfo.Name) };
				_settingManifestAssetUpdaterMethods[settingType] = value2;
			}
		}
	}

	public void UpdateAsset(AssetData asset)
	{
		Type type = asset.GetType();
		if (!_assetUpdaterMethods.ContainsKey(type))
		{
			return;
		}
		List<(int, string, bool)> list = _assetUpdaterMethods[type];
		bool flag = false;
		bool flag2 = false;
		foreach (var (num, name, flag3) in list)
		{
			if (AssetManager.GameVersion >= num && asset.UpdatedToGameVersion < num)
			{
				typeof(AssetUpdaters).GetMethod(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, new object[1] { asset });
				flag = true;
				if (flag3)
				{
					flag2 = true;
				}
			}
		}
		if (flag)
		{
			asset.IsSaveDirty = true;
			asset.IsUpdatedToGameVersionDirty = true;
			if (flag2)
			{
				asset.TriggerSave();
			}
		}
	}

	public void UpdateAssetSettingManifest(AssetSetting asset)
	{
		if (!_settingManifestAssetUpdaterMethods.ContainsKey(asset.SettingType))
		{
			return;
		}
		List<(int, string)> list = _settingManifestAssetUpdaterMethods[asset.SettingType];
		bool flag = false;
		foreach (var (num, name) in list)
		{
			if (AssetManager.GameVersion >= num && asset.UpdatedToGameVersion < num)
			{
				typeof(AssetUpdaters).GetMethod(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, new object[1] { asset });
				flag = true;
			}
		}
		if (flag)
		{
			asset.IsUpdatedToGameVersionDirty = true;
			asset.TriggerSave();
		}
	}
}
