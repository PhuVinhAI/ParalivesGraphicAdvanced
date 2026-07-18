using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollRectMouseWheelElement : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
	private ScrollRect _scrollRect;

	private void Awake()
	{
		_scrollRect = base.transform.GetComponentInParent<ScrollRect>();
	}

	public void OnScroll(PointerEventData data)
	{
		_scrollRect.OnScroll(data);
	}
}
