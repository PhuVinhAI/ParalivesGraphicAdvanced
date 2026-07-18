using UnityEngine;
using UnityEngine.UI;

public class WidgetAnimationCurveGraphViewKeyHandle : MonoBehaviour
{
	public RectTransform RectTransform;

	public Image ImageHandle;

	public Sprite SpriteHandleDefault;

	public Sprite SpriteHandleInDrag;

	public Vector3 ScaleDefault;

	public Vector3 ScaleHovered;

	public int KeyIndex { get; set; }

	public bool IsIn { get; set; }

	public void UpdateIsHoveredVisual(bool isHovered)
	{
		RectTransform.localScale = (isHovered ? ScaleHovered : ScaleDefault);
	}

	public void UpdateIsDraggingVisual(bool isDragging)
	{
		ImageHandle.sprite = (isDragging ? SpriteHandleInDrag : SpriteHandleDefault);
	}
}
