using System.Collections.Generic;
using UnityEngine;

public class UIWindowGroup : MonoBehaviour
{
	private bool _isWindowsInGroupSet;

	private UIWindow[] _windowsInGroup;

	public UIWindow[] WindowsInGroup
	{
		get
		{
			if (!_isWindowsInGroupSet)
			{
				List<UIWindow> list = new List<UIWindow>();
				list.AddRange(GetComponentsInChildren<UIWindow>(includeInactive: true));
				for (int i = 0; i < list.Count; i++)
				{
					if (!(list[i].UIWindowGroup == this))
					{
						list.RemoveAt(i);
						i--;
					}
				}
				_windowsInGroup = list.ToArray();
				_isWindowsInGroupSet = true;
			}
			return _windowsInGroup;
		}
	}

	public UIWindow CurrentOpenedWindow()
	{
		UIWindow[] windowsInGroup = WindowsInGroup;
		foreach (UIWindow uIWindow in windowsInGroup)
		{
			if (uIWindow.IsVisible)
			{
				return uIWindow;
			}
		}
		return null;
	}

	public void CloseAllWindows()
	{
		UIWindow[] windowsInGroup = WindowsInGroup;
		for (int i = 0; i < windowsInGroup.Length; i++)
		{
			windowsInGroup[i].Hide();
		}
	}
}
