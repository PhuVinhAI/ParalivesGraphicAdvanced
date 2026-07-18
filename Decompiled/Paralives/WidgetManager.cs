using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class WidgetManager : MonoBehaviour
{
	private Dictionary<(int, ulong), List<WidgetVisual>> _widgetVisuals = new Dictionary<(int, ulong), List<WidgetVisual>>();

	public static WidgetManager Instance { get; set; }

	public List<GameObject> DirtyWidgets { get; set; } = new List<GameObject>();

	private void Awake()
	{
		Instance = this;
	}

	public void DestroyAllWidgets()
	{
		foreach (KeyValuePair<(int, ulong), List<WidgetVisual>> widgetVisual in _widgetVisuals)
		{
			foreach (WidgetVisual item in widgetVisual.Value)
			{
				item.OnDestroy();
				if (item != null && item.gameObject != null)
				{
					Object.Destroy(item.gameObject);
				}
			}
		}
		_widgetVisuals = new Dictionary<(int, ulong), List<WidgetVisual>>();
	}

	public WidgetVisual CreateWidget(int playerIndex, ulong widgetProfile, string name = "Widget")
	{
		return CreateWidget<WidgetVisual>(playerIndex, widgetProfile, name);
	}

	public T CreateWidget<T>(int playerIndex, ulong widgetProfile, string name = "Widget") where T : WidgetVisual
	{
		GameObject gameObject = new GameObject(playerIndex + "_" + name);
		gameObject.transform.SetParent(base.transform);
		T val = gameObject.AddComponent<T>();
		val.Transform = gameObject.transform;
		val.MeshFilter = gameObject.AddComponent<MeshFilter>();
		val.MeshRenderer = gameObject.AddComponent<MeshRenderer>();
		val.MeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		val.MeshRenderer.receiveShadows = false;
		if (_widgetVisuals.ContainsKey((playerIndex, widgetProfile)))
		{
			_widgetVisuals[(playerIndex, widgetProfile)].Add(val);
		}
		else
		{
			_widgetVisuals.Add((playerIndex, widgetProfile), new List<WidgetVisual> { val });
		}
		return val;
	}

	public void DestroyWidgets(int playerIndex, ulong widgetType)
	{
		if (!_widgetVisuals.ContainsKey((playerIndex, widgetType)))
		{
			return;
		}
		foreach (WidgetVisual item in _widgetVisuals[(playerIndex, widgetType)])
		{
			item.OnDestroy();
			if (item.TextID != -1)
			{
				UI.Get<UIFloatingText>(playerIndex).HideItemByID(item.TextID);
			}
			Object.Destroy(item.gameObject);
		}
		_widgetVisuals.Remove((playerIndex, widgetType));
	}

	public void DestroyWidget(int playerIndex, ulong widgetType, int widgetIndex)
	{
		if (_widgetVisuals.ContainsKey((playerIndex, widgetType)) && _widgetVisuals[(playerIndex, widgetType)].Count > widgetIndex)
		{
			if (_widgetVisuals[(playerIndex, widgetType)][widgetIndex].TextID != -1)
			{
				UI.Get<UIFloatingText>(playerIndex).HideItemByID(_widgetVisuals[(playerIndex, widgetType)][widgetIndex].TextID);
			}
			_widgetVisuals[(playerIndex, widgetType)][widgetIndex].OnDestroy();
			Object.Destroy(_widgetVisuals[(playerIndex, widgetType)][widgetIndex].gameObject);
			_widgetVisuals[(playerIndex, widgetType)][widgetIndex] = null;
		}
	}

	public void CleanWidgetArray(int playerIndex, ulong widgetType)
	{
		if (_widgetVisuals.ContainsKey((playerIndex, widgetType)))
		{
			for (int num = _widgetVisuals[(playerIndex, widgetType)].Count - 1; num > -1; num--)
			{
				if (_widgetVisuals[(playerIndex, widgetType)][num] == null)
				{
					_widgetVisuals[(playerIndex, widgetType)].RemoveAt(num);
				}
			}
		}
		if (_widgetVisuals[(playerIndex, widgetType)].Count == 0)
		{
			_widgetVisuals.Remove((playerIndex, widgetType));
		}
	}

	public WidgetVisual GetWidget(int playerIndex, ulong widgetProfile)
	{
		return GetWidgets(playerIndex, widgetProfile)?[0];
	}

	public List<WidgetVisual> GetWidgets(int playerIndex, ulong widgetProfile)
	{
		if (_widgetVisuals.ContainsKey((playerIndex, widgetProfile)))
		{
			return _widgetVisuals[(playerIndex, widgetProfile)];
		}
		return null;
	}

	public void ChangeWidgetVisibility(int playerIndex, bool show)
	{
		foreach (KeyValuePair<(int, ulong), List<WidgetVisual>> widgetVisual in _widgetVisuals)
		{
			if (widgetVisual.Key.Item1 != playerIndex)
			{
				continue;
			}
			foreach (WidgetVisual item in widgetVisual.Value)
			{
				item.ChangeVisibility(show);
			}
		}
	}
}
