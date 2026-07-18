using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TriLibCore.Mappers;
using TriLibCore.SFB;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore;

public class AssetLoaderFilePicker : MonoBehaviour
{
	private IList<ItemWithStream> _items;

	private string _modelExtension;

	private Action<AssetLoaderContext> _onLoad;

	private Action<AssetLoaderContext> _onMaterialsLoad;

	private Action<AssetLoaderContext, float> _onProgress;

	private Action<IContextualizedError> _onError;

	private Action<bool> _onBeginLoad;

	private GameObject _wrapperGameObject;

	private AssetLoaderOptions _assetLoaderOptions;

	private bool _haltTask;

	public static AssetLoaderFilePicker Create()
	{
		return new GameObject("AssetLoaderFilePicker").AddComponent<AssetLoaderFilePicker>();
	}

	public void LoadModelFromFilePickerAsync(string title, Action<AssetLoaderContext> onLoad, Action<AssetLoaderContext> onMaterialsLoad, Action<AssetLoaderContext, float> onProgress, Action<bool> onBeginLoad, Action<IContextualizedError> onError, GameObject wrapperGameObject, AssetLoaderOptions assetLoaderOptions, bool haltTask = false)
	{
		_onLoad = onLoad;
		_onMaterialsLoad = onMaterialsLoad;
		_onProgress = onProgress;
		_onError = onError;
		_onBeginLoad = onBeginLoad;
		_wrapperGameObject = wrapperGameObject;
		_assetLoaderOptions = assetLoaderOptions;
		_haltTask = haltTask;
		try
		{
			StandaloneFileBrowser.OpenFilePanelAsync(title, null, GetExtensions(), multiselect: true, OnItemsWithStreamSelected);
		}
		catch (Exception)
		{
			Dispatcher.InvokeAsync(DestroyMe);
			throw;
		}
	}

	private void DestroyMe()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void HandleFileLoading()
	{
		StartCoroutine(DoHandleFileLoading());
	}

	private IEnumerator DoHandleFileLoading()
	{
		bool hasFiles = _items != null && _items.Count > 0 && _items[0].HasData;
		_onBeginLoad?.Invoke(hasFiles);
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		if (!hasFiles)
		{
			DestroyMe();
			yield break;
		}
		ItemWithStream itemWithStream = FindModelFile();
		string text = itemWithStream.Name;
		Stream stream = itemWithStream.OpenStream();
		if (_assetLoaderOptions == null)
		{
			_assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		}
		_assetLoaderOptions.TextureMapper = ScriptableObject.CreateInstance<FilePickerTextureMapper>();
		_assetLoaderOptions.ExternalDataMapper = ScriptableObject.CreateInstance<FilePickerExternalDataMapper>();
		_modelExtension = ((text != null) ? FileUtils.GetFileExtension(text, includeDot: false) : null);
		if (_modelExtension == "zip")
		{
			if (stream != null)
			{
				AssetLoaderZip.LoadModelFromZipStream(stream, _onLoad, _onMaterialsLoad, _onProgress, _onError, _wrapperGameObject, _assetLoaderOptions, CustomDataHelper.CreateCustomDataDictionaryWithData(_items), null, haltTask: false, text);
			}
			else
			{
				AssetLoaderZip.LoadModelFromZipFile(text, _onLoad, _onMaterialsLoad, _onProgress, _onError, _wrapperGameObject, _assetLoaderOptions, CustomDataHelper.CreateCustomDataDictionaryWithData(_items));
			}
		}
		else if (stream != null)
		{
			AssetLoader.LoadModelFromStream(stream, text, _modelExtension, _onLoad, _onMaterialsLoad, _onProgress, _onError, _wrapperGameObject, _assetLoaderOptions, CustomDataHelper.CreateCustomDataDictionaryWithData(_items), _haltTask);
		}
		else
		{
			AssetLoader.LoadModelFromFile(text, _onLoad, _onMaterialsLoad, _onProgress, _onError, _wrapperGameObject, _assetLoaderOptions, CustomDataHelper.CreateCustomDataDictionaryWithData(_items), _haltTask);
		}
		DestroyMe();
	}

	private static ExtensionFilter[] GetExtensions()
	{
		IList<string> extensions = Readers.Extensions;
		List<ExtensionFilter> list = new List<ExtensionFilter>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < extensions.Count; i++)
		{
			string text = extensions[i];
			list.Add(new ExtensionFilter(null, text));
			list2.Add(text);
		}
		list2.Add("zip");
		list.Add(new ExtensionFilter(null, "zip"));
		list.Add(new ExtensionFilter("All Files", "*"));
		list.Insert(0, new ExtensionFilter("Accepted Files", list2.ToArray()));
		return list.ToArray();
	}

	private ItemWithStream FindModelFile()
	{
		if (_items.Count == 1)
		{
			return _items.First();
		}
		IList<string> extensions = Readers.Extensions;
		for (int i = 0; i < _items.Count; i++)
		{
			ItemWithStream itemWithStream = _items[i];
			if (itemWithStream.Name != null)
			{
				string fileExtension = FileUtils.GetFileExtension(itemWithStream.Name, includeDot: false);
				if (extensions.Contains(fileExtension))
				{
					return itemWithStream;
				}
			}
		}
		return null;
	}

	private void OnItemsWithStreamSelected(IList<ItemWithStream> itemsWithStream)
	{
		if (itemsWithStream != null)
		{
			_items = itemsWithStream;
			Dispatcher.InvokeAsync(HandleFileLoading);
		}
		else
		{
			DestroyMe();
		}
	}
}
