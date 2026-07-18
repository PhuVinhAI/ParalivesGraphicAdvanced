using System.Text.RegularExpressions;
using UnityEngine;

public static class StringExtensions
{
	public static string ReplaceFirst(this string text, string search, string replace)
	{
		int num = text.IndexOf(search);
		if (num < 0)
		{
			return text;
		}
		return text.Substring(0, num) + replace + text.Substring(num + search.Length);
	}

	public static string ReplaceLast(this string text, string search, string replace)
	{
		int num = text.LastIndexOf(search);
		if (num < 0)
		{
			return text;
		}
		return text.Substring(0, num) + replace + text.Substring(num + search.Length);
	}

	public static Vector3 ParseVector3(this string sVector)
	{
		if (sVector.CustomStartsWith("(") && sVector.CustomEndsWith(")"))
		{
			sVector = sVector.Substring(1, sVector.Length - 2);
		}
		string[] array = sVector.Split(',');
		return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
	}

	public static string Bold(this string str)
	{
		return "<b>" + str + "</b>";
	}

	public static string Color(this string str, string clr)
	{
		return $"<color={clr}>{str}</color>";
	}

	public static string Italic(this string str)
	{
		return "<i>" + str + "</i>";
	}

	public static string Size(this string str, int size)
	{
		return $"<size={size}>{str}</size>";
	}

	public static bool CustomEndsWith(this string a, string b)
	{
		int num = a.Length - 1;
		int num2 = b.Length - 1;
		while (num >= 0 && num2 >= 0 && a[num] == b[num2])
		{
			num--;
			num2--;
		}
		return num2 < 0;
	}

	public static bool CustomStartsWith(this string a, string b)
	{
		int length = a.Length;
		int length2 = b.Length;
		int num = 0;
		int num2 = 0;
		while (num < length && num2 < length2 && a[num] == b[num2])
		{
			num++;
			num2++;
		}
		return num2 == length2;
	}

	public static bool ContainsAnyChineseCharacter(this string a)
	{
		return new Regex("\\p{IsCJKUnifiedIdeographs}").IsMatch(a.ToString());
	}
}
