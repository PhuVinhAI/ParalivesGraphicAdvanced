using System;

namespace UnityEngine.UIElements;

public class ScrollView : VisualElement
{
	public new class UxmlFactory : UxmlFactory<ScrollView, UxmlTraits>
	{
	}

	public new class UxmlTraits : VisualElement.UxmlTraits
	{
		private UxmlEnumAttributeDescription<ScrollViewMode> m_ScrollViewMode = new UxmlEnumAttributeDescription<ScrollViewMode>
		{
			name = "mode",
			defaultValue = ScrollViewMode.Vertical
		};

		private UxmlBoolAttributeDescription m_ShowHorizontal = new UxmlBoolAttributeDescription
		{
			name = "show-horizontal-scroller"
		};

		private UxmlBoolAttributeDescription m_ShowVertical = new UxmlBoolAttributeDescription
		{
			name = "show-vertical-scroller"
		};

		private UxmlFloatAttributeDescription m_HorizontalPageSize = new UxmlFloatAttributeDescription
		{
			name = "horizontal-page-size",
			defaultValue = 20f
		};

		private UxmlFloatAttributeDescription m_VerticalPageSize = new UxmlFloatAttributeDescription
		{
			name = "vertical-page-size",
			defaultValue = 20f
		};

		private UxmlEnumAttributeDescription<TouchScrollBehavior> m_TouchScrollBehavior = new UxmlEnumAttributeDescription<TouchScrollBehavior>
		{
			name = "touch-scroll-type",
			defaultValue = TouchScrollBehavior.Clamped
		};

		private UxmlFloatAttributeDescription m_ScrollDecelerationRate = new UxmlFloatAttributeDescription
		{
			name = "scroll-deceleration-rate",
			defaultValue = k_DefaultScrollDecelerationRate
		};

		private UxmlFloatAttributeDescription m_Elasticity = new UxmlFloatAttributeDescription
		{
			name = "elasticity",
			defaultValue = k_DefaultElasticity
		};

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
		{
			base.Init(ve, bag, cc);
			ScrollView scrollView = (ScrollView)ve;
			scrollView.SetScrollViewMode(m_ScrollViewMode.GetValueFromBag(bag, cc));
			scrollView.showHorizontal = m_ShowHorizontal.GetValueFromBag(bag, cc);
			scrollView.showVertical = m_ShowVertical.GetValueFromBag(bag, cc);
			scrollView.horizontalPageSize = m_HorizontalPageSize.GetValueFromBag(bag, cc);
			scrollView.verticalPageSize = m_VerticalPageSize.GetValueFromBag(bag, cc);
			scrollView.scrollDecelerationRate = m_ScrollDecelerationRate.GetValueFromBag(bag, cc);
			scrollView.touchScrollBehavior = m_TouchScrollBehavior.GetValueFromBag(bag, cc);
			scrollView.elasticity = m_Elasticity.GetValueFromBag(bag, cc);
		}
	}

	public enum TouchScrollBehavior
	{
		Unrestricted,
		Elastic,
		Clamped
	}

	private bool m_ShowHorizontal;

	private bool m_ShowVertical;

	private static readonly float k_DefaultScrollDecelerationRate = 0.135f;

	private float m_ScrollDecelerationRate = k_DefaultScrollDecelerationRate;

	private static readonly float k_DefaultElasticity = 0.1f;

	private float m_Elasticity = k_DefaultElasticity;

	private TouchScrollBehavior m_TouchScrollBehavior;

	private VisualElement m_ContentContainer;

	public static readonly string ussClassName = "unity-scroll-view";

	public static readonly string viewportUssClassName = ussClassName + "__content-viewport";

	public static readonly string contentUssClassName = ussClassName + "__content-container";

	public static readonly string hScrollerUssClassName = ussClassName + "__horizontal-scroller";

	public static readonly string vScrollerUssClassName = ussClassName + "__vertical-scroller";

	public static readonly string horizontalVariantUssClassName = ussClassName + "--horizontal";

	public static readonly string verticalVariantUssClassName = ussClassName + "--vertical";

	public static readonly string verticalHorizontalVariantUssClassName = ussClassName + "--vertical-horizontal";

	public static readonly string scrollVariantUssClassName = ussClassName + "--scroll";

	private int m_ScrollingPointerId = PointerId.invalidPointerId;

	private Vector2 m_StartPosition;

	private Vector2 m_PointerStartPosition;

	private Vector2 m_Velocity;

