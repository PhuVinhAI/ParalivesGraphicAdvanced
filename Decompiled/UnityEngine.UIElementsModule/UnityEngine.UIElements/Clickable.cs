using System;

namespace UnityEngine.UIElements;

public class Clickable : PointerManipulator
{
	private readonly long m_Delay;

	private readonly long m_Interval;

	private IVisualElementScheduledItem m_Repeater;

	protected bool active { get; set; }

	public Vector2 lastMousePosition { get; private set; }

	public event Action<EventBase> clickedWithEventInfo;

	public event Action clicked;

	public Clickable(Action handler, long delay, long interval)
		: this(handler)
	{
		m_Delay = delay;
		m_Interval = interval;
		active = false;
	}

	public Clickable(Action<EventBase> handler)
	{
		this.clickedWithEventInfo = handler;
		base.activators.Add(new ManipulatorActivationFilter
		{
			button = MouseButton.LeftMouse
		});
	}

	public Clickable(Action handler)
	{
		this.clicked = handler;
		base.activators.Add(new ManipulatorActivationFilter
		{
			button = MouseButton.LeftMouse
		});
		active = false;
	}

	private void OnTimer(TimerState timerState)
	{
		if ((this.clicked != null || this.clickedWithEventInfo != null) && IsRepeatable())
		{
			if (base.target.ContainsPoint(lastMousePosition))
			{
				Invoke(null);
				base.target.pseudoStates |= PseudoStates.Active;
			}
			else
			{
				base.target.pseudoStates &= ~PseudoStates.Active;
			}
		}
	}

	private bool IsRepeatable()
	{
		return m_Delay > 0 || m_Interval > 0;
	}

	protected override void RegisterCallbacksOnTarget()
	{
		base.target.RegisterCallback<MouseDownEvent>(OnMouseDown);
		base.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
		base.target.RegisterCallback<MouseUpEvent>(OnMouseUp);
	}

	protected override void UnregisterCallbacksFromTarget()
	{
		base.target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
		base.target.UnregisterCallback<MouseMoveEvent>(OnMouseMove);
		base.target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
	}

	protected void Invoke(EventBase evt)
	{
		this.clicked?.Invoke();
		this.clickedWithEventInfo?.Invoke(evt);
	}

	protected void OnMouseDown(MouseDownEvent evt)
	{
		if (CanStartManipulation(evt))
		{
			ProcessDownEvent(evt, evt.localMousePosition, PointerId.mousePointerId);
		}
	}

	protected void OnMouseMove(MouseMoveEvent evt)
	{
		if (active)
		{
			ProcessMoveEvent(evt, evt.localMousePosition);
		}
	}

	protected void OnMouseUp(MouseUpEvent evt)
	{
		if (active && CanStopManipulation(evt))
		{
			ProcessUpEvent(evt, evt.localMousePosition, PointerId.mousePointerId);
		}
	}

	internal void SimulateSingleClick(EventBase evt, int delayMs = 100)
	{
		base.target.pseudoStates |= PseudoStates.Active;
		base.target.schedule.Execute((Action)delegate
		{
			base.target.pseudoStates &= ~PseudoStates.Active;
		}).ExecuteLater(delayMs);
		Invoke(evt);
	}

	protected virtual void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId)
	{
		active = true;
		base.target.CapturePointer(pointerId);
		if (!(evt is IPointerEvent))
		{
			base.target.panel.ProcessPointerCapture(PointerId.mousePointerId);
		}
		lastMousePosition = localPosition;
		if (IsRepeatable())
		{
			if (base.target.ContainsPoint(localPosition))
			{
				Invoke(evt);
			}
			if (m_Repeater == null)
			{
				m_Repeater = base.target.schedule.Execute(OnTimer).Every(m_Interval).StartingIn(m_Delay);
			}
			else
			{
				m_Repeater.ExecuteLater(m_Delay);
			}
		}
		base.target.pseudoStates |= PseudoStates.Active;
		evt.StopImmediatePropagation();
	}

	protected virtual void ProcessMoveEvent(EventBase evt, Vector2 localPosition)
	{
		lastMousePosition = localPosition;
		if (base.target.ContainsPoint(localPosition))
		{
			base.target.pseudoStates |= PseudoStates.Active;
		}
		else
		{
			base.target.pseudoStates &= ~PseudoStates.Active;
		}
		evt.StopPropagation();
	}

	protected virtual void ProcessUpEvent(EventBase evt, Vector2 localPosition, int pointerId)
	{
		active = false;
		base.target.ReleasePointer(pointerId);
		if (!(evt is IPointerEvent))
		{
			base.target.panel.ProcessPointerCapture(PointerId.mousePointerId);
		}
		base.target.pseudoStates &= ~PseudoStates.Active;
		if (IsRepeatable())
		{
			m_Repeater?.Pause();
		}
		else if (base.target.ContainsPoint(localPosition))
		{
			Invoke(evt);
		}
		evt.StopPropagation();
	}
}
