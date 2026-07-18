using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
	public Camera MainCamera;

	public Canvas Canvas;

	public LayerMask IgnoreThisLayerForRaycasts;

	private List<UIWindow> _visibleWindows = new List<UIWindow>();

	private List<UIWindow> _visibleWindowsRegisteredForBackButton = new List<UIWindow>();

	public static bool FromPrefabEditor;

	public UIWindow CurrentWindow
	{
		get
		{
			if (_visibleWindowsRegisteredForBackButton.Count <= 0)
			{
				return null;
			}
			return _visibleWindowsRegisteredForBackButton[_visibleWindowsRegisteredForBackButton.Count - 1];
		}
	}

	public bool HasVisibleWindowRegisteredForBackButton => _visibleWindowsRegisteredForBackButton.Count > 0;

	private void Start()
	{
		InitializeUIScale(Settings.Get<Accessibility>().UIScale * 0.01f);
	}

	public void InitializeUIScale(float uiScale)
	{
		CanvasScaler component = GetComponent<CanvasScaler>();
		component.referenceResolution = new Vector2(component.referenceResolution.x, Mathf.Lerp(2700f, 1080f, uiScale));
	}

	public void RegisterActiveWindow(UIWindow window, bool registerForEscapeButton)
	{
		if (!_visibleWindows.Contains(window))
		{
			_visibleWindows.Add(window);
		}
		if (registerForEscapeButton && !_visibleWindowsRegisteredForBackButton.Contains(window))
		{
			_visibleWindowsRegisteredForBackButton.Add(window);
		}
		foreach (UIWindow item in new List<UIWindow>(_visibleWindows))
		{
			if (item != window && item.UIWindowGroup != null && item.UIWindowGroup == window.UIWindowGroup)
			{
				item.Hide();
			}
		}
		foreach (UIWindow visibleWindow in _visibleWindows)
		{
			SortWindows(visibleWindow);
		}
	}

	private void SortWindows(UIWindow window)
	{
		if (window.AlwaysOnTopOfTheseUIPrefabs == null || window.AlwaysOnTopOfTheseUIPrefabs.Length == 0)
		{
			return;
		}
		for (int i = 0; i < _visibleWindows.Count; i++)
		{
			if (Contains(_visibleWindows[i].GetType()))
			{
				window.transform.SetSiblingIndex(_visibleWindows[i].transform.GetSiblingIndex() + 1);
			}
		}
		bool Contains(Type type)
		{
			UIWindow[] alwaysOnTopOfTheseUIPrefabs = window.AlwaysOnTopOfTheseUIPrefabs;
			for (int j = 0; j < alwaysOnTopOfTheseUIPrefabs.Length; j++)
			{
				if (alwaysOnTopOfTheseUIPrefabs[j].GetType() == type)
				{
					return true;
				}
			}
			return false;
		}
	}

	public void UnregisterActiveWindow(UIWindow window)
	{
		_visibleWindows.Remove(window);
		_visibleWindowsRegisteredForBackButton.Remove(window);
	}

	public void UnregisterWindowForBackButton(UIWindow window)
	{
		_visibleWindowsRegisteredForBackButton.Remove(window);
	}

	public bool IsCurrentWindow(UIWindow window)
	{
		if (window != null && _visibleWindowsRegisteredForBackButton.Count > 0)
		{
			return _visibleWindowsRegisteredForBackButton.IndexOf(window) == _visibleWindowsRegisteredForBackButton.Count - 1;
		}
		return false;
	}

	public bool IsWindowVisible(UIWindow window)
	{
		if (window != null)
		{
			return _visibleWindows.Contains(window);
		}
		return false;
	}

	public bool HasWindowBlockingPlayerActions()
	{
		foreach (UIWindow visibleWindow in _visibleWindows)
		{
			if (visibleWindow.BlockPlayerActionWhenShown)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasWindowHidingOtherUIs(List<Type> typesToIgnore = null)
	{
		foreach (UIWindow visibleWindow in _visibleWindows)
		{
			bool flag = false;
			if (typesToIgnore != null)
			{
				foreach (Type item in typesToIgnore)
				{
					if (item.IsInstanceOfType(visibleWindow))
					{
						flag = true;
					}
				}
			}
			if (visibleWindow.HideOtherInterfacesWhenShown && !flag)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasWindowForcingTimePause()
	{
		foreach (UIWindow visibleWindow in _visibleWindows)
		{
			if (visibleWindow.PauseTimeWhenShown)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasWindowForcingCursorToBeVisibleAndUnlocked()
	{
		foreach (UIWindow visibleWindow in _visibleWindows)
		{
			if (visibleWindow.ForceCursorVisibleUnlocked)
			{
				return true;
			}
		}
		return false;
	}

	public void HideAllWindows()
	{
		List<UIWindow> list = new List<UIWindow>();
		foreach (UIWindow visibleWindow in _visibleWindows)
		{
			list.Add(visibleWindow);
		}
		foreach (UIWindow item in list)
		{
			item.Hide();
		}
	}

	public void NavigateMenu(HybridPlayer hybridPlayer)
	{
		if (!(CurrentWindow == null))
		{
			CurrentWindow.NavigateMenuArrows(hybridPlayer);
			CurrentWindow.NavigateMenuShoulders(hybridPlayer);
			if (hybridPlayer.IsUsingGamePad)
			{
				CurrentWindow.NavigateMenuDoClick(hybridPlayer);
			}
		}
	}

	public bool PressBackButton()
	{
		if (_visibleWindowsRegisteredForBackButton.Count == 0)
		{
			return false;
		}
		CurrentWindow.Back();
		return true;
	}

	public static bool IsPointerOverUIWithoutComponent<T>(Vector2 cursorPosition)
	{
		InputSystemUIInputModule inputSystemUIInputModule = (InputSystemUIInputModule)EventSystem.current.currentInputModule;
		if (inputSystemUIInputModule != null)
		{
			RaycastResult lastRaycastResult = inputSystemUIInputModule.GetLastRaycastResult(Mouse.current.deviceId);
			if (lastRaycastResult.gameObject != null)
			{
				return lastRaycastResult.gameObject.GetComponent<T>() == null;
			}
			return false;
		}
		return false;
	}

	public T GetUIElementUnderPointer<T>(Vector2 cursorPosition, bool checkFirstRaycastHitOnly) where T : class
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = cursorPosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		foreach (RaycastResult item in list)
		{
			if (((int)IgnoreThisLayerForRaycasts & (1 << item.gameObject.layer)) == 1 << item.gameObject.layer)
			{
				return null;
			}
			T component = item.gameObject.GetComponent<T>();
			if (component != null)
			{
				return component;
			}
			if (checkFirstRaycastHitOnly)
			{
				return null;
			}
		}
		return null;
	}
}
