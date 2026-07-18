using System;
using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore;

public class TriLibSettings : ScriptableObject, ISerializationCallbackReceiver
{
	private const int MaxSettings = 64;

	private Dictionary<string, bool> _boolPreferences;

	[SerializeField]
	[HideInInspector]
	private string[] _dictionaryBoolKeys = new string[64];

	[SerializeField]
	[HideInInspector]
	private bool[] _dictionaryBoolValues = new bool[64];

	[SerializeField]
	[HideInInspector]
	private int _settingsCount;

	private static TriLibSettings GetTriLibPreferences()
	{
		TriLibSettings[] array = Resources.LoadAll<TriLibSettings>("TriLibSettings");
		if (array.Length == 0)
		{
			throw new Exception("Could not find TriLib preferences file.");
		}
		if (array.Length > 1)
		{
			Debug.LogWarning("There is more than one TriLibSettings asset, and there is only one allowed per project.");
		}
		return array[0];
	}

	public Dictionary<string, bool>.Enumerator GetKvp()
	{
		return _boolPreferences.GetEnumerator();
	}

	public static bool GetBool(string key)
	{
		TriLibSettings triLibPreferences = GetTriLibPreferences();
		if (triLibPreferences._boolPreferences == null || !triLibPreferences._boolPreferences.TryGetValue(key, out var value))
		{
			return false;
		}
		return value;
	}

	public static void SetBool(string key, bool value)
	{
		TriLibSettings triLibPreferences = GetTriLibPreferences();
		if (triLibPreferences._boolPreferences == null)
		{
			triLibPreferences._boolPreferences = new Dictionary<string, bool>();
		}
		triLibPreferences._boolPreferences[key] = value;
	}

	public void OnBeforeSerialize()
	{
		if (_boolPreferences == null)
		{
			return;
		}
		_settingsCount = 0;
		Array.Clear(_dictionaryBoolKeys, 0, 64);
		Array.Clear(_dictionaryBoolValues, 0, 64);
		foreach (KeyValuePair<string, bool> boolPreference in _boolPreferences)
		{
			_dictionaryBoolKeys[_settingsCount] = boolPreference.Key;
			_dictionaryBoolValues[_settingsCount] = boolPreference.Value;
			_settingsCount++;
		}
	}

	public void OnAfterDeserialize()
	{
		if (_boolPreferences == null)
		{
			_boolPreferences = new Dictionary<string, bool>(_settingsCount);
		}
		_boolPreferences.Clear();
		for (int i = 0; i < _settingsCount; i++)
		{
			_boolPreferences.Add(_dictionaryBoolKeys[i], _dictionaryBoolValues[i]);
		}
	}
}
