using System;
using System.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements;

internal static class UIElementsRuntimeUtility
{
	public delegate BaseRuntimePanel CreateRuntimePanelDelegate(ScriptableObject ownerObject);

	private static bool s_RegisteredPlayerloopCallback;

	private static List<Panel> s_SortedRuntimePanels;

	private static bool s_PanelOrderingDirty;

	internal static readonly string s_RepaintProfilerMarkerName;

	private static readonly ProfilerMarker s_RepaintProfilerMarker;

	private static event Action s_onRepaintOverlayPanels;

	internal static event Action onRepaintOverlayPanels
	{
		add
		{
			if (UIElementsRuntimeUtility.s_onRepaintOverlayPanels == null)
			{
				RegisterPlayerloopCallback();
			}
			s_onRepaintOverlayPanels += value;
		}
		remove
		{
			s_onRepaintOverlayPanels -= value;
			if (UIElementsRuntimeUtility.s_onRepaintOverlayPanels == null)
			{
				UnregisterPlayerloopCallback();
			}
		}
	}

	static UIElementsRuntimeUtility()
	{
		s_RegisteredPlayerloopCallback = false;
		s_SortedRuntimePanels = new List<Panel>();
		s_PanelOrderingDirty = true;
		s_RepaintProfilerMarkerName = "UIElementsRuntimeUtility.DoDispatch(Repaint Event)";
		s_RepaintProfilerMarker = new ProfilerMarker(s_RepaintProfilerMarkerName);
		UIElementsRuntimeUtilityNative.RepaintOverlayPanelsCallback = RepaintOverlayPanels;
	}

	public static EventBase CreateEvent(Event systemEvent)
	{
		return UIElementsUtility.CreateEvent(systemEvent, systemEvent.rawType);
	}

	public static BaseRuntimePanel FindOrCreateRuntimePanel(ScriptableObject ownerObject, CreateRuntimePanelDelegate createDelegate)
	{
		if (UIElementsUtility.TryGetPanel(ownerObject.GetInstanceID(), out var panel))
		{
			if (panel is BaseRuntimePanel result)
			{
				return result;
			}
			RemoveCachedPanelInternal(ownerObject.GetInstanceID());
		}
		BaseRuntimePanel baseRuntimePanel = createDelegate(ownerObject);
		baseRuntimePanel.IMGUIEventInterests = new EventInterests
		{
			wantsMouseMove = true,
			wantsMouseEnterLeaveWindow = true
		};
		RegisterCachedPanelInternal(ownerObject.GetInstanceID(), baseRuntimePanel);
		return baseRuntimePanel;
	}

	public static void DisposeRuntimePanel(ScriptableObject ownerObject)
	{
		if (UIElementsUtility.TryGetPanel(ownerObject.GetInstanceID(), out var panel))
		{
			panel.Dispose();
			RemoveCachedPanelInternal(ownerObject.GetInstanceID());
		}
	}

	private static void RegisterCachedPanelInternal(int instanceID, IPanel panel)
	{
		UIElementsUtility.RegisterCachedPanel(instanceID, panel as Panel);
		s_PanelOrderingDirty = true;
		if (!s_RegisteredPlayerloopCallback)
		{
			s_RegisteredPlayerloopCallback = true;
			RegisterPlayerloopCallback();
		}
	}

	private static void RemoveCachedPanelInternal(int instanceID)
	{
		UIElementsUtility.RemoveCachedPanel(instanceID);
		s_PanelOrderingDirty = true;
		s_SortedRuntimePanels.Clear();
		UIElementsUtility.GetAllPanels(s_SortedRuntimePanels, ContextType.Player);
		if (s_SortedRuntimePanels.Count == 0)
		{
			s_RegisteredPlayerloopCallback = false;
			UnregisterPlayerloopCallback();
		}
	}

	public static void RepaintOverlayPanels()
	{
		foreach (BaseRuntimePanel sortedPlayerPanel in GetSortedPlayerPanels())
		{
			if (!sortedPlayerPanel.drawToCameras && (sortedPlayerPanel.targetTexture == null || sortedPlayerPanel.isDirty))
			{
				using (s_RepaintProfilerMarker.Auto())
				{
					sortedPlayerPanel.Repaint(Event.current);
				}
			}
		}
		if (UIElementsRuntimeUtility.s_onRepaintOverlayPanels != null)
		{
			UIElementsRuntimeUtility.s_onRepaintOverlayPanels();
		}
	}

	public static void UpdateRuntimePanels()
	{
		foreach (BaseRuntimePanel sortedPlayerPanel in GetSortedPlayerPanels())
		{
			sortedPlayerPanel.Update();
		}
	}

	public static void RegisterPlayerloopCallback()
	{
		UIElementsRuntimeUtilityNative.RegisterPlayerloopCallback();
	}

	public static void UnregisterPlayerloopCallback()
	{
		UIElementsRuntimeUtilityNative.UnregisterPlayerloopCallback();
	}

	internal static void SetPanelOrderingDirty()
	{
		s_PanelOrderingDirty = true;
	}

	internal static List<Panel> GetSortedPlayerPanels()
	{
		if (s_PanelOrderingDirty)
		{
			SortPanels();
		}
		return s_SortedRuntimePanels;
	}

	private static void SortPanels()
	{
		s_SortedRuntimePanels.Clear();
		UIElementsUtility.GetAllPanels(s_SortedRuntimePanels, ContextType.Player);
		s_SortedRuntimePanels.Sort(delegate(Panel a, Panel b)
		{
			float num = a.sortingPriority - b.sortingPriority;
			return (!Mathf.Approximately(0f, num)) ? ((!(num < 0f)) ? 1 : (-1)) : 0;
		});
		s_PanelOrderingDirty = false;
	}
}
