using System;
using System.IO;
using UnityEngine;

public class AssetJSONBase<T> : AssetData where T : class, new()
{
	protected T _data;

	public virtual T Data
	{
		get
		{
			if (!base.IsLoaded)
			{
				base.IsLoaded = true;
				string text = File.ReadAllText(base.FilePath);
				if (text.Length <= 1)
				{
					_data = new T();
				}
				else
				{
					try
					{
						_data = JsonUtility.FromJson<T>(text);
						OnJSONLoaded();
					}
					catch (Exception)
					{
						Debug.LogError("Corrupted JSON at path: " + base.ImportFilePath);
						_data = new T();
					}
				}
			}
			return _data;
		}
		set
		{
			_data = value;
		}
	}

	protected virtual void OnJSONLoaded()
	{
		AssetUpdaterService.Instance.UpdateAsset(this);
	}

	public override void Unload()
	{
		base.Unload();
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
		AssetManager.WriteAllText(base.FilePath, contents);
	}

	public override void InitNewAsset()
	{
		base.InitNewAsset();
		_data = new T();
		base.IsLoaded = true;
	}
}
