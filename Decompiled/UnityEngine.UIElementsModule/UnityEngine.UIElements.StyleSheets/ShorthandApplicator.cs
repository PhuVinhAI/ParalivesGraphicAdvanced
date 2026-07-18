namespace UnityEngine.UIElements.StyleSheets;

internal static class ShorthandApplicator
{
	public static void ApplyBorderColor(StylePropertyReader reader, ComputedStyle computedStyle)
	{
		CompileBoxAreaNoKeyword(reader, out StyleColor top, out StyleColor right, out StyleColor bottom, out StyleColor left);
		computedStyle.nonInheritedData.borderTopColor = top;
		computedStyle.nonInheritedData.borderRightColor = right;
		computedStyle.nonInheritedData.borderBottomColor = bottom;
		computedStyle.nonInheritedData.borderLeftColor = left;
	}

	public static void ApplyBorderRadius(StylePropertyReader reader, ComputedStyle computedStyle)
	{
		CompileBoxAreaNoKeyword(reader, out StyleLength top, out StyleLength right, out StyleLength bottom, out StyleLength left);
		computedStyle.nonInheritedData.borderTopLeftRadius = top;
		computedStyle.nonInheritedData.borderTopRightRadius = right;
		computedStyle.nonInheritedData.borderBottomRightRadius = bottom;
		computedStyle.nonInheritedData.borderBottomLeftRadius = left;
	}

	public static void ApplyBorderWidth(StylePropertyReader reader, ComputedStyle computedStyle)
	{
		CompileBoxAreaNoKeyword(reader, out StyleFloat top, out StyleFloat right, out StyleFloat bottom, out StyleFloat left);
		computedStyle.nonInheritedData.borderTopWidth = top;
		computedStyle.nonInheritedData.borderRightWidth = right;
		computedStyle.nonInheritedData.borderBottomWidth = bottom;
		computedStyle.nonInheritedData.borderLeftWidth = left;
	}

	public static void ApplyFlex(StylePropertyReader reader, ComputedStyle computedStyle)
	{
		CompileFlexShorthand(reader, out var grow, out var shrink, out var basis);
		computedStyle.nonInheritedData.flexGrow = grow;
		computedStyle.nonInheritedData.flexShrink = shrink;
		computedStyle.nonInheritedData.flexBasis = basis;
	}

	public static void ApplyMargin(StylePropertyReader reader, ComputedStyle computedStyle)
	{
		CompileBoxArea(reader, out var top, out var right, out var bottom, out var left);
		computedStyle.nonInheritedData.marginTop = top;
		computedStyle.nonInheritedData.marginRight = right;
		computedStyle.nonInheritedData.marginBottom = bottom;
		computedStyle.nonInheritedData.marginLeft = left;
	}

	public static void ApplyPadding(StylePropertyReader reader, ComputedStyle computedStyle)
	{
		CompileBoxAreaNoKeyword(reader, out StyleLength top, out StyleLength right, out StyleLength bottom, out StyleLength left);
		computedStyle.nonInheritedData.paddingTop = top;
		computedStyle.nonInheritedData.paddingRight = right;
		computedStyle.nonInheritedData.paddingBottom = bottom;
		computedStyle.nonInheritedData.paddingLeft = left;
	}

