using System;
using System.Collections.Generic;
using TriLibCore.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace TriLibCore.Samples;

public class UserPropertiesLoadingSample : MonoBehaviour
{
	private Dictionary<string, float> _floatValues;

	private Dictionary<string, int> _intValues;

	private Dictionary<string, Vector2> _vector2Values;

	private Dictionary<string, Vector3> _vector3Values;

	private Dictionary<string, Vector4> _vector4Values;

	private Dictionary<string, Color> _colorValues;

	private Dictionary<string, bool> _boolValues;

	private Dictionary<string, string> _stringValues;

	private GameObject _loadedGameObject;

	[SerializeField]
	private Button _loadModelButton;

	[SerializeField]
	private Text _progressText;

	[SerializeField]
	private Text _propertiesText;

	private string ModelPath => "Models/TriLibSampleModel.obj";

	private void OnUserDataProcessed(GameObject gameObject, string propertyName, object propertyValue)
	{
		string key = gameObject.name + "." + propertyName;
		if (!(propertyValue is float value))
		{
			if (!(propertyValue is int value2))
			{
				if (!(propertyValue is Vector2 value3))
				{
					if (!(propertyValue is Vector3 value4))
					{
						if (!(propertyValue is Vector4 value5))
						{
							if (!(propertyValue is Color value6))
							{
								if (!(propertyValue is bool value7))
								{
									if (propertyValue is string value8 && !_stringValues.ContainsKey(key))
									{
										_stringValues.Add(key, value8);
									}
								}
								else if (!_boolValues.ContainsKey(key))
								{
									_boolValues.Add(key, value7);
								}
							}
							else if (!_colorValues.ContainsKey(key))
							{
								_colorValues.Add(key, value6);
							}
						}
						else if (!_vector4Values.ContainsKey(key))
						{
							_vector4Values.Add(key, value5);
						}
					}
					else if (!_vector3Values.ContainsKey(key))
					{
						_vector3Values.Add(key, value4);
					}
				}
				else if (!_vector2Values.ContainsKey(key))
				{
					_vector2Values.Add(key, value3);
				}
			}
			else if (!_intValues.ContainsKey(key))
			{
				_intValues.Add(key, value2);
			}
		}
		else if (!_floatValues.ContainsKey(key))
		{
			_floatValues.Add(key, value);
		}
	}

	public void LoadModel()
	{
		AssetLoaderOptions assetLoaderOptions = CreateAssetLoaderOptions();
		AssetLoaderFilePicker.Create().LoadModelFromFilePickerAsync("Select a Model file", OnLoad, OnMaterialsLoad, OnProgress, OnBeginLoad, OnError, null, assetLoaderOptions);
	}

	private AssetLoaderOptions CreateAssetLoaderOptions()
	{
		AssetLoaderOptions assetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		SampleUserPropertiesMapper sampleUserPropertiesMapper = ScriptableObject.CreateInstance<SampleUserPropertiesMapper>();
		sampleUserPropertiesMapper.OnUserDataProcessed = (Action<GameObject, string, object>)Delegate.Combine(sampleUserPropertiesMapper.OnUserDataProcessed, new Action<GameObject, string, object>(OnUserDataProcessed));
		assetLoaderOptions.UserPropertiesMapper = sampleUserPropertiesMapper;
		return assetLoaderOptions;
	}

	private void OnBeginLoad(bool filesSelected)
	{
		_floatValues = new Dictionary<string, float>();
		_intValues = new Dictionary<string, int>();
		_vector2Values = new Dictionary<string, Vector2>();
		_vector3Values = new Dictionary<string, Vector3>();
		_vector4Values = new Dictionary<string, Vector4>();
		_colorValues = new Dictionary<string, Color>();
		_boolValues = new Dictionary<string, bool>();
		_stringValues = new Dictionary<string, string>();
		_loadModelButton.interactable = !filesSelected;
		_progressText.enabled = filesSelected;
		_progressText.text = string.Empty;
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
			ListProperties();
		}
		else
		{
			Debug.Log("Model could not be loaded.");
		}
		_loadModelButton.interactable = true;
		_progressText.enabled = false;
	}

	private void ListProperties()
	{
		string text = string.Empty;
		if (_stringValues.Count > 0)
		{
			text += "<b>String</b>\n";
			foreach (KeyValuePair<string, string> stringValue in _stringValues)
			{
				text = text + stringValue.Key + "=\"" + stringValue.Value + "\"\n";
			}
		}
		if (_floatValues.Count > 0)
		{
			text += "\n<b>Float</b>\n";
			foreach (KeyValuePair<string, float> floatValue in _floatValues)
			{
				text += $"{floatValue.Key}={floatValue.Value}\n";
			}
		}
		if (_intValues.Count > 0)
		{
			text += "\n<b>Integer</b>\n";
			foreach (KeyValuePair<string, int> intValue in _intValues)
			{
				text += $"{intValue.Key}={intValue.Value}\n";
			}
		}
		if (_boolValues.Count > 0)
		{
			text += "\n<b>Boolean</b>\n";
			foreach (KeyValuePair<string, bool> boolValue in _boolValues)
			{
				text += $"{boolValue.Key}={boolValue.Value}\n";
			}
		}
		if (_vector2Values.Count > 0)
		{
			text += "\n<b>Vector2</b>\n";
			foreach (KeyValuePair<string, Vector2> vector2Value in _vector2Values)
			{
				text += $"{vector2Value.Key}={vector2Value.Value}\n";
			}
		}
		if (_vector3Values.Count > 0)
		{
			text += "\n<b>Vector3</b>\n";
			foreach (KeyValuePair<string, Vector3> vector3Value in _vector3Values)
			{
				text += $"{vector3Value.Key}={vector3Value.Value}\n";
			}
		}
		if (_vector4Values.Count > 0)
		{
			text += "\n<b>Vector4</b>\n";
			foreach (KeyValuePair<string, Vector4> vector4Value in _vector4Values)
			{
				text += $"{vector4Value.Key}={vector4Value.Value}\n";
			}
		}
		if (_colorValues.Count > 0)
		{
			text += "\n<b>Color</b>\n";
			foreach (KeyValuePair<string, Color> colorValue in _colorValues)
			{
				text = text + "<color=#" + ColorUtility.ToHtmlStringRGB(colorValue.Value) + ">";
				text += $"{colorValue.Key}={colorValue.Value}\n";
				text += "</color>";
			}
		}
		_propertiesText.text = (string.IsNullOrEmpty(text) ? "The model has no user properties" : ("<b>Model User Properties</b>\n\n" + text));
	}

	private void OnLoad(AssetLoaderContext assetLoaderContext)
	{
		if (_loadedGameObject != null)
		{
			UnityEngine.Object.Destroy(_loadedGameObject);
		}
		_loadedGameObject = assetLoaderContext.RootGameObject;
		if (_loadedGameObject != null)
		{
			Camera.main.FitToBounds(assetLoaderContext.RootGameObject, 4f);
		}
	}

	private void Start()
	{
		AssetLoaderOptions assetLoaderOptions = CreateAssetLoaderOptions();
		OnBeginLoad(filesSelected: true);
		AssetLoader.LoadModelFromFile(ModelPath, OnLoad, OnMaterialsLoad, OnProgress, OnError, null, assetLoaderOptions);
	}
}
