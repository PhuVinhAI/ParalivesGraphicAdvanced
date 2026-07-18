namespace UnityEngine.UIElements;

internal class EventInterpreter : IEventInterpreter
{
	internal static readonly EventInterpreter s_Instance = new EventInterpreter();

	public virtual bool IsActivationEvent(EventBase evt)
	{
		if (evt.eventTypeId == EventBase<KeyDownEvent>.TypeId())
		{
			KeyDownEvent keyDownEvent = (KeyDownEvent)evt;
			return keyDownEvent.keyCode == KeyCode.KeypadEnter || keyDownEvent.keyCode == KeyCode.Return;
		}
		return false;
	}

	public virtual bool IsCancellationEvent(EventBase evt)
	{
		if (evt.eventTypeId == EventBase<KeyDownEvent>.TypeId())
		{
			KeyDownEvent keyDownEvent = (KeyDownEvent)evt;
			return keyDownEvent.keyCode == KeyCode.Escape;
		}
		return false;
	}

	public virtual bool IsNavigationEvent(EventBase evt, out NavigationDirection direction)
	{
		if (evt.eventTypeId == EventBase<KeyDownEvent>.TypeId())
		{
			return (direction = GetNavigationDirection((KeyDownEvent)evt)) != NavigationDirection.None;
		}
		direction = NavigationDirection.None;
		return false;
	}

	private NavigationDirection GetNavigationDirection(KeyDownEvent keyDownEvent)
	{
		return keyDownEvent.keyCode switch
		{
			KeyCode.Tab => Shift() ? NavigationDirection.Previous : NavigationDirection.Next, 
			KeyCode.LeftArrow => NavigationDirection.Left, 
			KeyCode.RightArrow => NavigationDirection.Right, 
			KeyCode.UpArrow => NavigationDirection.Up, 
			KeyCode.DownArrow => NavigationDirection.Down, 
			KeyCode.PageUp => NavigationDirection.PageUp, 
			KeyCode.PageDown => NavigationDirection.PageDown, 
			KeyCode.Home => NavigationDirection.Home, 
			KeyCode.End => NavigationDirection.End, 
			_ => NavigationDirection.None, 
		};
		bool Shift()
		{
			return (keyDownEvent.modifiers & EventModifiers.Shift) != 0;
		}
	}
}