	private Vector2 m_SpringBackVelocity;

	private Vector2 m_LowBounds;

	private Vector2 m_HighBounds;

	private IVisualElementScheduledItem m_PostPointerUpAnimation;

	public bool showHorizontal
	{
		get
		{
			return m_ShowHorizontal;
		}
		set
		{
			m_ShowHorizontal = value;
			UpdateScrollers(m_ShowHorizontal, m_ShowVertical);
		}
	}

	public bool showVertical
	{
		get
		{
			return m_ShowVertical;
		}
		set
		{
			m_ShowVertical = value;
			UpdateScrollers(m_ShowHorizontal, m_ShowVertical);
		}
	}

	internal bool needsHorizontal => showHorizontal || scrollableWidth > 0f;

	internal bool needsVertical => showVertical || scrollableHeight > 0f;

	public Vector2 scrollOffset
	{
		get
		{
			return new Vector2(horizontalScroller.value, verticalScroller.value);
		}
		set
		{
			if (value != scrollOffset)
			{
				horizontalScroller.value = value.x;
				verticalScroller.value = value.y;
				UpdateContentViewTransform();
			}
		}
	}

	public float horizontalPageSize
	{
		get
		{
			return horizontalScroller.slider.pageSize;
		}
		set
		{
			horizontalScroller.slider.pageSize = value;
		}
	}

	public float verticalPageSize
	{
		get
		{
			return verticalScroller.slider.pageSize;
		}
		set
		{
			verticalScroller.slider.pageSize = value;
		}
	}

	internal float scrollableWidth => contentContainer.layout.width - contentViewport.layout.width;

	internal float scrollableHeight => contentContainer.layout.height - contentViewport.layout.height;

	private bool hasInertia => scrollDecelerationRate > 0f;

	public float scrollDecelerationRate
	{
		get
		{
			return m_ScrollDecelerationRate;
		}
		set
		{
			m_ScrollDecelerationRate = Mathf.Max(0f, value);
		}
	}

	public float elasticity
	{
		get
		{
			return m_Elasticity;
		}
		set
		{
			m_Elasticity = Mathf.Max(0f, value);
		}
	}

	public TouchScrollBehavior touchScrollBehavior
	{
		get
		{
			return m_TouchScrollBehavior;
		}
		set
		{
			m_TouchScrollBehavior = value;
			if (m_TouchScrollBehavior == TouchScrollBehavior.Clamped)
			{
				horizontalScroller.slider.clamped = true;
				verticalScroller.slider.clamped = true;
			}
			else
			{
				horizontalScroller.slider.clamped = false;
				verticalScroller.slider.clamped = false;
			}
		}
	}

	public VisualElement contentViewport { get; private set; }

	public Scroller horizontalScroller { get; private set; }

	public Scroller verticalScroller { get; private set; }

	public override VisualElement contentContainer => m_ContentContainer;

	private void UpdateContentViewTransform()
	{
		Vector3 position = contentContainer.transform.position;
		Vector2 vector = scrollOffset;
		if (needsVertical)
		{
			vector.y += contentContainer.resolvedStyle.top;
		}
		position.x = GUIUtility.RoundToPixelGrid(0f - vector.x);
		position.y = GUIUtility.RoundToPixelGrid(0f - vector.y);
		contentContainer.transform.position = position;
		IncrementVersion(VersionChangeType.Repaint);
	}

	public void ScrollTo(VisualElement child)
	{
		if (child == null)
		{
			throw new ArgumentNullException("child");
		}
		if (!contentContainer.Contains(child))
		{
			throw new ArgumentException("Cannot scroll to a VisualElement that is not a child of the ScrollView content-container.");
		}
		float num = 0f;
		float num2 = 0f;
		if (scrollableHeight > 0f)
		{
			num = GetYDeltaOffset(child);
			verticalScroller.value = scrollOffset.y + num;
		}
		if (scrollableWidth > 0f)
		{
			num2 = GetXDeltaOffset(child);
			horizontalScroller.value = scrollOffset.x + num2;
		}
		if (num != 0f || num2 != 0f)
		{
			UpdateContentViewTransform();
		}
	}

	private float GetXDeltaOffset(VisualElement child)
	{
		float num = contentContainer.transform.position.x * -1f;
		Rect rect = contentViewport.worldBound;
		float num2 = rect.xMin + num;
		float num3 = rect.xMax + num;
		Rect rect2 = child.worldBound;
		float num4 = rect2.xMin + num;
		float num5 = rect2.xMax + num;
		if ((num4 >= num2 && num5 <= num3) || float.IsNaN(num4) || float.IsNaN(num5))
		{
			return 0f;
		}
		float deltaDistance = GetDeltaDistance(num2, num3, num4, num5);
		return deltaDistance * horizontalScroller.highValue / scrollableWidth;
	}

