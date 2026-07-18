namespace UnityEngine.UIElements;

public sealed class ClickEvent : PointerEventBase<ClickEvent>
{
	internal static ClickEvent GetPooled(PointerUpEvent pointerEvent, int clickCount)
	{
		ClickEvent clickEvent = PointerEventBase<ClickEvent>.GetPooled((IPointerEvent)pointerEvent);
		clickEvent.clickCount = clickCount;
		return clickEvent;
	}
}
