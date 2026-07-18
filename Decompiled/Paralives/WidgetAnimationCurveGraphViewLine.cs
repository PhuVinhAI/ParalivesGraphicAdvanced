using UnityEngine;

public class WidgetAnimationCurveGraphViewLine : MonoBehaviour
{
	public RectTransform RectTransform;

	public Vector3 LocalPositionKey1 { get; set; }

	public Vector3 LocalPositionKey2 { get; set; }

	public void Init(ParaAnimationCurve paraAnimationCurve, int keyIndex, Rect _viewBounds)
	{
		Vector2 vector = new Vector2(Remap(paraAnimationCurve.CachedCurve[keyIndex].x, _viewBounds.xMin, _viewBounds.xMax, 0f, 1f), Remap(paraAnimationCurve.CachedCurve[keyIndex].y, _viewBounds.yMin, _viewBounds.yMax, 0f, 1f));
		Vector2 vector2 = new Vector2(Remap(paraAnimationCurve.CachedCurve[keyIndex + 1].x, _viewBounds.xMin, _viewBounds.xMax, 0f, 1f), Remap(paraAnimationCurve.CachedCurve[keyIndex + 1].y, _viewBounds.yMin, _viewBounds.yMax, 0f, 1f));
		RectTransform.anchorMin = vector;
		RectTransform.anchorMax = vector;
		LocalPositionKey1 = RectTransform.localPosition;
		RectTransform.anchorMin = vector2;
		RectTransform.anchorMax = vector2;
		LocalPositionKey2 = RectTransform.localPosition;
		Vector2 vector3 = Vector2.Lerp(vector, vector2, 0.5f);
		RectTransform.anchorMin = vector3;
		RectTransform.anchorMax = vector3;
		float num = Vector2.Distance(LocalPositionKey1, LocalPositionKey2);
		RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
		if (num > 0f)
		{
			RectTransform.localEulerAngles = new Vector3(0f, 0f, AngleBetweenTwoPositions(LocalPositionKey1, LocalPositionKey2));
		}
		static float AngleBetweenTwoPositions(Vector2 vec1, Vector2 vec2)
		{
			return 57.29578f * Mathf.Atan2(vec2.y - vec1.y, vec2.x - vec1.x);
		}
		static float Remap(float value, float from1, float to1, float from2, float to2)
		{
			float num2 = to1 - from1;
			if (num2 == 0f)
			{
				return 0f;
			}
			return (value - from1) / num2 * (to2 - from2) + from2;
		}
	}
}
