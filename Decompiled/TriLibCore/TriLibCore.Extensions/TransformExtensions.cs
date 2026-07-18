using TriLibCore.General;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Extensions;

public static class TransformExtensions
{
	public static int CountChild(this Transform transform)
	{
		int num = transform.childCount;
		for (int i = 0; i < transform.childCount; i++)
		{
			num += transform.GetChild(i).CountChild();
		}
		return num;
	}

	public static Transform FindDeepChild(this Transform transform, string right, StringComparisonMode stringComparisonMode, bool caseInsensitive)
	{
		if (StringComparer.Matches(stringComparisonMode, caseInsensitive, transform.name, right))
		{
			return transform;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform transform2 = transform.GetChild(i).FindDeepChild(right, stringComparisonMode, caseInsensitive);
			if (transform2 != null)
			{
				return transform2;
			}
		}
		return null;
	}

	public static string BuildPath(this Transform transform, Transform rootTransform)
	{
		string text = string.Empty;
		while (transform != rootTransform && transform != null)
		{
			if (!string.IsNullOrEmpty(transform.name))
			{
				text = ((text != string.Empty) ? (transform.name + "/" + text) : transform.name);
			}
			transform = transform.parent;
		}
		return text;
	}
}