	private float GetYDeltaOffset(VisualElement child)
	{
		float num = contentContainer.transform.position.y * -1f;
		Rect rect = contentViewport.worldBound;
		float num2 = rect.yMin + num;
		float num3 = rect.yMax + num;
		Rect rect2 = child.worldBound;
		float num4 = rect2.yMin + num;
		float num5 = rect2.yMax + num;
		if ((num4 >= num2 && num5 <= num3) || float.IsNaN(num4) || float.IsNaN(num5))
		{
			return 0f;
		}
		float deltaDistance = GetDeltaDistance(num2, num3, num4, num5);
		return deltaDistance * verticalScroller.highValue / scrollableHeight;
	}

	private float GetDeltaDistance(float viewMin, float viewMax, float childBoundaryMin, float childBoundaryMax)
	{
		float num = viewMax - viewMin;
		float num2 = childBoundaryMax - childBoundaryMin;
		if (num2 > num)
		{
			if (viewMin > childBoundaryMin && childBoundaryMax > viewMax)
			{
				return 0f;
			}
			return (childBoundaryMin > viewMin) ? (childBoundaryMin - viewMin) : (childBoundaryMax - viewMax);
		}
		float num3 = childBoundaryMax - viewMax;
		if (num3 < -1f)
		{
			num3 = childBoundaryMin - viewMin;
		}
		return num3;
	}

	public ScrollView()
		: this(ScrollViewMode.Vertical)
	{
	}

	public ScrollView(ScrollViewMode scrollViewMode)
	{
		AddToClassList(ussClassName);
		contentViewport = new VisualElement
		{
			name = "unity-content-viewport"
		};
		contentViewport.AddToClassList(viewportUssClassName);
		contentViewport.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
		contentViewport.RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
		contentViewport.RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
		base.hierarchy.Add(contentViewport);
		m_ContentContainer = new VisualElement
		{
			name = "unity-content-container"
		};
		m_ContentContainer.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
		m_ContentContainer.AddToClassList(contentUssClassName);
		m_ContentContainer.usageHints = UsageHints.GroupTransform;
		contentViewport.Add(m_ContentContainer);
		SetScrollViewMode(scrollViewMode);
		horizontalScroller = new Scroller(0f, 2.1474836E+09f, delegate(float value)
		{
			scrollOffset = new Vector2(value, scrollOffset.y);
			UpdateContentViewTransform();
		}, SliderDirection.Horizontal)
		{
			viewDataKey = "HorizontalScroller",
			visible = false
		};
		horizontalScroller.AddToClassList(hScrollerUssClassName);
		base.hierarchy.Add(horizontalScroller);
		verticalScroller = new Scroller(0f, 2.1474836E+09f, delegate(float value)
		{
			scrollOffset = new Vector2(scrollOffset.x, value);
			UpdateContentViewTransform();
		})
		{
			viewDataKey = "VerticalScroller",
			visible = false
		};
		verticalScroller.AddToClassList(vScrollerUssClassName);
		base.hierarchy.Add(verticalScroller);
		touchScrollBehavior = TouchScrollBehavior.Clamped;
		RegisterCallback<WheelEvent>(OnScrollWheel);
		scrollOffset = Vector2.zero;
	}

	internal void SetScrollViewMode(ScrollViewMode scrollViewMode)
	{
		RemoveFromClassList(verticalVariantUssClassName);
		RemoveFromClassList(horizontalVariantUssClassName);
		RemoveFromClassList(verticalHorizontalVariantUssClassName);
		RemoveFromClassList(scrollVariantUssClassName);
		switch (scrollViewMode)
		{
		case ScrollViewMode.Vertical:
			AddToClassList(verticalVariantUssClassName);
			AddToClassList(scrollVariantUssClassName);
			break;
		case ScrollViewMode.Horizontal:
			AddToClassList(horizontalVariantUssClassName);
			AddToClassList(scrollVariantUssClassName);
			break;
		case ScrollViewMode.VerticalAndHorizontal:
			AddToClassList(scrollVariantUssClassName);
			AddToClassList(verticalHorizontalVariantUssClassName);
			break;
		}
	}

