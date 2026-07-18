using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NoDragScrollRect : MonoBehaviour, IEndDragHandler, IEventSystemHandler, IBeginDragHandler
{
	public ScrollRect ScrollRect;

	public void OnBeginDrag(PointerEventData data)
	{
		ScrollRect.StopMovement();
		ScrollRect.enabled = false;
	}

	public void OnEndDrag(PointerEventData data)
	{
		ScrollRect.enabled = true;
	}
}