	private static bool CompileFlexShorthand(StylePropertyReader reader, out StyleFloat grow, out StyleFloat shrink, out StyleLength basis)
	{
		grow = 0f;
		shrink = 1f;
		basis = StyleKeyword.Auto;
		bool flag = false;
		int valueCount = reader.valueCount;
		if (valueCount == 1 && reader.IsValueType(0, StyleValueType.Keyword))
		{
			if (reader.IsKeyword(0, StyleValueKeyword.None))
			{
				flag = true;
				grow = 0f;
				shrink = 0f;
				basis = StyleKeyword.Auto;
			}
			else if (reader.IsKeyword(0, StyleValueKeyword.Auto))
			{
				flag = true;
				grow = 1f;
				shrink = 1f;
				basis = StyleKeyword.Auto;
			}
		}
		else if (valueCount <= 3)
		{
			flag = true;
			grow = 0f;
			shrink = 1f;
			basis = Length.Percent(0f);
			bool flag2 = false;
			bool flag3 = false;
			for (int i = 0; i < valueCount && flag; i++)
			{
				StyleValueType valueType = reader.GetValueType(i);
				if (valueType == StyleValueType.Dimension || valueType == StyleValueType.Keyword)
				{
					if (flag3)
					{
						flag = false;
						break;
					}
					flag3 = true;
					switch (valueType)
					{
					case StyleValueType.Keyword:
						if (reader.IsKeyword(i, StyleValueKeyword.Auto))
						{
							basis = StyleKeyword.Auto;
						}
						break;
					case StyleValueType.Dimension:
						basis = reader.ReadStyleLength(i);
						break;
					}
					if (flag2 && i != valueCount - 1)
					{
						flag = false;
					}
				}
				else if (valueType == StyleValueType.Float)
				{
					StyleFloat styleFloat = reader.ReadStyleFloat(i);
					if (!flag2)
					{
						flag2 = true;
						grow = styleFloat;
					}
					else
					{
						shrink = styleFloat;
					}
				}
				else
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	private static void CompileBoxArea(StylePropertyReader reader, out StyleLength top, out StyleLength right, out StyleLength bottom, out StyleLength left)
	{
		top = 0f;
		right = 0f;
		bottom = 0f;
		left = 0f;
		switch (reader.valueCount)
		{
		case 0:
			break;
		case 1:
			top = (right = (bottom = (left = reader.ReadStyleLength(0))));
			break;
		case 2:
			top = (bottom = reader.ReadStyleLength(0));
			left = (right = reader.ReadStyleLength(1));
			break;
		case 3:
			top = reader.ReadStyleLength(0);
			left = (right = reader.ReadStyleLength(1));
			bottom = reader.ReadStyleLength(2);
			break;
		default:
			top = reader.ReadStyleLength(0);
			right = reader.ReadStyleLength(1);
			bottom = reader.ReadStyleLength(2);
			left = reader.ReadStyleLength(3);
			break;
		}
	}

	private static void CompileBoxAreaNoKeyword(StylePropertyReader reader, out StyleLength top, out StyleLength right, out StyleLength bottom, out StyleLength left)
	{
		CompileBoxArea(reader, out top, out right, out bottom, out left);
		if (top.keyword != StyleKeyword.Undefined)
		{
			top.value = 0f;
		}
		if (right.keyword != StyleKeyword.Undefined)
		{
			right.value = 0f;
		}
		if (bottom.keyword != StyleKeyword.Undefined)
		{
			bottom.value = 0f;
		}
		if (left.keyword != StyleKeyword.Undefined)
		{
			left.value = 0f;
		}
	}

	private static void CompileBoxAreaNoKeyword(StylePropertyReader reader, out StyleFloat top, out StyleFloat right, out StyleFloat bottom, out StyleFloat left)
	{
		CompileBoxAreaNoKeyword(reader, out StyleLength top2, out StyleLength right2, out StyleLength bottom2, out StyleLength left2);
		top = top2.ToStyleFloat();
		right = right2.ToStyleFloat();
		bottom = bottom2.ToStyleFloat();
		left = left2.ToStyleFloat();
	}

	private static void CompileBoxAreaNoKeyword(StylePropertyReader reader, out StyleColor top, out StyleColor right, out StyleColor bottom, out StyleColor left)
	{
		top = Color.clear;
		right = Color.clear;
		bottom = Color.clear;
		left = Color.clear;
		switch (reader.valueCount)
		{
		case 1:
			top = (right = (bottom = (left = reader.ReadStyleColor(0))));
			break;
		case 2:
			top = (bottom = reader.ReadStyleColor(0));
			left = (right = reader.ReadStyleColor(1));
			break;
		case 3:
			top = reader.ReadStyleColor(0);
			left = (right = reader.ReadStyleColor(1));
			bottom = reader.ReadStyleColor(2);
			break;
		default:
			top = reader.ReadStyleColor(0);
			right = reader.ReadStyleColor(1);
			bottom = reader.ReadStyleColor(2);
			left = reader.ReadStyleColor(3);
			break;
		case 0:
			break;
		}
		if (top.keyword != StyleKeyword.Undefined)
		{
			top.value = Color.clear;
		}
		if (right.keyword != StyleKeyword.Undefined)
		{
			right.value = Color.clear;
		}
		if (bottom.keyword != StyleKeyword.Undefined)
		{
			bottom.value = Color.clear;
		}
		if (left.keyword != StyleKeyword.Undefined)
		{
			left.value = Color.clear;
		}
	}
}
