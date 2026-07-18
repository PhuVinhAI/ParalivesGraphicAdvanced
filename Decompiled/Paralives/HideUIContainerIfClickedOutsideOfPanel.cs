using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class HideUIContainerIfClickedOutsideOfPanel : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	public UIContainer UIContainer;

	public RectTransform PanelRectTransform;

	public UnityEvent AdditionalEvent;

	public bool AllowLeftClick;

	public bool AllowRightClick;

	public bool AllowMiddleClick;

	public void OnPointerDown(PointerEventData eventData)
	{
		if (!RectTransformUtility.RectangleContainsScreenPoint(PanelRectTransform, eventData.position, eventData.pressEventCamera) && ((eventData.button == PointerEventData.InputButton.Left && !AllowLeftClick) || (eventData.button == PointerEventData.InputButton.Right && !AllowRightClick) || (eventData.button == PointerEventData.InputButton.Middle && !AllowMiddleClick)))
		{
			if (UIContainer != null)
			{
				UIContainer.Hide();
			}
			if (AdditionalEvent != null)
			{
				AdditionalEvent.Invoke();
			}
		}
	}
}
