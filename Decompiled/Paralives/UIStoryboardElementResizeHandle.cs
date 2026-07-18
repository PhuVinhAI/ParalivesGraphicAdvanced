using UnityEngine.EventSystems;

public class UIStoryboardElementResizeHandle : ParaButton, IPointerDownHandler, IEventSystemHandler
{
	public UIStoryboardElement StoryboardElement;

	public bool IsRightHandle;

	public override void OnPointerDown(PointerEventData eventData)
	{
		base.OnPointerDown(eventData);
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			StoryboardElement.StartDragToResize(IsRightHandle);
		}
	}

	protected override void OnRightClick()
	{
		StoryboardElement.OpenContextualMenu();
	}
}