	private void OnAttachToPanel(AttachToPanelEvent evt)
	{
		if (evt.destinationPanel != null && evt.destinationPanel.contextType == ContextType.Player)
		{
			contentViewport.RegisterCallback<PointerDownEvent>(OnPointerDown);
			contentViewport.RegisterCallback<PointerMoveEvent>(OnPointerMove);
			contentViewport.RegisterCallback<PointerUpEvent>(OnPointerUp);
		}
	}

	private void OnDetachFromPanel(DetachFromPanelEvent evt)
	{
		if (evt.originPanel != null && evt.originPanel.contextType == ContextType.Player)
		{
			contentViewport.UnregisterCallback<PointerDownEvent>(OnPointerDown);
			contentViewport.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
			contentViewport.UnregisterCallback<PointerUpEvent>(OnPointerUp);
		}
	}

	private void OnGeometryChanged(GeometryChangedEvent evt)
	{
		if (!(evt.oldRect.size == evt.newRect.size))
		{
			bool flag = needsVertical;
			bool flag2 = needsHorizontal;
			if (evt.layoutPass > 0)
			{
				flag = flag || verticalScroller.visible;
				flag2 = flag2 || horizontalScroller.visible;
			}
			UpdateScrollers(flag2, flag);
			UpdateContentViewTransform();
		}
	}

	private static float ComputeElasticOffset(float deltaPointer, float initialScrollOffset, float lowLimit, float hardLowLimit, float highLimit, float hardHighLimit)
	{
		initialScrollOffset = Mathf.Max(initialScrollOffset, hardLowLimit * 0.95f);
		initialScrollOffset = Mathf.Min(initialScrollOffset, hardHighLimit * 0.95f);
		float num3;
		float num;
		if (initialScrollOffset < lowLimit && hardLowLimit < lowLimit)
		{
			num = lowLimit - hardLowLimit;
			float num2 = (lowLimit - initialScrollOffset) / num;
			num3 = num2 * num / (1f - num2);
			num3 += deltaPointer;
			initialScrollOffset = lowLimit;
		}
		else if (initialScrollOffset > highLimit && hardHighLimit > highLimit)
		{
			num = hardHighLimit - highLimit;
			float num4 = (initialScrollOffset - highLimit) / num;
			num3 = -1f * num4 * num / (1f - num4);
			num3 += deltaPointer;
			initialScrollOffset = highLimit;
		}
		else
		{
			num3 = deltaPointer;
		}
		float num5 = initialScrollOffset - num3;
		float num6;
		if (num5 < lowLimit)
		{
			num3 = lowLimit - num5;
			initialScrollOffset = lowLimit;
			num = lowLimit - hardLowLimit;
			num6 = 1f;
		}
		else
		{
			if (num5 <= highLimit)
			{
				return num5;
			}
			num3 = num5 - highLimit;
			initialScrollOffset = highLimit;
			num = hardHighLimit - highLimit;
			num6 = -1f;
		}
		if (Mathf.Abs(num3) < 1E-30f)
		{
			return initialScrollOffset;
		}
		float num7 = num3 / (num3 + num);
		num7 *= num;
		num7 *= num6;
		return initialScrollOffset - num7;
	}

	private void ComputeInitialSpringBackVelocity()
	{
		if (touchScrollBehavior != TouchScrollBehavior.Elastic)
		{
			m_SpringBackVelocity = Vector2.zero;
			return;
		}
		if (scrollOffset.x < m_LowBounds.x)
		{
			m_SpringBackVelocity.x = m_LowBounds.x - scrollOffset.x;
		}
		else if (scrollOffset.x > m_HighBounds.x)
		{
			m_SpringBackVelocity.x = m_HighBounds.x - scrollOffset.x;
		}
		else
		{
			m_SpringBackVelocity.x = 0f;
		}
		if (scrollOffset.y < m_LowBounds.y)
		{
			m_SpringBackVelocity.y = m_LowBounds.y - scrollOffset.y;
		}
		else if (scrollOffset.y > m_HighBounds.y)
		{
			m_SpringBackVelocity.y = m_HighBounds.y - scrollOffset.y;
		}
		else
		{
			m_SpringBackVelocity.y = 0f;
		}
	}

