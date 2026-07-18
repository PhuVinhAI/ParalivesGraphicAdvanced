using TriLibCore.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace TriLibCore.Samples;

public class LoadModelFromFilePickerSample : MonoBehaviour
{
	private GameObject _loadedGameObject;

	[SerializeField]
	private Button _loadModelButton;

	[SerializeField]
	private Text _progressText;

	public void LoadModel()
	{
		AssetLoaderOptions assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		AssetLoaderFilePicker.Create().LoadModelFromFilePickerAsync("Select a Model file", OnLoad, OnMaterialsLoad, OnProgress, OnBeginLoad, OnError, null, assetLoaderOptions);
	}

	private void OnBeginLoad(bool filesSelected)
	{
		_loadModelButton.interactable = !filesSelected;
		_progressText.enabled = filesSelected;
	}

	private void OnError(IContextualizedError obj)
	{
		Debug.LogError($"An error occurred while loading your Model: {obj.GetInnerException()}");
	}

	private void OnProgress(AssetLoaderContext assetLoaderContext, float progress)
	{
		_progressText.text = $"Progress: {progress:P}";
	}

	private void OnMaterialsLoad(AssetLoaderContext assetLoaderContext)
	{
		if (assetLoaderContext.RootGameObject != null)
		{
			Debug.Log("Model fully loaded.");
		}
		else
		{
			Debug.Log("Model could not be loaded.");
		}
		_loadModelButton.interactable = true;
		_progressText.enabled = false;
	}

	private void OnLoad(AssetLoaderContext assetLoaderContext)
	{
		if (_loadedGameObject != null)
		{
			Object.Destroy(_loadedGameObject);
		}
		_loadedGameObject = assetLoaderContext.RootGameObject;
		if (_loadedGameObject != null)
		{
			Camera.main.FitToBounds(assetLoaderContext.RootGameObject, 2f);
		}
	}
}
