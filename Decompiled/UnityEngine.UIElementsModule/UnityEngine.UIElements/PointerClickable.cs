using System;

namespace UnityEngine.UIElements;

internal class PointerClickable : Clickable
{
	public Vector2 lastPointerPosition => base.lastMousePosition;

	public PointerClickable(Action handler)
		: base(handler)
	{
	}

	public PointerClickable(Action<EventBase> handler)
		: base(handler)
	{
	}

	public PointerClickable(Action handler, long delay, long interval)
		: base(handler, delay, interval)
	{
	}

	protected override void RegisterCallbacksOnTarget()
	{
		base.target.RegisterCallback<PointerDownEvent>(OnPointerDown);
		base.target.RegisterCallback<PointerMoveEvent>(OnPointerMove);
		base.target.RegisterCallback<PointerUpEvent>(OnPointerUp);
		base.RegisterCallbacksOnTarget();
	}

	protected override void UnregisterCallbacksFromTarget()
	{
		base.target.UnregisterCallback<PointerDownEvent>(OnPointerDown);
		base.target.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
		base.target.UnregisterCallback<PointerUpEvent>(OnPointerUp);
		base.UnregisterCallbacksFromTarget();
	}

	protected void OnPointerDown(PointerDownEvent evt)
	{
		if (CanStartManipulation(evt))
		{
			if (evt.pointerId != PointerId.mousePointerId)
			{
				ProcessDownEvent(evt, evt.localPosition, evt.pointerId);
				evt.PreventDefault();
			}
			else
			{
				evt.StopImmediatePropagation();
			}
		}
	}

	protected void OnPointerMove(PointerMoveEvent evt)
	{
		if (evt.pointerId != PointerId.mousePointerId && base.active)
		{
			ProcessMoveEvent(evt, evt.localPosition);
		}
	}

	protected void OnPointerUp(PointerUpEvent evt)
	{
		if (evt.pointerId != PointerId.mousePointerId && base.active && CanStopManipulation(evt))
		{
			ProcessUpEvent(evt, evt.localPosition, evt.pointerId);
		}
	}
}
