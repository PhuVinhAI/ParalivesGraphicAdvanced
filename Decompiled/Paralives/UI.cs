using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class UI : MonoBehaviour
{
	public UIManager CommonUIManager;

	public ReferencesToUIPrefabs UIPrefabs;

	private Dictionary<Type, UIWindow> _uiPrefabsByType = new Dictionary<Type, UIWindow>();

	private List<UIWindow> _instanciedUIs = new List<UIWindow>();

	public static UI Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		FieldInfo[] fields = UIPrefabs.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			object value = fieldInfo.GetValue(UIPrefabs);
			if (value is UIWindow)
			{
				_uiPrefabsByType.Add(fieldInfo.FieldType, (UIWindow)value);
			}
		}
	}

	public void ClearInstanciedUIs()
	{
		foreach (UIWindow instanciedUI in _instanciedUIs)
		{
			UnityEngine.Object.Destroy(instanciedUI.gameObject);
		}
		_instanciedUIs.Clear();
	}

	public static T Get<T>(int playerIndex = -1)
	{
		T uI = Instance.GetUI<T>(playerIndex, createIfNotExists: true);
		if (uI == null)
		{
			Debug.Log($"Could not find prefab of type {typeof(T)}. You probably forgot to add a reference field and assign it in the ReferencesToUIPrefabs scriptable object.");
		}
		return uI;
	}

	public static T GetOrNull<T>(int playerIndex, bool createIfNotExists = false)
	{
		return Instance.GetUI<T>(playerIndex, createIfNotExists);
	}

	private T GetUI<T>(int playerIndex, bool createIfNotExists)
	{
		if (!_uiPrefabsByType.ContainsKey(typeof(T)))
		{
			return (T)Convert.ChangeType(null, typeof(UIWindow));
		}
		return (T)Convert.ChangeType(GetUI(_uiPrefabsByType[typeof(T)], createIfNotExists, playerIndex), typeof(T));
	}

	private UIWindow GetUI(UIWindow prefab, bool createIfNotExists, int playerIndex = -1)
	{
		bool flag = playerIndex >= 0;
		UIWindow uIWindow = null;
		foreach (UIWindow instanciedUI in _instanciedUIs)
		{
			if (instanciedUI.GetType() == prefab.GetType() && (instanciedUI.PlayerOwnerIndex == playerIndex || (instanciedUI.IsCommonUI && !flag)))
			{
				uIWindow = instanciedUI;
				break;
			}
		}
		if (uIWindow == null && createIfNotExists)
		{
			uIWindow = UnityEngine.Object.Instantiate(prefab, flag ? PlayerManager.Instance.GetHybridPlayer(playerIndex).UIManager.transform : CommonUIManager.transform);
			if (flag)
			{
				uIWindow.PlayerOwner = PlayerManager.Instance.GetHybridPlayer(playerIndex);
			}
			_instanciedUIs.Add(uIWindow);
		}
		return uIWindow;
	}

	public static UIWindow GetByPrefab(UIWindow prefab, int playerIndex = -1)
	{
		return Instance.GetUI(prefab, createIfNotExists: true, playerIndex);
	}

	public static UIWindow GetByType(Type type, int playerIndex = -1)
	{
		return Instance.GetUI(Instance._uiPrefabsByType[type], createIfNotExists: true, playerIndex);
	}
}
