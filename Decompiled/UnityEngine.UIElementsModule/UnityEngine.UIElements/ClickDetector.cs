using System.Collections.Generic;

namespace UnityEngine.UIElements;

internal class ClickDetector
{
	private class ButtonClickStatus
	{
		public VisualElement m_Target;

		public Vector3 m_PointerDownPosition;

		public long m_LastPointerDownTime;

		public int m_ClickCount;

		public void Reset()
		{
			m_Target = null;
			m_ClickCount = 0;
			m_LastPointerDownTime = 0L;
			m_PointerDownPosition = Vector3.zero;
		}
	}

	private List<ButtonClickStatus> m_ClickStatus;

	internal static int s_DoubleClickTime { get; set; } = -1;

	public ClickDetector()
	{
		m_ClickStatus = new List<ButtonClickStatus>(PointerId.maxPointers);
		for (int i = 0; i < PointerId.maxPointers; i++)
		{
			m_ClickStatus.Add(new ButtonClickStatus());
		}
		if (s_DoubleClickTime == -1)
		{
			s_DoubleClickTime = Event.GetDoubleClickTime();
		}
	}

	private void StartClickTracking(EventBase evt)
	{
		if (evt is IPointerEvent pointerEvent)
		{
			ButtonClickStatus buttonClickStatus = m_ClickStatus[pointerEvent.pointerId];
			VisualElement visualElement = evt.target as VisualElement;
			if (visualElement != buttonClickStatus.m_Target)
			{
				buttonClickStatus.Reset();
			}
			buttonClickStatus.m_Target = visualElement;
			if (evt.timestamp - buttonClickStatus.m_LastPointerDownTime > s_DoubleClickTime)
			{
				buttonClickStatus.m_ClickCount = 1;
			}
			else
			{
				buttonClickStatus.m_ClickCount++;
			}
			buttonClickStatus.m_LastPointerDownTime = evt.timestamp;
			buttonClickStatus.m_PointerDownPosition = pointerEvent.position;
		}
	}

	private void SendClickEvent(EventBase evt)
	{
		if (!(evt is IPointerEvent pointerEvent))
		{
			return;
		}
		ButtonClickStatus buttonClickStatus = m_ClickStatus[pointerEvent.pointerId];
		if (!(evt.target is VisualElement { worldBound: var worldBound }) || !worldBound.Contains(pointerEvent.position) || buttonClickStatus.m_Target == null || buttonClickStatus.m_ClickCount <= 0)
		{
			return;
		}
		VisualElement visualElement2 = buttonClickStatus.m_Target.FindCommonAncestor(evt.target as VisualElement);
		if (visualElement2 == null)
		{
			return;
		}
		using ClickEvent clickEvent = ClickEvent.GetPooled(evt as PointerUpEvent, buttonClickStatus.m_ClickCount);
		clickEvent.target = visualElement2;
		visualElement2.SendEvent(clickEvent);
	}

	private void CancelClickTracking(EventBase evt)
	{
		if (evt is IPointerEvent pointerEvent)
		{
			ButtonClickStatus buttonClickStatus = m_ClickStatus[pointerEvent.pointerId];
			buttonClickStatus.Reset();
		}
	}

	public void ProcessEvent(EventBase evt)
	{
		if (!(evt is IPointerEvent pointerEvent))
		{
			return;
		}
		if (evt.eventTypeId == EventBase<PointerDownEvent>.TypeId() && pointerEvent.button == 0)
		{
			StartClickTracking(evt);
		}
		else if (evt.eventTypeId == EventBase<PointerMoveEvent>.TypeId())
		{
			if (pointerEvent.button == 0 && (pointerEvent.pressedButtons & 1) == 1)
			{
				StartClickTracking(evt);
				return;
			}
			if (pointerEvent.button == 0 && (pointerEvent.pressedButtons & 1) == 0)
			{
				SendClickEvent(evt);
				return;
			}
			ButtonClickStatus buttonClickStatus = m_ClickStatus[pointerEvent.pointerId];
			if (buttonClickStatus.m_Target != null)
			{
				buttonClickStatus.m_LastPointerDownTime = 0L;
			}
		}
		else if (evt.eventTypeId == EventBase<PointerCancelEvent>.TypeId() || evt.eventTypeId == EventBase<PointerStationaryEvent>.TypeId() || evt.eventTypeId == EventBase<DragUpdatedEvent>.TypeId())
		{
			CancelClickTracking(evt);
		}
		else if (evt.eventTypeId == EventBase<PointerUpEvent>.TypeId() && pointerEvent.button == 0)
		{
			SendClickEvent(evt);
		}
	}

	internal void Cleanup(VisualElement ve)
	{
		foreach (ButtonClickStatus item in m_ClickStatus)
		{
			if (item.m_Target == ve)
			{
				item.Reset();
			}
		}
	}
}
