using Setting;
using UnityEngine;

public class RectTransformPlacement : MonoBehaviour
{
	public RectTransform PanelRectTransform;

	[Header("Optional")]
	[UnityEngine.Tooltip("Optional. If true, it will use the lossyScale of the parent instead of the lossyScale of the PanelRectTransform. Useful when the PanelRectTransform's scale is animated when shown.")]
	public bool UseLossyScaleOfParent;

	[Header("Optional. Will use whole canvas otherwise")]
	[UnityEngine.Tooltip("Optional. If provided, will make sure that the placed RectTransform stays within the bounds of this BoundsToStayIn RectTransform.")]
	public RectTransform BoundsToStayIn;

	public void Place(RectTransform sourceRectTransform, float sourceRectOffsetRatio = 0f, float panelRectOffsetRatio = 0f, float padding = 15f, bool placeVertically = false, bool switchDefaultDirection = false)
	{
		RectTransform rectTransform = ((BoundsToStayIn == null) ? GetComponentInParent<UIManager>().GetComponent<RectTransform>() : BoundsToStayIn);
		(Vector3, Vector3, Vector3, Vector3) rectTransformCorner = GetRectTransformCorner(rectTransform);
		padding *= Settings.Get<Accessibility>().UIScale * 0.01f;
		(Vector3 bottomLeft, Vector3 topLeft, Vector3 topRight, Vector3 bottomRight) sourceRectCorners = GetRectTransformCorner(sourceRectTransform);
		Vector3 lossyScale = 0.5f * ((UseLossyScaleOfParent && PanelRectTransform.parent != null) ? PanelRectTransform.parent.lossyScale : PanelRectTransform.lossyScale);
		if (sourceRectTransform != null)
		{
			if (placeVertically)
			{
				if (switchDefaultDirection)
				{
					SetPositionBottom();
					if (GetRectTransformCorner(PanelRectTransform).bottomLeft.y < rectTransformCorner.Item1.y)
					{
						SetPositionTop();
					}
				}
				else
				{
					SetPositionTop();
					if (GetRectTransformCorner(PanelRectTransform).topLeft.y > rectTransformCorner.Item2.y)
					{
						SetPositionBottom();
					}
				}
			}
			else if (switchDefaultDirection)
			{
				SetPositionLeft();
				if (GetRectTransformCorner(PanelRectTransform).topLeft.x < rectTransformCorner.Item2.x)
				{
					SetPositionRight();
				}
			}
			else
			{
				SetPositionRight();
				if (GetRectTransformCorner(PanelRectTransform).topRight.x > rectTransformCorner.Item3.x)
				{
					SetPositionLeft();
				}
			}
		}
		(Vector3, Vector3, Vector3, Vector3) rectTransformCorner2 = GetRectTransformCorner(PanelRectTransform);
		if (rectTransformCorner2.Item1.x < rectTransformCorner.Item1.x)
		{
			PanelRectTransform.position += new Vector3(rectTransformCorner.Item1.x - rectTransformCorner2.Item1.x + padding, 0f);
		}
		else if (rectTransformCorner2.Item3.x > rectTransformCorner.Item3.x)
		{
			PanelRectTransform.position += new Vector3(0f - (rectTransformCorner2.Item3.x - rectTransformCorner.Item3.x) - padding, 0f);
		}
		rectTransformCorner2 = GetRectTransformCorner(PanelRectTransform);
		if (rectTransformCorner2.Item4.y < rectTransformCorner.Item4.y)
		{
			PanelRectTransform.position += new Vector3(0f, rectTransformCorner.Item4.y - rectTransformCorner2.Item4.y + padding);
		}
		else if (rectTransformCorner2.Item3.y > rectTransformCorner.Item3.y)
		{
			PanelRectTransform.position += new Vector3(0f, 0f - (rectTransformCorner2.Item3.y - rectTransformCorner.Item3.y) - padding);
		}
		void SetPositionBottom()
		{
			PanelRectTransform.position = Vector3.Lerp(sourceRectCorners.bottomLeft, sourceRectCorners.bottomRight, sourceRectOffsetRatio) + new Vector3((0f - PanelRectTransform.sizeDelta.x) * lossyScale.x + PanelRectTransform.sizeDelta.x * panelRectOffsetRatio, 0f) - new Vector3(0f, PanelRectTransform.sizeDelta.y * lossyScale.y + padding);
		}
		void SetPositionLeft()
		{
			PanelRectTransform.position = Vector3.Lerp(sourceRectCorners.topLeft, sourceRectCorners.bottomLeft, sourceRectOffsetRatio) - new Vector3(PanelRectTransform.sizeDelta.x * lossyScale.x + padding, 0f) + new Vector3(0f, (0f - PanelRectTransform.sizeDelta.y) * lossyScale.y + PanelRectTransform.sizeDelta.y * panelRectOffsetRatio);
		}
		void SetPositionRight()
		{
			PanelRectTransform.position = Vector3.Lerp(sourceRectCorners.topRight, sourceRectCorners.bottomRight, sourceRectOffsetRatio) + new Vector3(PanelRectTransform.sizeDelta.x * lossyScale.x + padding, 0f) + new Vector3(0f, (0f - PanelRectTransform.sizeDelta.y) * lossyScale.y + PanelRectTransform.sizeDelta.y * panelRectOffsetRatio);
		}
		void SetPositionTop()
		{
			PanelRectTransform.position = Vector3.Lerp(sourceRectCorners.topLeft, sourceRectCorners.topRight, sourceRectOffsetRatio) + new Vector3((0f - PanelRectTransform.sizeDelta.x) * lossyScale.x + PanelRectTransform.sizeDelta.x * panelRectOffsetRatio, 0f) + new Vector3(0f, PanelRectTransform.sizeDelta.y * lossyScale.y + padding);
		}
	}

	private (Vector3 bottomLeft, Vector3 topLeft, Vector3 topRight, Vector3 bottomRight) GetRectTransformCorner(RectTransform rectTransform)
	{
		if (rectTransform == null)
		{
			return (bottomLeft: Vector3.zero, topLeft: Vector3.zero, topRight: Vector3.zero, bottomRight: Vector3.zero);
		}
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		return (bottomLeft: array[0], topLeft: array[1], topRight: array[2], bottomRight: array[3]);
	}
}
