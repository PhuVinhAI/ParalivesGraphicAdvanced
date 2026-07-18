using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class WidgetAnimationCurveGraphView : MonoBehaviour
{
	[Header("References")]
	public RectTransform BoundsRectTransform;

	public WidgetAnimationCurveGraphViewKey GraphKeyModel;

	public WidgetAnimationCurveGraphViewLine GraphLineModel;

	public WidgetAnimationCurveGraphViewGraduation HorizontalGraduationModel;

	public WidgetAnimationCurveGraphViewGraduation VerticalGraduationModel;

	public WidgetAnimationCurveGraphViewKeyHandle KeyHandleModel;

	public WidgetAnimationCurveGraphViewKeyHandleLine KeyHandleLineModel;

	public RectTransform NewKeyOnLinePreview;

	public RectTransform SelectionRectangle;

	[Header("Panel Edit Keys")]
	public GameObject PanelEditKeys;

	public RectTransformPlacement PanelEditKeysPanelPlacement;

	public TMP_InputField InputFieldTime;

	public TMP_InputField InputFieldValue;

	[Header("Multi Edit Rectangle")]
	public RectTransform MultiEditRectangle;

	public RectTransform MultiEditRectangleResizeUp;

	public RectTransform MultiEditRectangleResizeDown;

	public RectTransform MultiEditRectangleResizeLeft;

	public RectTransform MultiEditRectangleResizeRight;

	public Image MultiEditRectangleResizeUpImage;

	public Image MultiEditRectangleResizeDownImage;

	public Image MultiEditRectangleResizeLeftImage;

	public Image MultiEditRectangleResizeRightImage;

	public Color MultiEditRectangleResizeDefaultColor;

	public Color MultiEditRectangleResizeHoveredColor;

	[Header("Options")]
	public bool CanEditCurve;

	public float2 PaddingInPercent;

	private Rect _viewBounds = new Rect(Vector2.zero, Vector2.one);

	private List<WidgetAnimationCurveGraphViewKey> _currentKeys = new List<WidgetAnimationCurveGraphViewKey>();

	private List<WidgetAnimationCurveGraphViewLine> _currentLines = new List<WidgetAnimationCurveGraphViewLine>();

	private List<WidgetAnimationCurveGraphViewGraduation> _currentHorizontalGraduations = new List<WidgetAnimationCurveGraphViewGraduation>();

	private List<WidgetAnimationCurveGraphViewGraduation> _currentVerticalGraduations = new List<WidgetAnimationCurveGraphViewGraduation>();

	private List<WidgetAnimationCurveGraphViewKeyHandle> _currentKeyHandles = new List<WidgetAnimationCurveGraphViewKeyHandle>();

	private List<WidgetAnimationCurveGraphViewKeyHandleLine> _currentKeyHandleLines = new List<WidgetAnimationCurveGraphViewKeyHandleLine>();

	private List<int> _selectedKeyIndexes = new List<int>();

	private UIFloatingTextItem _uiFloatingTextItem;

	private int _lastFrameSelectedContextMenuItem;

	private bool _isDraggingKeys;

	private float _keyDragCursorStartTime;

	private float _keyDragCursorStartValue;

	private List<(float, float)> _keyValuesAtStartOfDrag = new List<(float, float)>();

	private bool _isDraggingView;

	private float _viewDragCursorStartTime;

	private float _viewDragCursorStartValue;

	private bool _isInKeyHandleDrag;

	private int _keyIndexOfKeyHandleInDrag;

	private WidgetAnimationCurveGraphViewKeyHandle _keyHandleInDrag;

	private bool _keyHandleInDragIsIn;

	private bool _isDraggingSelectionRectangle;

	private float _selectionRectangleStartDragTime;

	private float _selectionRectangleStartDragValue;

	private List<int> _selectionRectangleSelectedKeyIndexesAtStartOfDrag = new List<int>();

	private bool _inMultiEditRectangleResizeDragUp;

	private bool _inMultiEditRectangleResizeDragDown;

	private bool _inMultiEditRectangleResizeDragLeft;

	private bool _inMultiEditRectangleResizeDragRight;

	private float _multiEditRectangleResizeCursorTimeAtDragStart;

	private float _multiEditRectangleResizeCursorValueAtDragStart;

	private Rect _keysRectBeforeMultiEditDrag;

	private List<Vector2> _keysTimeAndValueRatioBeforeMultiEditDrag = new List<Vector2>();

	private Camera _cachedWorldCamera;

	private bool InMultiEditRectangleDrag
	{
		get
		{
			if (!_inMultiEditRectangleResizeDragUp && !_inMultiEditRectangleResizeDragDown && !_inMultiEditRectangleResizeDragLeft)
			{
				return _inMultiEditRectangleResizeDragRight;
			}
			return true;
		}
	}

	public ParaAnimationCurve ParaAnimationCurve { get; set; }

	public ParaAnimationCurveSetter ParaAnimationCurveSetter { get; set; }

	public bool IsShiftKeyPressed
	{
		get
		{
			if (!Input.GetKey(KeyCode.LeftShift))
			{
				return Input.GetKey(KeyCode.RightShift);
			}
			return true;
		}
	}

	public bool IsControlOrCommandKeyPresed
	{
		get
		{
			if (!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl) && !Input.GetKey(KeyCode.LeftCommand))
			{
				return Input.GetKey(KeyCode.RightCommand);
			}
			return true;
		}
	}

	public Camera WorldCamera
	{
		get
		{
			if (_cachedWorldCamera == null)
			{
				_cachedWorldCamera = GetComponentInParent<Canvas>().worldCamera;
			}
			return _cachedWorldCamera;
		}
	}

	private void Awake()
	{
		GraphKeyModel.gameObject.SetActive(value: false);
		GraphLineModel.gameObject.SetActive(value: false);
		SelectionRectangle.gameObject.SetActive(value: false);
		PanelEditKeys.SetActive(value: false);
		MultiEditRectangle.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		if (ParaAnimationCurve != null && ParaAnimationCurve.Keys != null)
		{
			ParaAnimationCurve.RefreshCachedAnimationCurve();
			UpdateKeys();
			UpdateLines();
			UpdateKeyHandlesAndKeyHandleLines();
			UpdateGraduation(isHorizontal: true);
			UpdateGraduation(isHorizontal: false);
			UpdateViewDrag();
			UpdateKeyHandleDrag();
			UpdateMultiEditRectangleResizeDrag();
			UpdateNewKeyOnLinePreview();
			UpdateKeyDrag();
			UpdateSelectionRectangle();
			UpdateMultiEditRectanglePosition();
			UpdateZoom();
			UpdateVisualOfSelectedKeys();
			UpdateDeleteSelectedKeys();
			UpdateRightClick();
		}
	}

	public void SetViewBoundsToAnimationCurveBounds()
	{
		if (ParaAnimationCurve != null)
		{
			_viewBounds = ParaAnimationCurve.GetCurveBounds();
			if (_viewBounds.width == 0f)
			{
				_viewBounds.xMin -= 0.5f;
				_viewBounds.xMax += 0.5f;
			}
			if (_viewBounds.height == 0f)
			{
				_viewBounds.yMin -= 0.5f;
				_viewBounds.yMax += 0.5f;
			}
			Vector2 vector = new Vector2(_viewBounds.width * PaddingInPercent.x, _viewBounds.height * PaddingInPercent.y);
			_viewBounds.xMin -= vector.x;
			_viewBounds.xMax += vector.x;
			_viewBounds.yMin -= vector.y;
			_viewBounds.yMax += vector.y;
		}
	}

	private bool IsMouseCursorInPanel()
	{
		return RectTransformUtility.RectangleContainsScreenPoint(BoundsRectTransform, Input.mousePosition, WorldCamera);
	}

	private void UpdateKeys()
	{
		while (_currentKeys.Count > ParaAnimationCurve.Keys.Length)
		{
			UnityEngine.Object.Destroy(_currentKeys[ParaAnimationCurve.Keys.Length].gameObject);
			_currentKeys.RemoveAt(ParaAnimationCurve.Keys.Length);
		}
		for (int i = 0; i < ParaAnimationCurve.Keys.Length; i++)
		{
			WidgetAnimationCurveGraphViewKey widgetAnimationCurveGraphViewKey = null;
			if (i < _currentKeys.Count)
			{
				widgetAnimationCurveGraphViewKey = _currentKeys[i];
			}
			else
			{
				widgetAnimationCurveGraphViewKey = UnityEngine.Object.Instantiate(GraphKeyModel, GraphKeyModel.transform.parent);
				widgetAnimationCurveGraphViewKey.gameObject.SetActive(value: true);
				widgetAnimationCurveGraphViewKey.WidgetAnimationCurveGraphView = this;
				_currentKeys.Add(widgetAnimationCurveGraphViewKey);
			}
			ParaKeyframe paraKeyframe = ParaAnimationCurve.Keys[i];
			Vector2 vector = new Vector2(paraKeyframe.Time.Remap(_viewBounds.xMin, _viewBounds.xMax, 0f, 1f), paraKeyframe.Value.Remap(_viewBounds.yMin, _viewBounds.yMax, 0f, 1f));
			widgetAnimationCurveGraphViewKey.KeyIndex = i;
			widgetAnimationCurveGraphViewKey.RectTransform.anchorMin = vector;
			widgetAnimationCurveGraphViewKey.RectTransform.anchorMax = vector;
		}
	}

	private void UpdateLines()
	{
		int num = ParaAnimationCurve.CachedCurve.Length;
		int num2 = Mathf.Max(0, num - 1);
		while (_currentLines.Count > num2)
		{
			UnityEngine.Object.Destroy(_currentLines[num2].gameObject);
			_currentLines.RemoveAt(num2);
		}
		for (int i = 0; i < num2; i++)
		{
			WidgetAnimationCurveGraphViewLine widgetAnimationCurveGraphViewLine = null;
			if (i < _currentLines.Count)
			{
				widgetAnimationCurveGraphViewLine = _currentLines[i];
			}
			else
			{
				widgetAnimationCurveGraphViewLine = UnityEngine.Object.Instantiate(GraphLineModel, GraphLineModel.transform.parent);
				widgetAnimationCurveGraphViewLine.gameObject.SetActive(value: true);
				_currentLines.Add(widgetAnimationCurveGraphViewLine);
			}
			widgetAnimationCurveGraphViewLine.Init(ParaAnimationCurve, i, _viewBounds);
		}
	}

	private void UpdateKeyHandlesAndKeyHandleLines()
	{
		int keyHandlesUsed;
		if (CanEditCurve)
		{
			keyHandlesUsed = 0;
			for (int i = 0; i < ParaAnimationCurve.Keys.Length; i++)
			{
				CreateHandle(isInHandle: true, i);
				CreateHandle(isInHandle: false, i);
			}
			while (_currentKeyHandles.Count > keyHandlesUsed)
			{
				UnityEngine.Object.Destroy(_currentKeyHandles[keyHandlesUsed].gameObject);
				_currentKeyHandles.RemoveAt(keyHandlesUsed);
			}
			while (_currentKeyHandleLines.Count > keyHandlesUsed)
			{
				UnityEngine.Object.Destroy(_currentKeyHandleLines[keyHandlesUsed].gameObject);
				_currentKeyHandleLines.RemoveAt(keyHandlesUsed);
			}
		}
		static float AngleBetweenTwoPositions(Vector2 vec1, Vector2 vec2)
		{
			return 57.29578f * Mathf.Atan2(vec2.y - vec1.y, vec2.x - vec1.x);
		}
		void CreateHandle(bool isInHandle, int keyIndex)
		{
			if (!(keyIndex == 0 && isInHandle) && (keyIndex != ParaAnimationCurve.Keys.Length - 1 || isInHandle) && _selectedKeyIndexes.Contains(keyIndex))
			{
				ParaKeyframe paraKeyframe = ParaAnimationCurve.Keys[keyIndex];
				Vector2 vector = new Vector2(paraKeyframe.Time.Remap(_viewBounds.xMin, _viewBounds.xMax, BoundsRectTransform.rect.width * -0.5f, BoundsRectTransform.rect.width * 0.5f), paraKeyframe.Value.Remap(_viewBounds.yMin, _viewBounds.yMax, BoundsRectTransform.rect.height * -0.5f, BoundsRectTransform.rect.height * 0.5f));
				Vector2 vector2;
				if (isInHandle && paraKeyframe.InTangent == 0f)
				{
					vector2 = Vector2.left;
				}
				else if (!isInHandle && paraKeyframe.OutTangent == 0f)
				{
					vector2 = Vector2.right;
				}
				else
				{
					float num = _viewBounds.width / _viewBounds.height;
					float time = paraKeyframe.Time;
					float num2 = (isInHandle ? (paraKeyframe.Time * 0.9999f) : (paraKeyframe.Time * 1.0001f));
					if (num2 == 0f)
					{
						num2 += 0.0001f;
					}
					float y = ParaAnimationCurve.Evaluate(time, preciseMode: true) * num;
					float y2 = ParaAnimationCurve.Evaluate(num2, preciseMode: true) * num;
					vector2 = new Vector2(num2, y2) - new Vector2(time, y);
				}
				float num3 = 64f;
				if (isInHandle && (paraKeyframe.WeightedMode == WeightedMode.Both || paraKeyframe.WeightedMode == WeightedMode.In))
				{
					ParaKeyframe neighborKeyFrame = GetNeighborKeyFrame(paraKeyframe, previous: true);
					Vector2 vector3 = new Vector2(neighborKeyFrame.Time.Remap(_viewBounds.xMin, _viewBounds.xMax, BoundsRectTransform.rect.width * -0.5f, BoundsRectTransform.rect.width * 0.5f), neighborKeyFrame.Value.Remap(_viewBounds.yMin, _viewBounds.yMax, BoundsRectTransform.rect.height * -0.5f, BoundsRectTransform.rect.height * 0.5f));
					float num4 = paraKeyframe.InWeight * (vector.x - vector3.x);
					float num5 = Vector2.Angle(Vector2.right, vector2.normalized);
					float f = Mathf.Tan((float)Math.PI / 180f * num5) * num4;
					num3 = Mathf.Sqrt(Mathf.Pow(num4, 2f) + Mathf.Pow(f, 2f));
				}
				else if (!isInHandle && (paraKeyframe.WeightedMode == WeightedMode.Both || paraKeyframe.WeightedMode == WeightedMode.Out))
				{
					ParaKeyframe neighborKeyFrame2 = GetNeighborKeyFrame(paraKeyframe, previous: false);
					Vector2 vector4 = new Vector2(neighborKeyFrame2.Time.Remap(_viewBounds.xMin, _viewBounds.xMax, BoundsRectTransform.rect.width * -0.5f, BoundsRectTransform.rect.width * 0.5f), neighborKeyFrame2.Value.Remap(_viewBounds.yMin, _viewBounds.yMax, BoundsRectTransform.rect.height * -0.5f, BoundsRectTransform.rect.height * 0.5f));
					float num6 = paraKeyframe.OutWeight * (vector4.x - vector.x);
					float num7 = Vector2.Angle(Vector2.right, vector2.normalized);
					float f2 = Mathf.Tan((float)Math.PI / 180f * num7) * num6;
					num3 = Mathf.Sqrt(Mathf.Pow(num6, 2f) + Mathf.Pow(f2, 2f));
				}
				Vector2 vector5 = vector + vector2.normalized * num3;
				WidgetAnimationCurveGraphViewKeyHandle widgetAnimationCurveGraphViewKeyHandle = null;
				if (keyHandlesUsed < _currentKeyHandles.Count)
				{
					widgetAnimationCurveGraphViewKeyHandle = _currentKeyHandles[keyHandlesUsed];
				}
				else
				{
					widgetAnimationCurveGraphViewKeyHandle = UnityEngine.Object.Instantiate(KeyHandleModel, KeyHandleModel.transform.parent);
					widgetAnimationCurveGraphViewKeyHandle.gameObject.SetActive(value: true);
					_currentKeyHandles.Add(widgetAnimationCurveGraphViewKeyHandle);
				}
				widgetAnimationCurveGraphViewKeyHandle.KeyIndex = keyIndex;
				widgetAnimationCurveGraphViewKeyHandle.IsIn = isInHandle;
				widgetAnimationCurveGraphViewKeyHandle.RectTransform.localPosition = vector5;
				WidgetAnimationCurveGraphViewKeyHandleLine widgetAnimationCurveGraphViewKeyHandleLine = null;
				if (keyHandlesUsed < _currentKeyHandleLines.Count)
				{
					widgetAnimationCurveGraphViewKeyHandleLine = _currentKeyHandleLines[keyHandlesUsed];
				}
				else
				{
					widgetAnimationCurveGraphViewKeyHandleLine = UnityEngine.Object.Instantiate(KeyHandleLineModel, KeyHandleLineModel.transform.parent);
					widgetAnimationCurveGraphViewKeyHandleLine.gameObject.SetActive(value: true);
					_currentKeyHandleLines.Add(widgetAnimationCurveGraphViewKeyHandleLine);
				}
				widgetAnimationCurveGraphViewKeyHandleLine.RectTransform.localPosition = Vector2.Lerp(vector, vector5, 0.5f);
				float num8 = Vector2.Distance(vector, vector5);
				widgetAnimationCurveGraphViewKeyHandleLine.RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num8);
				if (num8 > 0f)
				{
					widgetAnimationCurveGraphViewKeyHandleLine.RectTransform.localEulerAngles = new Vector3(0f, 0f, AngleBetweenTwoPositions(vector, vector5));
				}
				keyHandlesUsed++;
			}
		}
	}

	private ParaKeyframe GetNeighborKeyFrame(ParaKeyframe current, bool previous)
	{
		ParaKeyframe paraKeyframe = null;
		for (int i = 0; i < ParaAnimationCurve.Keys.Length; i++)
		{
			ParaKeyframe paraKeyframe2 = ParaAnimationCurve.Keys[i];
			if (previous && paraKeyframe2.Time < current.Time && (paraKeyframe == null || paraKeyframe2.Time > paraKeyframe.Time))
			{
				paraKeyframe = paraKeyframe2;
			}
			else if (!previous && paraKeyframe2.Time > current.Time && (paraKeyframe == null || paraKeyframe2.Time < paraKeyframe.Time))
			{
				paraKeyframe = paraKeyframe2;
			}
		}
		return paraKeyframe;
	}

	private void UpdateGraduation(bool isHorizontal)
	{
		float rangeStart;
		float rangeEnd;
		float range;
		List<WidgetAnimationCurveGraphViewGraduation> currentGraduations;
		int totalItemUsed;
		int recursionCount;
		if (CanEditCurve)
		{
			rangeStart = (isHorizontal ? _viewBounds.xMin : _viewBounds.yMin);
			rangeEnd = (isHorizontal ? _viewBounds.xMax : _viewBounds.yMax);
			range = rangeEnd - rangeStart;
			currentGraduations = (isHorizontal ? _currentHorizontalGraduations : _currentVerticalGraduations);
			totalItemUsed = 0;
			recursionCount = 0;
			CreateGraduationAtIntervalRecursive(0.005f, 0.01f, 0.05f);
			while (currentGraduations.Count > totalItemUsed)
			{
				UnityEngine.Object.Destroy(currentGraduations[totalItemUsed].gameObject);
				currentGraduations.RemoveAt(totalItemUsed);
			}
		}
		void CreateGraduationAtIntervalRecursive(float previousInterval, float currentInterval, float nextInterval)
		{
			if (!(range / currentInterval < 0.2f) && !(currentInterval > 1000000f))
			{
				float num = (isHorizontal ? BoundsRectTransform.rect.size.x : BoundsRectTransform.rect.size.y) / (range / currentInterval);
				float num2 = 20f;
				float num3 = 40f;
				if (num > num2)
				{
					float alphaMultiplier = 1f;
					if (num < num3)
					{
						alphaMultiplier = Mathf.InverseLerp(num2, num3, num);
					}
					bool showText = ShouldShowTextScore(currentInterval) < ShouldShowTextScore(previousInterval) && ShouldShowTextScore(currentInterval) < ShouldShowTextScore(nextInterval);
					for (float num4 = RoundToInterval(rangeStart, currentInterval); num4 <= RoundToInterval(rangeEnd, currentInterval); num4 += currentInterval)
					{
						WidgetAnimationCurveGraphViewGraduation widgetAnimationCurveGraphViewGraduation = null;
						if (totalItemUsed < currentGraduations.Count)
						{
							widgetAnimationCurveGraphViewGraduation = currentGraduations[totalItemUsed];
						}
						else
						{
							WidgetAnimationCurveGraphViewGraduation obj = (isHorizontal ? HorizontalGraduationModel : VerticalGraduationModel);
							widgetAnimationCurveGraphViewGraduation = UnityEngine.Object.Instantiate(obj, obj.transform.parent);
							widgetAnimationCurveGraphViewGraduation.gameObject.SetActive(value: true);
							currentGraduations.Add(widgetAnimationCurveGraphViewGraduation);
						}
						widgetAnimationCurveGraphViewGraduation.Init(isHorizontal, num4, rangeStart, rangeEnd, showText, alphaMultiplier);
						totalItemUsed++;
					}
				}
				CreateGraduationAtIntervalRecursive(currentInterval, nextInterval, (++recursionCount % 2 == 1) ? (nextInterval * 2f) : (nextInterval * 5f));
			}
		}
		static float RoundToInterval(float value, float multipleOf)
		{
			return Mathf.Round(value / multipleOf) * multipleOf;
		}
		float ShouldShowTextScore(float interval)
		{
			float num = range / interval;
			return Math.Abs((isHorizontal ? BoundsRectTransform.rect.size.x : BoundsRectTransform.rect.size.y) / 67f - num);
		}
	}

	private void UpdateViewDrag()
	{
		if (!CanEditCurve)
		{
			return;
		}
		if (Input.GetMouseButtonDown(2))
		{
			_isDraggingView = true;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(BoundsRectTransform, Input.mousePosition, WorldCamera, out var localPoint);
			_viewDragCursorStartTime = localPoint.x.Remap(BoundsRectTransform.rect.width * -0.5f, BoundsRectTransform.rect.width * 0.5f, _viewBounds.xMin, _viewBounds.xMax);
			_viewDragCursorStartValue = localPoint.y.Remap(BoundsRectTransform.rect.height * -0.5f, BoundsRectTransform.rect.height * 0.5f, _viewBounds.yMin, _viewBounds.yMax);
		}
		if (_isDraggingView)
		{
			if (Input.GetMouseButton(2))
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(BoundsRectTransform, Input.mousePosition, WorldCamera, out var localPoint2);
				float num = localPoint2.x.Remap(BoundsRectTransform.rect.width * -0.5f, BoundsRectTransform.rect.width * 0.5f, 0f, 1f);
				float num2 = localPoint2.y.Remap(BoundsRectTransform.rect.height * -0.5f, BoundsRectTransform.rect.height * 0.5f, 0f, 1f);
				float width = _viewBounds.width;
				float height = _viewBounds.height;
				float x = _viewDragCursorStartTime - width * num;
				float y = _viewDragCursorStartValue - height * num2;
				_viewBounds = new Rect(x, y, width, height);
			}
			if (Input.GetMouseButtonUp(2))
			{
				_isDraggingView = false;
			}
		}
	}

	private void UpdateKeyHandleDrag()
	{
		if (!CanEditCurve || PanelEditKeys.activeInHierarchy)
		{
			return;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(BoundsRectTransform, Input.mousePosition, WorldCamera, out var localPoint);
		WidgetAnimationCurveGraphViewKeyHandle widgetAnimationCurveGraphViewKeyHandle = null;
		float num = float.MaxValue;
		foreach (WidgetAnimationCurveGraphViewKeyHandle currentKeyHandle in _currentKeyHandles)
		{
			float num2 = Vector2.Distance(currentKeyHandle.RectTransform.localPosition, localPoint);
			if (widgetAnimationCurveGraphViewKeyHandle == null || num2 < num)
			{
				widgetAnimationCurveGraphViewKeyHandle = currentKeyHandle;
				num = num2;
			}
			currentKeyHandle.UpdateIsHoveredVisual(isHovered: false);
			currentKeyHandle.UpdateIsDraggingVisual(isDragging: false);
		}
		bool flag = num < 12f;
		if (flag)
		{
			widgetAnimationCurveGraphViewKeyHandle.UpdateIsHoveredVisual(isHovered: true);
		}
		if (Input.GetMouseButtonDown(0) && flag)
		{
			_isInKeyHandleDrag = true;
			_keyIndexOfKeyHandleInDrag = widgetAnimationCurveGraphViewKeyHandle.KeyIndex;
			_keyHandleInDrag = widgetAnimationCurveGraphViewKeyHandle;
			_keyHandleInDragIsIn = widgetAnimationCurveGraphViewKeyHandle.IsIn;
		}
		if (!_isInKeyHandleDrag)
		{
			return;
		}
		if (Input.GetMouseButton(0))
		{
			_keyHandleInDrag.UpdateIsHoveredVisual(isHovered: false);
			_keyHandleInDrag.UpdateIsDraggingVisual(isDragging: true);
			ParaKeyframe paraKeyframe = ParaAnimationCurve.Keys[_keyIndexOfKeyHandleInDrag];
			bool flag2 = paraKeyframe.InTangent != paraKeyframe.OutTangent;
			(float time, float value) timeAndValueAtMousePosition = GetTimeAndValueAtMousePosition();
			float item = timeAndValueAtMousePosition.time;
			float item2 = timeAndValueAtMousePosition.value;
			float num3 = item - paraKeyframe.Time;
			float num4 = item2 - paraKeyframe.Value;
			float num5 = 57.29578f * Mathf.Atan(num4 / num3) / 90f;
			float num6 = 0f;
			if ((_keyHandleInDragIsIn && num4 < 0f && num3 > 0f) || (!_keyHandleInDragIsIn && num4 > 0f && num3 < 0f))
			{
				num5 = 0.999999f;
			}
			else if ((_keyHandleInDragIsIn && num4 > 0f && num3 > 0f) || (!_keyHandleInDragIsIn && num4 < 0f && num3 < 0f))
			{
				num5 = -0.999999f;
			}
			num6 = Mathf.Sign(num5) * (0.2f * (Mathf.Exp(4f * Math.Abs(num5)) - 1f));
			if (ParaAnimationCurveSetter == null)
			{
				if (_keyHandleInDragIsIn)
				{
					ParaAnimationCurve.Keys[_keyIndexOfKeyHandleInDrag].InTangent = num6;
					if (!flag2)
					{
						ParaAnimationCurve.Keys[_keyIndexOfKeyHandleInDrag].OutTangent = num6;
					}
				}
				else
				{
					ParaAnimationCurve.Keys[_keyIndexOfKeyHandleInDrag].OutTangent = num6;
					if (!flag2)
					{
						ParaAnimationCurve.Keys[_keyIndexOfKeyHandleInDrag].InTangent = num6;
					}
				}
			}
			else if (_keyHandleInDragIsIn)
			{
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(_keyIndexOfKeyHandleInDrag, 0uL).SetInTangent(num6);
				if (!flag2)
				{
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(_keyIndexOfKeyHandleInDrag, 0uL).SetOutTangent(num6);
				}
			}
			else
			{
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(_keyIndexOfKeyHandleInDrag, 0uL).SetOutTangent(num6);
				if (!flag2)
				{
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(_keyIndexOfKeyHandleInDrag, 0uL).SetInTangent(num6);
				}
			}
			if (_keyHandleInDragIsIn && (paraKeyframe.WeightedMode == WeightedMode.Both || paraKeyframe.WeightedMode == WeightedMode.In))
			{
				ParaKeyframe neighborKeyFrame = GetNeighborKeyFrame(paraKeyframe, previous: true);
				float inWeight = Mathf.Max(0.05f, Mathf.InverseLerp(paraKeyframe.Time, neighborKeyFrame.Time, item));
				if (ParaAnimationCurveSetter == null)
				{
					ParaAnimationCurve.Keys[_keyIndexOfKeyHandleInDrag].InWeight = inWeight;
				}
				else
				{
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(_keyIndexOfKeyHandleInDrag, 0uL).SetInWeight(inWeight);
				}
			}
			else if (!_keyHandleInDragIsIn && (paraKeyframe.WeightedMode == WeightedMode.Both || paraKeyframe.WeightedMode == WeightedMode.Out))
			{
				ParaKeyframe neighborKeyFrame2 = GetNeighborKeyFrame(paraKeyframe, previous: false);
				float outWeight = Mathf.Max(0.05f, Mathf.InverseLerp(paraKeyframe.Time, neighborKeyFrame2.Time, item));
				if (ParaAnimationCurveSetter == null)
				{
					ParaAnimationCurve.Keys[_keyIndexOfKeyHandleInDrag].OutWeight = outWeight;
				}
				else
				{
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(_keyIndexOfKeyHandleInDrag, 0uL).SetOutWeight(outWeight);
				}
			}
			ParaAnimationCurve.IsCachedAnimationCurveDirty = true;
		}
		else
		{
			_isInKeyHandleDrag = false;
		}
	}

	private void UpdateNewKeyOnLinePreview()
	{
		bool flag = CanEditCurve && IsMouseCursorInPanel() && !PanelEditKeys.activeInHierarchy;
		NewKeyOnLinePreview.gameObject.SetActive(flag);
		if (!flag)
		{
			return;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(BoundsRectTransform, Input.mousePosition, WorldCamera, out var localPoint);
		NewKeyOnLinePreview.anchoredPosition = localPoint;
		WidgetAnimationCurveGraphViewKey widgetAnimationCurveGraphViewKey = null;
		float num = float.MaxValue;
		foreach (WidgetAnimationCurveGraphViewKey currentKey in _currentKeys)
		{
			float num2 = Vector2.Distance(currentKey.RectTransform.position, NewKeyOnLinePreview.position);
			if (widgetAnimationCurveGraphViewKey == null || num2 < num)
			{
				widgetAnimationCurveGraphViewKey = currentKey;
				num = num2;
			}
			currentKey.UpdateIsHoveredVisual(isHovered: false);
		}
		WidgetAnimationCurveGraphViewLine widgetAnimationCurveGraphViewLine = null;
		float num3 = float.MaxValue;
		Vector3 localPosition = Vector3.zero;
		foreach (WidgetAnimationCurveGraphViewLine currentLine in _currentLines)
		{
			Vector3 vector = MathService.GetIsOnSegmentAndClosestPointOnSegment(NewKeyOnLinePreview.localPosition, currentLine.LocalPositionKey1, currentLine.LocalPositionKey2).closestPointOnSegment;
			float num4 = Vector2.Distance(vector, NewKeyOnLinePreview.localPosition);
			if (widgetAnimationCurveGraphViewLine == null || num4 < num3)
			{
				widgetAnimationCurveGraphViewLine = currentLine;
				num3 = num4;
				localPosition = vector;
			}
		}
		bool flag2 = num3 <= 15f;
		if (flag2 && !_isInKeyHandleDrag && !InMultiEditRectangleDrag)
		{
			NewKeyOnLinePreview.localPosition = localPosition;
		}
		else
		{
			NewKeyOnLinePreview.gameObject.SetActive(value: false);
		}
		bool flag3 = num <= 9f;
		if (flag3 && !_isInKeyHandleDrag && !InMultiEditRectangleDrag)
		{
			widgetAnimationCurveGraphViewKey.UpdateIsHoveredVisual(isHovered: true);
			NewKeyOnLinePreview.gameObject.SetActive(value: false);
		}
		if ((!Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1)) || _isInKeyHandleDrag || InMultiEditRectangleDrag || Time.frameCount - _lastFrameSelectedContextMenuItem <= 1)
		{
			return;
		}
		if (flag2 && !flag3)
		{
			float time = localPosition.x.Remap(BoundsRectTransform.rect.width * -0.5f, BoundsRectTransform.rect.width * 0.5f, _viewBounds.xMin, _viewBounds.xMax);
			float value = localPosition.y.Remap(BoundsRectTransform.rect.height * -0.5f, BoundsRectTransform.rect.height * 0.5f, _viewBounds.yMin, _viewBounds.yMax);
			ParaAnimationCurve.AddKey(time, value);
			if (ParaAnimationCurveSetter != null)
			{
				ParaAnimationCurveSetter.Reset().Keys_SetArraySize(ParaAnimationCurve.Keys.Length);
				for (int i = 0; i < ParaAnimationCurve.Keys.Length; i++)
				{
					ParaKeyframe paraKeyframe = ParaAnimationCurve.Keys[i];
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetTime(paraKeyframe.Time);
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetValue(paraKeyframe.Value);
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetInTangent(paraKeyframe.InTangent);
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetOutTangent(paraKeyframe.OutTangent);
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetInWeight(paraKeyframe.InWeight);
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetOutWeight(paraKeyframe.OutWeight);
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetWeightedMode(paraKeyframe.WeightedMode);
				}
			}
			return;
		}
		if ((flag3 || RectTransformUtility.RectangleContainsScreenPoint(MultiEditRectangle, Input.mousePosition, WorldCamera)) && _selectedKeyIndexes.Contains(widgetAnimationCurveGraphViewKey.KeyIndex) && !IsControlOrCommandKeyPresed)
		{
			StartDragging();
			return;
		}
		if (!IsShiftKeyPressed && !IsControlOrCommandKeyPresed)
		{
			_selectedKeyIndexes.Clear();
		}
		if (!flag3)
		{
			return;
		}
		bool flag4 = true;
		if (IsControlOrCommandKeyPresed && _selectedKeyIndexes.Contains(widgetAnimationCurveGraphViewKey.KeyIndex))
		{
			_selectedKeyIndexes.Remove(widgetAnimationCurveGraphViewKey.KeyIndex);
			flag4 = false;
		}
		else if (!_selectedKeyIndexes.Contains(widgetAnimationCurveGraphViewKey.KeyIndex))
		{
			_selectedKeyIndexes.Add(widgetAnimationCurveGraphViewKey.KeyIndex);
			if (_selectedKeyIndexes.Count > 1)
			{
				flag4 = false;
			}
		}
		if (flag4)
		{
			StartDragging();
		}
		void StartDragging()
		{
			_isDraggingKeys = true;
			(_keyDragCursorStartTime, _keyDragCursorStartValue) = GetTimeAndValueAtMousePosition();
			_keyValuesAtStartOfDrag.Clear();
			for (int j = 0; j < _selectedKeyIndexes.Count; j++)
			{
				int num5 = _selectedKeyIndexes[j];
				_keyValuesAtStartOfDrag.Add((ParaAnimationCurve.Keys[num5].Time, ParaAnimationCurve.Keys[num5].Value));
			}
		}
	}

	private void UpdateKeyDrag()
	{
		if (!CanEditCurve || !_isDraggingKeys || !Input.GetMouseButton(0) || _selectedKeyIndexes.Count == 0)
		{
			_isDraggingKeys = false;
			if (_uiFloatingTextItem != null)
			{
				_uiFloatingTextItem.PoolToBeReused();
				_uiFloatingTextItem = null;
			}
			return;
		}
		(float time, float value) timeAndValueAtMousePosition = GetTimeAndValueAtMousePosition();
		float item = timeAndValueAtMousePosition.time;
		float item2 = timeAndValueAtMousePosition.value;
		float num = item - _keyDragCursorStartTime;
		float num2 = item2 - _keyDragCursorStartValue;
		for (int i = 0; i < _selectedKeyIndexes.Count; i++)
		{
			int num3 = _selectedKeyIndexes[i];
			(float, float) tuple = _keyValuesAtStartOfDrag[i];
			float item3 = tuple.Item1;
			float item4 = tuple.Item2;
			float num4 = item3 + num;
			float num5 = item4 + num2;
			if (_selectedKeyIndexes.Count == 1)
			{
				if (_viewBounds.width > 0.35f)
				{
					num4 = (float)Math.Round(num4, 2);
				}
				if (_viewBounds.height > 0.35f)
				{
					num5 = (float)Math.Round(num5, 2);
				}
				Vector3 vector = Input.mousePosition + new Vector3(0f, 30f);
				if (_uiFloatingTextItem == null)
				{
					_uiFloatingTextItem = UI.Get<UIFloatingText>().ShowAtScreenPosition(Settings.Get<FloatingText>().ProfileMoneyLabelGreen, "Test (0, 1)", vector);
				}
				_uiFloatingTextItem.SetScreenPosition(vector);
				_uiFloatingTextItem.LabelText.text = $"({num4}, {num5})";
			}
			if (ParaAnimationCurveSetter == null)
			{
				ParaAnimationCurve.Keys[num3].Time = num4;
				ParaAnimationCurve.Keys[num3].Value = num5;
			}
			else
			{
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(num3, 0uL).SetTime(num4);
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(num3, 0uL).SetValue(num5);
			}
			ParaAnimationCurve.IsCachedAnimationCurveDirty = true;
		}
	}

	private (float time, float value) GetTimeAndValueAtMousePosition()
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(BoundsRectTransform, Input.mousePosition, WorldCamera, out var localPoint);
		float item = localPoint.x.Remap(BoundsRectTransform.rect.width * -0.5f, BoundsRectTransform.rect.width * 0.5f, _viewBounds.xMin, _viewBounds.xMax);
		float item2 = localPoint.y.Remap(BoundsRectTransform.rect.height * -0.5f, BoundsRectTransform.rect.height * 0.5f, _viewBounds.yMin, _viewBounds.yMax);
		return (time: item, value: item2);
	}

	private void UpdateSelectionRectangle()
	{
		if (!CanEditCurve || PanelEditKeys.activeInHierarchy)
		{
			return;
		}
		if (Input.GetMouseButtonDown(0) && !_isDraggingKeys && !_isInKeyHandleDrag && !InMultiEditRectangleDrag && IsMouseCursorInPanel() && Time.frameCount - _lastFrameSelectedContextMenuItem > 1)
		{
			_isDraggingSelectionRectangle = true;
			(_selectionRectangleStartDragTime, _selectionRectangleStartDragValue) = GetTimeAndValueAtMousePosition();
			_selectionRectangleSelectedKeyIndexesAtStartOfDrag.Clear();
			if (IsShiftKeyPressed || IsControlOrCommandKeyPresed)
			{
				_selectionRectangleSelectedKeyIndexesAtStartOfDrag.AddRange(_selectedKeyIndexes);
			}
			else
			{
				_selectedKeyIndexes.Clear();
			}
		}
		SelectionRectangle.gameObject.SetActive(_isDraggingSelectionRectangle);
		if (!_isDraggingSelectionRectangle)
		{
			return;
		}
		if (Input.GetMouseButton(0))
		{
			(float time, float value) timeAndValueAtMousePosition = GetTimeAndValueAtMousePosition();
			float item = timeAndValueAtMousePosition.time;
			float item2 = timeAndValueAtMousePosition.value;
			float num = Mathf.Min(item, _selectionRectangleStartDragTime);
			float num2 = Mathf.Max(item, _selectionRectangleStartDragTime);
			float num3 = num;
			float num4 = num2;
			num = Mathf.Min(item2, _selectionRectangleStartDragValue);
			float num5 = Mathf.Max(item2, _selectionRectangleStartDragValue);
			float num6 = num;
			float num7 = num5;
			Vector2 a = new Vector2(_selectionRectangleStartDragTime.Remap(_viewBounds.xMin, _viewBounds.xMax, BoundsRectTransform.rect.width * -0.5f, BoundsRectTransform.rect.width * 0.5f), _selectionRectangleStartDragValue.Remap(_viewBounds.yMin, _viewBounds.yMax, BoundsRectTransform.rect.height * -0.5f, BoundsRectTransform.rect.height * 0.5f));
			Vector2 b = new Vector2(item.Remap(_viewBounds.xMin, _viewBounds.xMax, BoundsRectTransform.rect.width * -0.5f, BoundsRectTransform.rect.width * 0.5f), item2.Remap(_viewBounds.yMin, _viewBounds.yMax, BoundsRectTransform.rect.height * -0.5f, BoundsRectTransform.rect.height * 0.5f));
			Vector2 vector = Vector2.Lerp(a, b, 0.5f);
			SelectionRectangle.localPosition = vector;
			SelectionRectangle.sizeDelta = new Vector2(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y));
			_selectedKeyIndexes.Clear();
			for (int i = 0; i < ParaAnimationCurve.Keys.Length; i++)
			{
				ParaKeyframe paraKeyframe = ParaAnimationCurve.Keys[i];
				if (_selectionRectangleSelectedKeyIndexesAtStartOfDrag.Contains(i) || (paraKeyframe.Time >= num3 && paraKeyframe.Time <= num4 && paraKeyframe.Value >= num6 && paraKeyframe.Value <= num7))
				{
					_selectedKeyIndexes.Add(i);
				}
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			_isDraggingSelectionRectangle = false;
			_selectionRectangleSelectedKeyIndexesAtStartOfDrag.Clear();
		}
	}

	private void UpdateMultiEditRectangleResizeDrag()
	{
		if (!CanEditCurve || !MultiEditRectangle.gameObject.activeInHierarchy)
		{
			return;
		}
		bool flag = RectTransformUtility.RectangleContainsScreenPoint(MultiEditRectangleResizeUp, Input.mousePosition, WorldCamera);
		bool flag2 = RectTransformUtility.RectangleContainsScreenPoint(MultiEditRectangleResizeDown, Input.mousePosition, WorldCamera);
		bool flag3 = RectTransformUtility.RectangleContainsScreenPoint(MultiEditRectangleResizeLeft, Input.mousePosition, WorldCamera);
		bool flag4 = RectTransformUtility.RectangleContainsScreenPoint(MultiEditRectangleResizeRight, Input.mousePosition, WorldCamera);
		MultiEditRectangleResizeUpImage.color = (flag ? MultiEditRectangleResizeHoveredColor : MultiEditRectangleResizeDefaultColor);
		MultiEditRectangleResizeDownImage.color = (flag2 ? MultiEditRectangleResizeHoveredColor : MultiEditRectangleResizeDefaultColor);
		MultiEditRectangleResizeLeftImage.color = (flag3 ? MultiEditRectangleResizeHoveredColor : MultiEditRectangleResizeDefaultColor);
		MultiEditRectangleResizeRightImage.color = (flag4 ? MultiEditRectangleResizeHoveredColor : MultiEditRectangleResizeDefaultColor);
		if (Input.GetMouseButtonDown(0))
		{
			if (flag)
			{
				_inMultiEditRectangleResizeDragUp = true;
			}
			else if (flag2)
			{
				_inMultiEditRectangleResizeDragDown = true;
			}
			else if (flag3)
			{
				_inMultiEditRectangleResizeDragLeft = true;
			}
			else if (flag4)
			{
				_inMultiEditRectangleResizeDragRight = true;
			}
			if (InMultiEditRectangleDrag)
			{
				(float, float) timeAndValueAtMousePosition = GetTimeAndValueAtMousePosition();
				_multiEditRectangleResizeCursorTimeAtDragStart = timeAndValueAtMousePosition.Item1;
				_multiEditRectangleResizeCursorValueAtDragStart = timeAndValueAtMousePosition.Item2;
				_keysRectBeforeMultiEditDrag = default(Rect);
				bool flag5 = false;
				foreach (int selectedKeyIndex in _selectedKeyIndexes)
				{
					ParaKeyframe obj = ParaAnimationCurve.Keys[selectedKeyIndex];
					float time = obj.Time;
					float value = obj.Value;
					if (!flag5 || time > _keysRectBeforeMultiEditDrag.xMax)
					{
						_keysRectBeforeMultiEditDrag.xMax = time;
					}
					if (!flag5 || time < _keysRectBeforeMultiEditDrag.xMin)
					{
						_keysRectBeforeMultiEditDrag.xMin = time;
					}
					if (!flag5 || value > _keysRectBeforeMultiEditDrag.yMax)
					{
						_keysRectBeforeMultiEditDrag.yMax = value;
					}
					if (!flag5 || value < _keysRectBeforeMultiEditDrag.yMin)
					{
						_keysRectBeforeMultiEditDrag.yMin = value;
					}
					flag5 = true;
				}
				_keysTimeAndValueRatioBeforeMultiEditDrag.Clear();
				foreach (int selectedKeyIndex2 in _selectedKeyIndexes)
				{
					ParaKeyframe paraKeyframe = ParaAnimationCurve.Keys[selectedKeyIndex2];
					float x = Mathf.InverseLerp(_keysRectBeforeMultiEditDrag.xMin, _keysRectBeforeMultiEditDrag.xMax, paraKeyframe.Time);
					float y = Mathf.InverseLerp(_keysRectBeforeMultiEditDrag.yMin, _keysRectBeforeMultiEditDrag.yMax, paraKeyframe.Value);
					_keysTimeAndValueRatioBeforeMultiEditDrag.Add(new Vector2(x, y));
				}
			}
		}
		if (!InMultiEditRectangleDrag)
		{
			return;
		}
		if (Input.GetMouseButton(0))
		{
			(float time, float value) timeAndValueAtMousePosition2 = GetTimeAndValueAtMousePosition();
			float item = timeAndValueAtMousePosition2.time;
			float item2 = timeAndValueAtMousePosition2.value;
			bool flag6 = _inMultiEditRectangleResizeDragLeft || _inMultiEditRectangleResizeDragRight;
			bool flag7 = _inMultiEditRectangleResizeDragUp || _inMultiEditRectangleResizeDragDown;
			float num = (flag6 ? (item - _multiEditRectangleResizeCursorTimeAtDragStart) : 0f);
			float num2 = (flag7 ? (item2 - _multiEditRectangleResizeCursorValueAtDragStart) : 0f);
			Rect keysRectBeforeMultiEditDrag = _keysRectBeforeMultiEditDrag;
			if (_inMultiEditRectangleResizeDragUp)
			{
				keysRectBeforeMultiEditDrag.yMax += num2;
			}
			else if (_inMultiEditRectangleResizeDragDown)
			{
				keysRectBeforeMultiEditDrag.yMin += num2;
			}
			else if (_inMultiEditRectangleResizeDragLeft)
			{
				keysRectBeforeMultiEditDrag.xMin += num;
			}
			else if (_inMultiEditRectangleResizeDragRight)
			{
				keysRectBeforeMultiEditDrag.xMax += num;
			}
			for (int i = 0; i < _selectedKeyIndexes.Count; i++)
			{
				int num3 = _selectedKeyIndexes[i];
				float x2 = _keysTimeAndValueRatioBeforeMultiEditDrag[i].x;
				float y2 = _keysTimeAndValueRatioBeforeMultiEditDrag[i].y;
				float time2 = Mathf.Lerp(keysRectBeforeMultiEditDrag.xMin, keysRectBeforeMultiEditDrag.xMax, x2);
				float value2 = Mathf.Lerp(keysRectBeforeMultiEditDrag.yMin, keysRectBeforeMultiEditDrag.yMax, y2);
				if (ParaAnimationCurveSetter == null)
				{
					if (flag6)
					{
						ParaAnimationCurve.Keys[num3].Time = time2;
					}
					else
					{
						ParaAnimationCurve.Keys[num3].Value = value2;
					}
				}
				else if (flag6)
				{
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(num3, 0uL).SetTime(time2);
				}
				else
				{
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(num3, 0uL).SetValue(value2);
				}
				ParaAnimationCurve.IsCachedAnimationCurveDirty = true;
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			_inMultiEditRectangleResizeDragUp = false;
			_inMultiEditRectangleResizeDragDown = false;
			_inMultiEditRectangleResizeDragLeft = false;
			_inMultiEditRectangleResizeDragRight = false;
		}
	}

	private void UpdateMultiEditRectanglePosition()
	{
		if (!CanEditCurve)
		{
			return;
		}
		bool flag = _selectedKeyIndexes.Count >= 2;
		MultiEditRectangle.gameObject.SetActive(flag);
		if (!flag)
		{
			return;
		}
		Rect rect = default(Rect);
		bool flag2 = false;
		foreach (int selectedKeyIndex in _selectedKeyIndexes)
		{
			WidgetAnimationCurveGraphViewKey widgetAnimationCurveGraphViewKey = _currentKeys[selectedKeyIndex];
			float x = widgetAnimationCurveGraphViewKey.RectTransform.localPosition.x;
			float y = widgetAnimationCurveGraphViewKey.RectTransform.localPosition.y;
			if (!flag2 || x > rect.xMax)
			{
				rect.xMax = x;
			}
			if (!flag2 || x < rect.xMin)
			{
				rect.xMin = x;
			}
			if (!flag2 || y > rect.yMax)
			{
				rect.yMax = y;
			}
			if (!flag2 || y < rect.yMin)
			{
				rect.yMin = y;
			}
			flag2 = true;
		}
		Vector2 vector = new Vector2(rect.width, rect.height);
		MultiEditRectangle.localPosition = rect.position + vector * 0.5f;
		vector = new Vector2(Mathf.Max(vector.x, 28f), Mathf.Max(vector.y, 28f));
		MultiEditRectangle.sizeDelta = vector;
	}

	private void UpdateZoom()
	{
		if (CanEditCurve && IsMouseCursorInPanel())
		{
			int num = (int)Input.mouseScrollDelta.y;
			float num2 = Mathf.Sign(num);
			for (int i = 0; i < Mathf.Abs(num); i++)
			{
				float num3 = 0.1f * (0f - num2);
				float num4 = ((!IsShiftKeyPressed) ? (_viewBounds.width * num3) : 0f);
				float num5 = ((!IsControlOrCommandKeyPresed) ? (_viewBounds.height * num3) : 0f);
				_viewBounds.width += num4;
				_viewBounds.height += num5;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(BoundsRectTransform, Input.mousePosition, WorldCamera, out var localPoint);
				float t = localPoint.x.Remap(BoundsRectTransform.rect.width * -0.5f, BoundsRectTransform.rect.width * 0.5f, 0f, 1f);
				float t2 = localPoint.y.Remap(BoundsRectTransform.rect.height * -0.5f, BoundsRectTransform.rect.height * 0.5f, 0f, 1f);
				_viewBounds.position -= new Vector2(Mathf.Lerp(0f, num4, t), Mathf.Lerp(0f, num5, t2));
			}
		}
	}

	private void UpdateVisualOfSelectedKeys()
	{
		if (!CanEditCurve)
		{
			return;
		}
		foreach (WidgetAnimationCurveGraphViewKey currentKey in _currentKeys)
		{
			bool isSelected = _selectedKeyIndexes.Contains(currentKey.KeyIndex);
			currentKey.UpdateIsSelectedVisual(isSelected);
		}
	}

	private void UpdateDeleteSelectedKeys()
	{
		if (CanEditCurve && Input.GetKeyDown(KeyCode.Delete))
		{
			DeleteSelectedKeys();
		}
	}

	private void EditSelectedKeys()
	{
		string text = "---";
		string text2 = "---";
		for (int i = 0; i < _selectedKeyIndexes.Count; i++)
		{
			ParaKeyframe paraKeyframe = ParaAnimationCurve.Keys[_selectedKeyIndexes[i]];
			if (i == 0)
			{
				text = paraKeyframe.Time.ToString();
				text2 = paraKeyframe.Value.ToString();
				continue;
			}
			if (paraKeyframe.Time.ToString() != text)
			{
				text = "---";
			}
			if (paraKeyframe.Value.ToString() != text2)
			{
				text2 = "---";
			}
		}
		InputFieldTime.text = text;
		InputFieldValue.text = text2;
		PanelEditKeys.SetActive(value: true);
		PanelEditKeysPanelPlacement.Place(_currentKeys[_selectedKeyIndexes[0]].RectTransform);
		InputFieldValue.Select();
		InputFieldValue.ActivateInputField();
	}

	public void OnEditSelectedKeysTimeInputFieldChanged()
	{
		if (!float.TryParse(InputFieldTime.text, out var result) || _selectedKeyIndexes.Count > 1)
		{
			return;
		}
		for (int i = 0; i < _selectedKeyIndexes.Count; i++)
		{
			int num = _selectedKeyIndexes[i];
			_ = ParaAnimationCurve.Keys[num];
			if (ParaAnimationCurveSetter == null)
			{
				ParaAnimationCurve.Keys[num].Time = result;
			}
			else
			{
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(num, 0uL).SetTime(result);
			}
			ParaAnimationCurve.IsCachedAnimationCurveDirty = true;
		}
	}

	public void OnEditSelectedKeysValueInputFieldChanged()
	{
		if (!float.TryParse(InputFieldValue.text, out var result))
		{
			return;
		}
		for (int i = 0; i < _selectedKeyIndexes.Count; i++)
		{
			int num = _selectedKeyIndexes[i];
			_ = ParaAnimationCurve.Keys[num];
			if (ParaAnimationCurveSetter == null)
			{
				ParaAnimationCurve.Keys[num].Value = result;
			}
			else
			{
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(num, 0uL).SetValue(result);
			}
			ParaAnimationCurve.IsCachedAnimationCurveDirty = true;
		}
	}

	private void DeleteSelectedKeys()
	{
		while (_selectedKeyIndexes.Count > 0)
		{
			int keyIndex = _selectedKeyIndexes[0];
			_selectedKeyIndexes.RemoveAt(0);
			if (ParaAnimationCurveSetter == null)
			{
				ParaAnimationCurve.Keys = ParaAnimationCurve.Keys.Where((ParaKeyframe source, int index) => index != keyIndex).ToArray();
			}
			else
			{
				ParaAnimationCurveSetter.Reset().Keys_RemoveAtIndex(keyIndex);
			}
			ParaAnimationCurve.IsCachedAnimationCurveDirty = true;
		}
	}

	private void UpdateRightClick()
	{
		if (CanEditCurve && IsMouseCursorInPanel() && Input.GetMouseButtonDown(1) && _selectedKeyIndexes.Count != 0)
		{
			List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Edit key",
				ClickAction = delegate
				{
					EditSelectedKeys();
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Delete key",
				ClickAction = delegate
				{
					DeleteSelectedKeys();
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Set clamped auto",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: true, setOut: true, 1f);
					SetInOutWeights(1f / 3f, 1f / 3f);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Set auto",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: true, setOut: true, 1f);
					SetInOutWeights(1f / 3f, 1f / 3f);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Set free smooth",
				IsOn = !IsBroken(),
				ClickAction = delegate
				{
					SetInOutTangents(setIn: true, setOut: true, 1f);
					SetInOutWeights(1f / 3f, 1f / 3f);
				},
				ItemDescriptionToDisplayInFooterAndTooltip = "Make both tangent directions aligned so that when you move one of the tangent handle, the other also moves to stay aligned."
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Set flat",
				IsOn = IsFlat(),
				ClickAction = delegate
				{
					SetInOutTangents(setIn: true, setOut: true, 0f);
				},
				ItemDescriptionToDisplayInFooterAndTooltip = "Make both tangent directions horizontal."
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Set broken",
				IsOn = IsBroken(),
				ClickAction = delegate
				{
					SetBroken();
				},
				ItemDescriptionToDisplayInFooterAndTooltip = "Make both tangent directions independent when dragging their handles."
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Left tangent > Free",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: true, setOut: false, 1f);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Left tangent > Linear",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: true, setOut: false, 1f);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Left tangent > Constant",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: true, setOut: false, float.PositiveInfinity);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Left tangent > Weighted",
				ClickAction = delegate
				{
					ToggleWeighted(setIn: true, setOut: false);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Right tangent > Free",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: false, setOut: true, 1f);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Right tangent > Linear",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: false, setOut: true, 1f);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Right tangent > Constant",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: false, setOut: true, float.PositiveInfinity);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Right tangent > Weighted",
				ClickAction = delegate
				{
					ToggleWeighted(setIn: false, setOut: true);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Both tangents > Free",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: true, setOut: true, 1f);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Both tangents > Linear",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: true, setOut: true, 1f);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Both tangents > Constant",
				ClickAction = delegate
				{
					SetInOutTangents(setIn: true, setOut: true, float.PositiveInfinity);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = "Both tangents > Weighted",
				ClickAction = delegate
				{
					ToggleWeighted(setIn: true, setOut: true);
				}
			});
			UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>();
			uIContextMenuWidget.ActionUserSelectedItems += delegate
			{
				_lastFrameSelectedContextMenuItem = Time.frameCount;
			};
			uIContextMenuWidget.Show(BoundsRectTransform, list.ToArray());
		}
		bool IsBroken()
		{
			if (_selectedKeyIndexes.Count == 1)
			{
				return ParaAnimationCurve.Keys[_selectedKeyIndexes[0]].InTangent != ParaAnimationCurve.Keys[_selectedKeyIndexes[0]].OutTangent;
			}
			return false;
		}
		bool IsFlat()
		{
			if (_selectedKeyIndexes.Count == 1 && ParaAnimationCurve.Keys[_selectedKeyIndexes[0]].InTangent == 0f)
			{
				return ParaAnimationCurve.Keys[_selectedKeyIndexes[0]].OutTangent == 0f;
			}
			return false;
		}
		void SetBroken()
		{
			foreach (int selectedKeyIndex in _selectedKeyIndexes)
			{
				ParaKeyframe paraKeyframe = ParaAnimationCurve.Keys[selectedKeyIndex];
				if (paraKeyframe.InTangent == paraKeyframe.OutTangent)
				{
					float outTangent = paraKeyframe.InTangent * 1.001f + 1E-05f;
					if (ParaAnimationCurveSetter == null)
					{
						ParaAnimationCurve.Keys[selectedKeyIndex].OutTangent = outTangent;
					}
					else
					{
						ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(selectedKeyIndex, 0uL).SetOutTangent(outTangent);
					}
				}
				ParaAnimationCurve.IsCachedAnimationCurveDirty = true;
			}
		}
		void SetInOutTangents(bool setIn, bool setOut, float value)
		{
			foreach (int selectedKeyIndex2 in _selectedKeyIndexes)
			{
				if (ParaAnimationCurveSetter == null)
				{
					if (setIn)
					{
						ParaAnimationCurve.Keys[selectedKeyIndex2].InTangent = value;
					}
					if (setOut)
					{
						ParaAnimationCurve.Keys[selectedKeyIndex2].OutTangent = value;
					}
				}
				else
				{
					if (setIn)
					{
						ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(selectedKeyIndex2, 0uL).SetInTangent(value);
					}
					if (setOut)
					{
						ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(selectedKeyIndex2, 0uL).SetOutTangent(value);
					}
				}
				ParaAnimationCurve.IsCachedAnimationCurveDirty = true;
			}
		}
		void SetInOutWeights(float inWeight, float outWeight)
		{
			foreach (int selectedKeyIndex3 in _selectedKeyIndexes)
			{
				if (ParaAnimationCurveSetter == null)
				{
					ParaAnimationCurve.Keys[selectedKeyIndex3].InWeight = inWeight;
					ParaAnimationCurve.Keys[selectedKeyIndex3].OutWeight = outWeight;
				}
				else
				{
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(selectedKeyIndex3, 0uL).SetInWeight(inWeight);
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(selectedKeyIndex3, 0uL).SetOutWeight(outWeight);
				}
				ParaAnimationCurve.IsCachedAnimationCurveDirty = true;
			}
		}
		void ToggleWeighted(bool setIn, bool setOut)
		{
			WeightedMode weightedMode = ParaAnimationCurve.Keys[_selectedKeyIndexes[0]].WeightedMode;
			bool flag = false;
			if (setIn && setOut)
			{
				flag = weightedMode == WeightedMode.Both;
			}
			else if (setIn)
			{
				flag = weightedMode == WeightedMode.In;
			}
			else if (setOut)
			{
				flag = weightedMode == WeightedMode.Out;
			}
			WeightedMode weightedMode2 = WeightedMode.None;
			if (setIn && setOut)
			{
				weightedMode2 = ((!flag) ? WeightedMode.Both : WeightedMode.None);
			}
			else if (setIn)
			{
				weightedMode2 = ((!flag) ? WeightedMode.In : WeightedMode.None);
			}
			else if (setOut)
			{
				weightedMode2 = ((!flag) ? WeightedMode.Out : WeightedMode.None);
			}
			foreach (int selectedKeyIndex4 in _selectedKeyIndexes)
			{
				if (ParaAnimationCurveSetter == null)
				{
					ParaAnimationCurve.Keys[selectedKeyIndex4].WeightedMode = weightedMode2;
				}
				else
				{
					ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(selectedKeyIndex4, 0uL).SetWeightedMode(weightedMode2);
				}
				ParaAnimationCurve.IsCachedAnimationCurveDirty = true;
			}
		}
	}

	public void InitIfCurveIsInvalid()
	{
		int num = 2;
		if (ParaAnimationCurve.Keys != null && ParaAnimationCurve.Keys.Length >= num)
		{
			return;
		}
		ParaAnimationCurve.Keys = new ParaKeyframe[0];
		if (ParaAnimationCurve.Keys.Length < num)
		{
			if (ParaAnimationCurveSetter == null)
			{
				ParaAnimationCurve.Keys = new ParaKeyframe[2];
			}
			else
			{
				ParaAnimationCurveSetter.Reset().Keys_SetArraySize(2);
			}
		}
		for (int i = 0; i < num; i++)
		{
			if (ParaAnimationCurveSetter == null)
			{
				ParaAnimationCurve.Keys[i].Time = i;
				ParaAnimationCurve.Keys[i].Value = i;
				ParaAnimationCurve.Keys[i].InTangent = 0f;
				ParaAnimationCurve.Keys[i].OutTangent = 0f;
				ParaAnimationCurve.Keys[i].InWeight = 1f / 3f;
				ParaAnimationCurve.Keys[i].OutWeight = 1f / 3f;
			}
			else
			{
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetTime(i);
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetValue(i);
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetInTangent(0f);
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetOutTangent(0f);
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetInWeight(1f / 3f);
				ParaAnimationCurveSetter.Reset().Keys_GetArrayElement(i, 0uL).SetOutWeight(1f / 3f);
			}
		}
	}

	private void OnDisable()
	{
		_selectedKeyIndexes.Clear();
		_isInKeyHandleDrag = false;
		_isDraggingView = false;
		_isDraggingKeys = false;
		_inMultiEditRectangleResizeDragUp = false;
		_inMultiEditRectangleResizeDragDown = false;
		_inMultiEditRectangleResizeDragLeft = false;
		_inMultiEditRectangleResizeDragRight = false;
	}

	public bool OnBack()
	{
		if (PanelEditKeys.activeInHierarchy)
		{
			ClosePanelEditKeys();
			return true;
		}
		return false;
	}

	public void ClosePanelEditKeys()
	{
		PanelEditKeys.SetActive(value: false);
		_lastFrameSelectedContextMenuItem = Time.frameCount;
	}
}