	private void SpringBack()
	{
		if (touchScrollBehavior != TouchScrollBehavior.Elastic)
		{
			m_SpringBackVelocity = Vector2.zero;
			return;
		}
		Vector2 vector = scrollOffset;
		if (vector.x < m_LowBounds.x)
		{
			vector.x = Mathf.SmoothDamp(vector.x, m_LowBounds.x, ref m_SpringBackVelocity.x, elasticity, float.PositiveInfinity, Time.unscaledDeltaTime);
			if (Mathf.Abs(m_SpringBackVelocity.x) < 1f)
			{
				m_SpringBackVelocity.x = 0f;
			}
		}
		else if (vector.x > m_HighBounds.x)
		{
			vector.x = Mathf.SmoothDamp(vector.x, m_HighBounds.x, ref m_SpringBackVelocity.x, elasticity, float.PositiveInfinity, Time.unscaledDeltaTime);
			if (Mathf.Abs(m_SpringBackVelocity.x) < 1f)
			{
				m_SpringBackVelocity.x = 0f;
			}
		}
		else
		{
			m_SpringBackVelocity.x = 0f;
		}
		if (vector.y < m_LowBounds.y)
		{
			vector.y = Mathf.SmoothDamp(vector.y, m_LowBounds.y, ref m_SpringBackVelocity.y, elasticity, float.PositiveInfinity, Time.unscaledDeltaTime);
			if (Mathf.Abs(m_SpringBackVelocity.y) < 1f)
			{
				m_SpringBackVelocity.y = 0f;
			}
		}
		else if (vector.y > m_HighBounds.y)
		{
			vector.y = Mathf.SmoothDamp(vector.y, m_HighBounds.y, ref m_SpringBackVelocity.y, elasticity, float.PositiveInfinity, Time.unscaledDeltaTime);
			if (Mathf.Abs(m_SpringBackVelocity.y) < 1f)
			{
				m_SpringBackVelocity.y = 0f;
			}
		}
		else
		{
			m_SpringBackVelocity.y = 0f;
		}
		scrollOffset = vector;
	}

	private void ApplyScrollInertia()
	{
		if (hasInertia && m_Velocity != Vector2.zero)
		{
			m_Velocity *= Mathf.Pow(scrollDecelerationRate, Time.unscaledDeltaTime);
			if (Mathf.Abs(m_Velocity.x) < 1f || (touchScrollBehavior == TouchScrollBehavior.Elastic && (scrollOffset.x < m_LowBounds.x || scrollOffset.x > m_HighBounds.x)))
			{
				m_Velocity.x = 0f;
			}
			if (Mathf.Abs(m_Velocity.y) < 1f || (touchScrollBehavior == TouchScrollBehavior.Elastic && (scrollOffset.y < m_LowBounds.y || scrollOffset.y > m_HighBounds.y)))
			{
				m_Velocity.y = 0f;
			}
			scrollOffset += m_Velocity * Time.unscaledDeltaTime;
		}
		else
		{
			m_Velocity = Vector2.zero;
		}
	}

	private void PostPointerUpAnimation()
	{
		ApplyScrollInertia();
		SpringBack();
		if (m_SpringBackVelocity == Vector2.zero && m_Velocity == Vector2.zero)
		{
			m_PostPointerUpAnimation.Pause();
		}
	}

	private void OnPointerDown(PointerDownEvent evt)
	{
		if (evt.pointerType != PointerType.mouse && evt.isPrimary && m_ScrollingPointerId == PointerId.invalidPointerId)
		{
			m_PostPointerUpAnimation?.Pause();
			m_ScrollingPointerId = evt.pointerId;
			m_PointerStartPosition = evt.position;
			m_StartPosition = scrollOffset;
			m_Velocity = Vector2.zero;
			m_SpringBackVelocity = Vector2.zero;
			m_LowBounds = new Vector2(Mathf.Min(horizontalScroller.lowValue, horizontalScroller.highValue), Mathf.Min(verticalScroller.lowValue, verticalScroller.highValue));
			m_HighBounds = new Vector2(Mathf.Max(horizontalScroller.lowValue, horizontalScroller.highValue), Mathf.Max(verticalScroller.lowValue, verticalScroller.highValue));
			evt.StopPropagation();
		}
	}

