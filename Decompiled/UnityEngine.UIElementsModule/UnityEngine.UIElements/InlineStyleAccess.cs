#define UNITY_ASSERTIONS
using System;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.UIElements.StyleSheets;
using UnityEngine.Yoga;

namespace UnityEngine.UIElements;

internal class InlineStyleAccess : StyleValueCollection, IStyle
{
	internal struct InlineRule
	{
		public StyleSheet sheet;

		public StyleProperty[] properties;

		public StylePropertyId[] propertyIds;
	}

	private static StylePropertyReader s_StylePropertyReader = new StylePropertyReader();

	private bool m_HasInlineCursor;

	private StyleCursor m_InlineCursor;

	private InlineRule m_InlineRule;

	private VisualElement ve { get; set; }

	public InlineRule inlineRule => m_InlineRule;

	StyleCursor IStyle.cursor
	{
		get
		{
			StyleCursor value = default(StyleCursor);
			if (TryGetInlineCursor(ref value))
			{
				return value;
			}
			return StyleKeyword.Null;
		}
		set
		{
			if (SetInlineCursor(value, ve.sharedStyle.cursor))
			{
				ve.IncrementVersion(VersionChangeType.Styles);
			}
		}
	}

	StyleEnum<Align> IStyle.alignContent
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.AlignContent);
			return new StyleEnum<Align>((Align)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<Align> inlineValue = new StyleEnum<Align>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.AlignContent, inlineValue, ve.sharedStyle.alignContent))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.AlignContent = (YogaAlign)ve.computedStyle.alignContent.value;
			}
		}
	}

	StyleEnum<Align> IStyle.alignItems
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.AlignItems);
			return new StyleEnum<Align>((Align)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<Align> inlineValue = new StyleEnum<Align>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.AlignItems, inlineValue, ve.sharedStyle.alignItems))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.AlignItems = (YogaAlign)ve.computedStyle.alignItems.value;
			}
		}
	}

	StyleEnum<Align> IStyle.alignSelf
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.AlignSelf);
			return new StyleEnum<Align>((Align)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<Align> inlineValue = new StyleEnum<Align>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.AlignSelf, inlineValue, ve.sharedStyle.alignSelf))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.AlignSelf = (YogaAlign)ve.computedStyle.alignSelf.value;
			}
		}
	}

	StyleColor IStyle.backgroundColor
	{
		get
		{
			return GetStyleColor(StylePropertyId.BackgroundColor);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BackgroundColor, value, ve.sharedStyle.backgroundColor))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleBackground IStyle.backgroundImage
	{
		get
		{
			return GetStyleBackground(StylePropertyId.BackgroundImage);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BackgroundImage, value, ve.sharedStyle.backgroundImage))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleColor IStyle.borderBottomColor
	{
		get
		{
			return GetStyleColor(StylePropertyId.BorderBottomColor);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderBottomColor, value, ve.sharedStyle.borderBottomColor))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleLength IStyle.borderBottomLeftRadius
	{
		get
		{
			return GetStyleLength(StylePropertyId.BorderBottomLeftRadius);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderBottomLeftRadius, value, ve.sharedStyle.borderBottomLeftRadius))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.BorderRadius | VersionChangeType.Repaint);
			}
		}
	}

	StyleLength IStyle.borderBottomRightRadius
	{
		get
		{
			return GetStyleLength(StylePropertyId.BorderBottomRightRadius);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderBottomRightRadius, value, ve.sharedStyle.borderBottomRightRadius))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.BorderRadius | VersionChangeType.Repaint);
			}
		}
	}

	StyleFloat IStyle.borderBottomWidth
	{
		get
		{
			return GetStyleFloat(StylePropertyId.BorderBottomWidth);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderBottomWidth, value, ve.sharedStyle.borderBottomWidth))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles | VersionChangeType.BorderWidth | VersionChangeType.Repaint);
				ve.yogaNode.BorderBottomWidth = ve.computedStyle.borderBottomWidth.value;
			}
		}
	}

	StyleColor IStyle.borderLeftColor
	{
		get
		{
			return GetStyleColor(StylePropertyId.BorderLeftColor);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderLeftColor, value, ve.sharedStyle.borderLeftColor))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleFloat IStyle.borderLeftWidth
	{
		get
		{
			return GetStyleFloat(StylePropertyId.BorderLeftWidth);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderLeftWidth, value, ve.sharedStyle.borderLeftWidth))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles | VersionChangeType.BorderWidth | VersionChangeType.Repaint);
				ve.yogaNode.BorderLeftWidth = ve.computedStyle.borderLeftWidth.value;
			}
		}
	}

	StyleColor IStyle.borderRightColor
	{
		get
		{
			return GetStyleColor(StylePropertyId.BorderRightColor);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderRightColor, value, ve.sharedStyle.borderRightColor))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleFloat IStyle.borderRightWidth
	{
		get
		{
			return GetStyleFloat(StylePropertyId.BorderRightWidth);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderRightWidth, value, ve.sharedStyle.borderRightWidth))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles | VersionChangeType.BorderWidth | VersionChangeType.Repaint);
				ve.yogaNode.BorderRightWidth = ve.computedStyle.borderRightWidth.value;
			}
		}
	}

	StyleColor IStyle.borderTopColor
	{
		get
		{
			return GetStyleColor(StylePropertyId.BorderTopColor);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderTopColor, value, ve.sharedStyle.borderTopColor))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleLength IStyle.borderTopLeftRadius
	{
		get
		{
			return GetStyleLength(StylePropertyId.BorderTopLeftRadius);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderTopLeftRadius, value, ve.sharedStyle.borderTopLeftRadius))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.BorderRadius | VersionChangeType.Repaint);
			}
		}
	}

	StyleLength IStyle.borderTopRightRadius
	{
		get
		{
			return GetStyleLength(StylePropertyId.BorderTopRightRadius);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderTopRightRadius, value, ve.sharedStyle.borderTopRightRadius))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.BorderRadius | VersionChangeType.Repaint);
			}
		}
	}

	StyleFloat IStyle.borderTopWidth
	{
		get
		{
			return GetStyleFloat(StylePropertyId.BorderTopWidth);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.BorderTopWidth, value, ve.sharedStyle.borderTopWidth))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles | VersionChangeType.BorderWidth | VersionChangeType.Repaint);
				ve.yogaNode.BorderTopWidth = ve.computedStyle.borderTopWidth.value;
			}
		}
	}

	StyleLength IStyle.bottom
	{
		get
		{
			return GetStyleLength(StylePropertyId.Bottom);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.Bottom, value, ve.sharedStyle.bottom))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.Bottom = ve.computedStyle.bottom.ToYogaValue();
			}
		}
	}

	StyleColor IStyle.color
	{
		get
		{
			return GetStyleColor(StylePropertyId.Color);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.Color, value, ve.sharedStyle.color))
			{
				ve.IncrementVersion(VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleEnum<DisplayStyle> IStyle.display
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.Display);
			return new StyleEnum<DisplayStyle>((DisplayStyle)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<DisplayStyle> inlineValue = new StyleEnum<DisplayStyle>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.Display, inlineValue, ve.sharedStyle.display))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.Display = (YogaDisplay)ve.computedStyle.display.value;
			}
		}
	}

	StyleLength IStyle.flexBasis
	{
		get
		{
			return GetStyleLength(StylePropertyId.FlexBasis);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.FlexBasis, value, ve.sharedStyle.flexBasis))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.FlexBasis = ve.computedStyle.flexBasis.ToYogaValue();
			}
		}
	}

	StyleEnum<FlexDirection> IStyle.flexDirection
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.FlexDirection);
			return new StyleEnum<FlexDirection>((FlexDirection)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<FlexDirection> inlineValue = new StyleEnum<FlexDirection>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.FlexDirection, inlineValue, ve.sharedStyle.flexDirection))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.FlexDirection = (YogaFlexDirection)ve.computedStyle.flexDirection.value;
			}
		}
	}

	StyleFloat IStyle.flexGrow
	{
		get
		{
			return GetStyleFloat(StylePropertyId.FlexGrow);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.FlexGrow, value, ve.sharedStyle.flexGrow))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.FlexGrow = ve.computedStyle.flexGrow.value;
			}
		}
	}

	StyleFloat IStyle.flexShrink
	{
		get
		{
			return GetStyleFloat(StylePropertyId.FlexShrink);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.FlexShrink, value, ve.sharedStyle.flexShrink))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.FlexShrink = ve.computedStyle.flexShrink.value;
			}
		}
	}

	StyleEnum<Wrap> IStyle.flexWrap
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.FlexWrap);
			return new StyleEnum<Wrap>((Wrap)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<Wrap> inlineValue = new StyleEnum<Wrap>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.FlexWrap, inlineValue, ve.sharedStyle.flexWrap))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.Wrap = (YogaWrap)ve.computedStyle.flexWrap.value;
			}
		}
	}

	StyleLength IStyle.fontSize
	{
		get
		{
			return GetStyleLength(StylePropertyId.FontSize);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.FontSize, value, ve.sharedStyle.fontSize))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Styles);
			}
		}
	}

	StyleLength IStyle.height
	{
		get
		{
			return GetStyleLength(StylePropertyId.Height);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.Height, value, ve.sharedStyle.height))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.Height = ve.computedStyle.height.ToYogaValue();
			}
		}
	}

	StyleEnum<Justify> IStyle.justifyContent
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.JustifyContent);
			return new StyleEnum<Justify>((Justify)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<Justify> inlineValue = new StyleEnum<Justify>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.JustifyContent, inlineValue, ve.sharedStyle.justifyContent))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.JustifyContent = (YogaJustify)ve.computedStyle.justifyContent.value;
			}
		}
	}

	StyleLength IStyle.left
	{
		get
		{
			return GetStyleLength(StylePropertyId.Left);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.Left, value, ve.sharedStyle.left))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.Left = ve.computedStyle.left.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.marginBottom
	{
		get
		{
			return GetStyleLength(StylePropertyId.MarginBottom);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.MarginBottom, value, ve.sharedStyle.marginBottom))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.MarginBottom = ve.computedStyle.marginBottom.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.marginLeft
	{
		get
		{
			return GetStyleLength(StylePropertyId.MarginLeft);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.MarginLeft, value, ve.sharedStyle.marginLeft))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.MarginLeft = ve.computedStyle.marginLeft.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.marginRight
	{
		get
		{
			return GetStyleLength(StylePropertyId.MarginRight);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.MarginRight, value, ve.sharedStyle.marginRight))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.MarginRight = ve.computedStyle.marginRight.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.marginTop
	{
		get
		{
			return GetStyleLength(StylePropertyId.MarginTop);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.MarginTop, value, ve.sharedStyle.marginTop))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.MarginTop = ve.computedStyle.marginTop.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.maxHeight
	{
		get
		{
			return GetStyleLength(StylePropertyId.MaxHeight);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.MaxHeight, value, ve.sharedStyle.maxHeight))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.MaxHeight = ve.computedStyle.maxHeight.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.maxWidth
	{
		get
		{
			return GetStyleLength(StylePropertyId.MaxWidth);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.MaxWidth, value, ve.sharedStyle.maxWidth))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.MaxWidth = ve.computedStyle.maxWidth.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.minHeight
	{
		get
		{
			return GetStyleLength(StylePropertyId.MinHeight);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.MinHeight, value, ve.sharedStyle.minHeight))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.MinHeight = ve.computedStyle.minHeight.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.minWidth
	{
		get
		{
			return GetStyleLength(StylePropertyId.MinWidth);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.MinWidth, value, ve.sharedStyle.minWidth))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.MinWidth = ve.computedStyle.minWidth.ToYogaValue();
			}
		}
	}

	StyleFloat IStyle.opacity
	{
		get
		{
			return GetStyleFloat(StylePropertyId.Opacity);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.Opacity, value, ve.sharedStyle.opacity))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Opacity);
			}
		}
	}

	StyleEnum<Overflow> IStyle.overflow
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.Overflow);
			return new StyleEnum<Overflow>((Overflow)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<OverflowInternal> inlineValue = new StyleEnum<OverflowInternal>((OverflowInternal)value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.Overflow, inlineValue, ve.sharedStyle.overflow))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles | VersionChangeType.Overflow);
				ve.yogaNode.Overflow = (YogaOverflow)ve.computedStyle.overflow.value;
			}
		}
	}

	StyleLength IStyle.paddingBottom
	{
		get
		{
			return GetStyleLength(StylePropertyId.PaddingBottom);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.PaddingBottom, value, ve.sharedStyle.paddingBottom))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.PaddingBottom = ve.computedStyle.paddingBottom.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.paddingLeft
	{
		get
		{
			return GetStyleLength(StylePropertyId.PaddingLeft);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.PaddingLeft, value, ve.sharedStyle.paddingLeft))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.PaddingLeft = ve.computedStyle.paddingLeft.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.paddingRight
	{
		get
		{
			return GetStyleLength(StylePropertyId.PaddingRight);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.PaddingRight, value, ve.sharedStyle.paddingRight))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.PaddingRight = ve.computedStyle.paddingRight.ToYogaValue();
			}
		}
	}

	StyleLength IStyle.paddingTop
	{
		get
		{
			return GetStyleLength(StylePropertyId.PaddingTop);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.PaddingTop, value, ve.sharedStyle.paddingTop))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.PaddingTop = ve.computedStyle.paddingTop.ToYogaValue();
			}
		}
	}

	StyleEnum<Position> IStyle.position
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.Position);
			return new StyleEnum<Position>((Position)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<Position> inlineValue = new StyleEnum<Position>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.Position, inlineValue, ve.sharedStyle.position))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.PositionType = (YogaPositionType)ve.computedStyle.position.value;
			}
		}
	}

	StyleLength IStyle.right
	{
		get
		{
			return GetStyleLength(StylePropertyId.Right);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.Right, value, ve.sharedStyle.right))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.Right = ve.computedStyle.right.ToYogaValue();
			}
		}
	}

	StyleEnum<TextOverflow> IStyle.textOverflow
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.TextOverflow);
			return new StyleEnum<TextOverflow>((TextOverflow)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<TextOverflow> inlineValue = new StyleEnum<TextOverflow>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.TextOverflow, inlineValue, ve.sharedStyle.textOverflow))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleLength IStyle.top
	{
		get
		{
			return GetStyleLength(StylePropertyId.Top);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.Top, value, ve.sharedStyle.top))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.Top = ve.computedStyle.top.ToYogaValue();
			}
		}
	}

	StyleColor IStyle.unityBackgroundImageTintColor
	{
		get
		{
			return GetStyleColor(StylePropertyId.UnityBackgroundImageTintColor);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.UnityBackgroundImageTintColor, value, ve.sharedStyle.unityBackgroundImageTintColor))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleEnum<ScaleMode> IStyle.unityBackgroundScaleMode
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.UnityBackgroundScaleMode);
			return new StyleEnum<ScaleMode>((ScaleMode)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<ScaleMode> inlineValue = new StyleEnum<ScaleMode>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.UnityBackgroundScaleMode, inlineValue, ve.sharedStyle.unityBackgroundScaleMode))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleFont IStyle.unityFont
	{
		get
		{
			return GetStyleFont(StylePropertyId.UnityFont);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.UnityFont, value, ve.sharedStyle.unityFont))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleEnum<FontStyle> IStyle.unityFontStyleAndWeight
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.UnityFontStyleAndWeight);
			return new StyleEnum<FontStyle>((FontStyle)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<FontStyle> inlineValue = new StyleEnum<FontStyle>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.UnityFontStyleAndWeight, inlineValue, ve.sharedStyle.unityFontStyleAndWeight))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleEnum<OverflowClipBox> IStyle.unityOverflowClipBox
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.UnityOverflowClipBox);
			return new StyleEnum<OverflowClipBox>((OverflowClipBox)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<OverflowClipBox> inlineValue = new StyleEnum<OverflowClipBox>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.UnityOverflowClipBox, inlineValue, ve.sharedStyle.unityOverflowClipBox))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleInt IStyle.unitySliceBottom
	{
		get
		{
			return GetStyleInt(StylePropertyId.UnitySliceBottom);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.UnitySliceBottom, value, ve.sharedStyle.unitySliceBottom))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleInt IStyle.unitySliceLeft
	{
		get
		{
			return GetStyleInt(StylePropertyId.UnitySliceLeft);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.UnitySliceLeft, value, ve.sharedStyle.unitySliceLeft))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleInt IStyle.unitySliceRight
	{
		get
		{
			return GetStyleInt(StylePropertyId.UnitySliceRight);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.UnitySliceRight, value, ve.sharedStyle.unitySliceRight))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleInt IStyle.unitySliceTop
	{
		get
		{
			return GetStyleInt(StylePropertyId.UnitySliceTop);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.UnitySliceTop, value, ve.sharedStyle.unitySliceTop))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleEnum<TextAnchor> IStyle.unityTextAlign
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.UnityTextAlign);
			return new StyleEnum<TextAnchor>((TextAnchor)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<TextAnchor> inlineValue = new StyleEnum<TextAnchor>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.UnityTextAlign, inlineValue, ve.sharedStyle.unityTextAlign))
			{
				ve.IncrementVersion(VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleEnum<TextOverflowPosition> IStyle.unityTextOverflowPosition
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.UnityTextOverflowPosition);
			return new StyleEnum<TextOverflowPosition>((TextOverflowPosition)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<TextOverflowPosition> inlineValue = new StyleEnum<TextOverflowPosition>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.UnityTextOverflowPosition, inlineValue, ve.sharedStyle.unityTextOverflowPosition))
			{
				ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleEnum<Visibility> IStyle.visibility
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.Visibility);
			return new StyleEnum<Visibility>((Visibility)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<Visibility> inlineValue = new StyleEnum<Visibility>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.Visibility, inlineValue, ve.sharedStyle.visibility))
			{
				ve.IncrementVersion(VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
			}
		}
	}

	StyleEnum<WhiteSpace> IStyle.whiteSpace
	{
		get
		{
			StyleInt styleInt = GetStyleInt(StylePropertyId.WhiteSpace);
			return new StyleEnum<WhiteSpace>((WhiteSpace)styleInt.value, styleInt.keyword);
		}
		set
		{
			StyleEnum<WhiteSpace> inlineValue = new StyleEnum<WhiteSpace>(value.value, value.keyword);
			if (SetStyleValue(StylePropertyId.WhiteSpace, inlineValue, ve.sharedStyle.whiteSpace))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Styles);
			}
		}
	}

	StyleLength IStyle.width
	{
		get
		{
			return GetStyleLength(StylePropertyId.Width);
		}
		set
		{
			if (SetStyleValue(StylePropertyId.Width, value, ve.sharedStyle.width))
			{
				ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
				ve.yogaNode.Width = ve.computedStyle.width.ToYogaValue();
			}
		}
	}

	public InlineStyleAccess(VisualElement ve)
	{
		this.ve = ve;
		if (ve.computedStyle.isShared)
		{
			ComputedStyle computedStyle = ComputedStyle.Create(isShared: false);
			computedStyle.CopyShared(ve.m_SharedStyle);
			ve.m_Style = computedStyle;
		}
	}

	~InlineStyleAccess()
	{
		StyleValue value = default(StyleValue);
		if (TryGetStyleValue(StylePropertyId.BackgroundImage, ref value) && value.resource.IsAllocated)
		{
			value.resource.Free();
		}
		if (TryGetStyleValue(StylePropertyId.UnityFont, ref value) && value.resource.IsAllocated)
		{
			value.resource.Free();
		}
	}

	public void SetInlineRule(StyleSheet sheet, StyleRule rule)
	{
		m_InlineRule.sheet = sheet;
		m_InlineRule.properties = rule.properties;
		m_InlineRule.propertyIds = StyleSheetCache.GetPropertyIds(rule);
		ApplyInlineStyles(ve.sharedStyle);
	}

	public void ApplyInlineStyles(ComputedStyle sharedStyle)
	{
		Debug.Assert(!ve.m_Style.isShared);
		ve.m_Style.CopyShared(sharedStyle);
		if (m_InlineRule.sheet != null)
		{
			ComputedStyle parentStyle = ve.hierarchy.parent?.computedStyle;
			s_StylePropertyReader.SetInlineContext(m_InlineRule.sheet, m_InlineRule.properties, m_InlineRule.propertyIds);
			ve.m_Style.ApplyProperties(s_StylePropertyReader, parentStyle);
		}
		foreach (StyleValue value in m_Values)
		{
			ApplyStyleValue(value);
		}
		if (ve.style.cursor != StyleKeyword.Null)
		{
			ve.computedStyle.ApplyStyleCursor(ve.style.cursor);
		}
	}

	private bool SetStyleValue(StylePropertyId id, StyleLength inlineValue, StyleLength sharedValue)
	{
		StyleValue value = default(StyleValue);
		if (TryGetStyleValue(id, ref value))
		{
			if (value.length == inlineValue.value && value.keyword == inlineValue.keyword)
			{
				return false;
			}
		}
		else if (inlineValue.keyword == StyleKeyword.Null)
		{
			return false;
		}
		value.id = id;
		value.keyword = inlineValue.keyword;
		value.length = inlineValue.value;
		SetStyleValue(value);
		if (inlineValue.keyword == StyleKeyword.Null)
		{
			value.keyword = sharedValue.keyword;
			value.length = sharedValue.value;
		}
		ApplyStyleValue(value);
		return true;
	}

	private bool SetStyleValue(StylePropertyId id, StyleFloat inlineValue, StyleFloat sharedValue)
	{
		StyleValue value = default(StyleValue);
		if (TryGetStyleValue(id, ref value))
		{
			if (value.number == inlineValue.value && value.keyword == inlineValue.keyword)
			{
				return false;
			}
		}
		else if (inlineValue.keyword == StyleKeyword.Null)
		{
			return false;
		}
		value.id = id;
		value.keyword = inlineValue.keyword;
		value.number = inlineValue.value;
		SetStyleValue(value);
		if (inlineValue.keyword == StyleKeyword.Null)
		{
			value.keyword = sharedValue.keyword;
			value.number = sharedValue.value;
		}
		ApplyStyleValue(value);
		return true;
	}

	private bool SetStyleValue(StylePropertyId id, StyleInt inlineValue, StyleInt sharedValue)
	{
		StyleValue value = default(StyleValue);
		if (TryGetStyleValue(id, ref value))
		{
			if (value.number == (float)inlineValue.value && value.keyword == inlineValue.keyword)
			{
				return false;
			}
		}
		else if (inlineValue.keyword == StyleKeyword.Null)
		{
			return false;
		}
		value.id = id;
		value.keyword = inlineValue.keyword;
		value.number = inlineValue.value;
		SetStyleValue(value);
		if (inlineValue.keyword == StyleKeyword.Null)
		{
			value.keyword = sharedValue.keyword;
			value.number = sharedValue.value;
		}
		ApplyStyleValue(value);
		return true;
	}

	private bool SetStyleValue(StylePropertyId id, StyleColor inlineValue, StyleColor sharedValue)
	{
		StyleValue value = default(StyleValue);
		if (TryGetStyleValue(id, ref value))
		{
			if (value.color == inlineValue.value && value.keyword == inlineValue.keyword)
			{
				return false;
			}
		}
		else if (inlineValue.keyword == StyleKeyword.Null)
		{
			return false;
		}
		value.id = id;
		value.keyword = inlineValue.keyword;
		value.color = inlineValue.value;
		SetStyleValue(value);
		if (inlineValue.keyword == StyleKeyword.Null)
		{
			value.keyword = sharedValue.keyword;
			value.color = sharedValue.value;
		}
		ApplyStyleValue(value);
		return true;
	}

	private bool SetStyleValue<T>(StylePropertyId id, StyleEnum<T> inlineValue, StyleEnum<T> sharedValue) where T : struct, IConvertible
	{
		StyleValue value = default(StyleValue);
		int num = UnsafeUtility.EnumToInt(inlineValue.value);
		if (TryGetStyleValue(id, ref value))
		{
			if (value.number == (float)num && value.keyword == inlineValue.keyword)
			{
				return false;
			}
		}
		else if (inlineValue.keyword == StyleKeyword.Null)
		{
			return false;
		}
		value.id = id;
		value.keyword = inlineValue.keyword;
		value.number = num;
		SetStyleValue(value);
		if (inlineValue.keyword == StyleKeyword.Null)
		{
			value.keyword = sharedValue.keyword;
			value.number = UnsafeUtility.EnumToInt(sharedValue.value);
		}
		ApplyStyleValue(value);
		return true;
	}

	private bool SetStyleValue(StylePropertyId id, StyleBackground inlineValue, StyleBackground sharedValue)
	{
		StyleValue value = default(StyleValue);
		if (TryGetStyleValue(id, ref value))
		{
			VectorImage vectorImage = (value.resource.IsAllocated ? (value.resource.Target as VectorImage) : null);
			Texture2D texture2D = (value.resource.IsAllocated ? (value.resource.Target as Texture2D) : null);
			if (vectorImage == inlineValue.value.vectorImage && texture2D == inlineValue.value.texture && value.keyword == inlineValue.keyword)
			{
				return false;
			}
			if (value.resource.IsAllocated)
			{
				value.resource.Free();
			}
		}
		else if (inlineValue.keyword == StyleKeyword.Null)
		{
			return false;
		}
		value.id = id;
		value.keyword = inlineValue.keyword;
		if (inlineValue.value.vectorImage != null)
		{
			value.resource = GCHandle.Alloc(inlineValue.value.vectorImage);
		}
		else if (inlineValue.value.texture != null)
		{
			value.resource = GCHandle.Alloc(inlineValue.value.texture);
		}
		else
		{
			value.resource = default(GCHandle);
		}
		SetStyleValue(value);
		if (inlineValue.keyword == StyleKeyword.Null)
		{
			value.keyword = sharedValue.keyword;
			if (sharedValue.value.texture != null)
			{
				value.resource = GCHandle.Alloc(sharedValue.value.texture);
			}
			else if (sharedValue.value.vectorImage != null)
			{
				value.resource = GCHandle.Alloc(sharedValue.value.vectorImage);
			}
			else
			{
				value.resource = default(GCHandle);
			}
		}
		ApplyStyleValue(value);
		return true;
	}

	private bool SetStyleValue(StylePropertyId id, StyleFont inlineValue, StyleFont sharedValue)
	{
		StyleValue value = default(StyleValue);
		if (TryGetStyleValue(id, ref value))
		{
			if (value.resource.IsAllocated)
			{
				Font font = (value.resource.IsAllocated ? (value.resource.Target as Font) : null);
				if (font == inlineValue.value && value.keyword == inlineValue.keyword)
				{
					return false;
				}
				if (value.resource.IsAllocated)
				{
					value.resource.Free();
				}
			}
		}
		else if (inlineValue.keyword == StyleKeyword.Null)
		{
			return false;
		}
		value.id = id;
		value.keyword = inlineValue.keyword;
		value.resource = ((inlineValue.value != null) ? GCHandle.Alloc(inlineValue.value) : default(GCHandle));
		SetStyleValue(value);
		if (inlineValue.keyword == StyleKeyword.Null)
		{
			value.keyword = sharedValue.keyword;
			value.resource = ((sharedValue.value != null) ? GCHandle.Alloc(sharedValue.value) : default(GCHandle));
		}
		ApplyStyleValue(value);
		return true;
	}

	private bool SetInlineCursor(StyleCursor inlineValue, StyleCursor sharedValue)
	{
		StyleCursor value = default(StyleCursor);
		if (TryGetInlineCursor(ref value))
		{
			if (value.value == inlineValue.value && value.keyword == inlineValue.keyword)
			{
				return false;
			}
		}
		else if (inlineValue.keyword == StyleKeyword.Null)
		{
			return false;
		}
		value.value = inlineValue.value;
		value.keyword = inlineValue.keyword;
		SetInlineCursor(value);
		if (value.keyword == StyleKeyword.Null)
		{
			value.keyword = sharedValue.keyword;
			value.value = sharedValue.value;
		}
		ve.computedStyle.ApplyStyleCursor(value);
		return true;
	}

	private void ApplyStyleValue(StyleValue value)
	{
		ComputedStyle parentStyle = ve.hierarchy.parent?.computedStyle;
		ve.computedStyle.ApplyStyleValue(value, parentStyle);
	}

	public bool TryGetInlineCursor(ref StyleCursor value)
	{
		if (m_HasInlineCursor)
		{
			value = m_InlineCursor;
			return true;
		}
		return false;
	}

	public void SetInlineCursor(StyleCursor value)
	{
		m_InlineCursor = value;
		m_HasInlineCursor = true;
	}
}
