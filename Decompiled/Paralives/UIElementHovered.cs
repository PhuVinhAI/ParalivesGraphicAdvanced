using UnityEngine;
using UnityEngine.EventSystems;

public class UIElementHovered : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public bool IsHovered { get; set; }

	public void OnPointerExit(PointerEventData eventData)
	{
		IsHovered = false;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		IsHovered = true;
	}
}