	private void OnPointerMove(PointerMoveEvent evt)
	{
		if (evt.pointerId == m_ScrollingPointerId)
		{
			Vector2 lhs = default(Vector2);
			if (touchScrollBehavior == TouchScrollBehavior.Clamped)
			{
				lhs = m_StartPosition - (new Vector2(evt.position.x, evt.position.y) - m_PointerStartPosition);
				lhs = Vector2.Max(lhs, m_LowBounds);
				lhs = Vector2.Min(lhs, m_HighBounds);
			}
			else if (touchScrollBehavior == TouchScrollBehavior.Elastic)
			{
				Vector2 vector = new Vector2(evt.position.x, evt.position.y) - m_PointerStartPosition;
				lhs.x = ComputeElasticOffset(vector.x, m_StartPosition.x, m_LowBounds.x, m_LowBounds.x - contentViewport.resolvedStyle.width, m_HighBounds.x, m_HighBounds.x + contentViewport.resolvedStyle.width);
				lhs.y = ComputeElasticOffset(vector.y, m_StartPosition.y, m_LowBounds.y, m_LowBounds.y - contentViewport.resolvedStyle.height, m_HighBounds.y, m_HighBounds.y + contentViewport.resolvedStyle.height);
			}
			else
			{
				lhs = m_StartPosition - (new Vector2(evt.position.x, evt.position.y) - m_PointerStartPosition);
			}
			if (hasInertia)
			{
				float unscaledDeltaTime = Time.unscaledDeltaTime;
				Vector2 b = (lhs - scrollOffset) / unscaledDeltaTime;
				m_Velocity = Vector2.Lerp(m_Velocity, b, unscaledDeltaTime * 10f);
			}
			scrollOffset = lhs;
			evt.currentTarget.CapturePointer(evt.pointerId);
			evt.StopPropagation();
		}
	}

	private void OnPointerUp(PointerUpEvent evt)
	{
		if (evt.pointerId != m_ScrollingPointerId)
		{
			return;
		}
		evt.currentTarget.ReleasePointer(evt.pointerId);
		evt.StopPropagation();
		if (touchScrollBehavior == TouchScrollBehavior.Elastic || hasInertia)
		{
			ComputeInitialSpringBackVelocity();
			if (m_PostPointerUpAnimation == null)
			{
				m_PostPointerUpAnimation = base.schedule.Execute(PostPointerUpAnimation).Every(30L);
			}
			else
			{
				m_PostPointerUpAnimation.Resume();
			}
		}
		m_ScrollingPointerId = PointerId.invalidPointerId;
	}

	private void UpdateScrollers(bool displayHorizontal, bool displayVertical)
	{
		float factor = ((contentContainer.layout.width > 1E-30f) ? (contentViewport.layout.width / contentContainer.layout.width) : 1f);
		float factor2 = ((contentContainer.layout.height > 1E-30f) ? (contentViewport.layout.height / contentContainer.layout.height) : 1f);
		horizontalScroller.Adjust(factor);
		verticalScroller.Adjust(factor2);
		horizontalScroller.SetEnabled(contentContainer.layout.width - contentViewport.layout.width > 0f);
		verticalScroller.SetEnabled(contentContainer.layout.height - contentViewport.layout.height > 0f);
		contentViewport.style.marginRight = (displayVertical ? verticalScroller.layout.width : 0f);
		horizontalScroller.style.right = (displayVertical ? verticalScroller.layout.width : 0f);
		contentViewport.style.marginBottom = (displayHorizontal ? horizontalScroller.layout.height : 0f);
		verticalScroller.style.bottom = (displayHorizontal ? horizontalScroller.layout.height : 0f);
		if (displayHorizontal && scrollableWidth > 0f)
		{
			horizontalScroller.lowValue = 0f;
			horizontalScroller.highValue = scrollableWidth;
		}
		else
		{
			horizontalScroller.value = 0f;
		}
		if (displayVertical && scrollableHeight > 0f)
		{
			verticalScroller.lowValue = 0f;
			verticalScroller.highValue = scrollableHeight;
		}
		else
		{
			verticalScroller.value = 0f;
		}
		if (horizontalScroller.visible != displayHorizontal)
		{
			horizontalScroller.visible = displayHorizontal;
		}
		if (verticalScroller.visible != displayVertical)
		{
			verticalScroller.visible = displayVertical;
		}
	}

	private void OnScrollWheel(WheelEvent evt)
	{
		float value = verticalScroller.value;
		if (contentContainer.layout.height - base.layout.height > 0f)
		{
			if (evt.delta.y < 0f)
			{
				verticalScroller.ScrollPageUp(Mathf.Abs(evt.delta.y));
			}
			else if (evt.delta.y > 0f)
			{
				verticalScroller.ScrollPageDown(Mathf.Abs(evt.delta.y));
			}
		}
		if (verticalScroller.value != value)
		{
			evt.StopPropagation();
		}
	}
}
