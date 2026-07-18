using System;
using System.Globalization;
using TriLibCore.General;

namespace TriLibCore.Utils;

public static class StringComparer
{
	public static bool Matches(StringComparisonMode stringComparisonMode, bool caseInsensitive, string left, string right)
	{
		return stringComparisonMode switch
		{
			StringComparisonMode.RightEqualsLeft => right.Equals(left, caseInsensitive ? StringComparison.InvariantCultureIgnoreCase : StringComparison.InvariantCulture), 
			StringComparisonMode.RightStartsWithLeft => right.StartsWith(left, caseInsensitive, CultureInfo.InvariantCulture), 
			StringComparisonMode.RightEndsWithLeft => right.EndsWith(left, caseInsensitive, CultureInfo.InvariantCulture), 
			StringComparisonMode.LeftStartsWithRight => left.StartsWith(right, caseInsensitive, CultureInfo.InvariantCulture), 
			StringComparisonMode.LeftContainsRight => left.IndexOf(right, caseInsensitive ? StringComparison.InvariantCultureIgnoreCase : StringComparison.InvariantCulture) >= 0, 
			StringComparisonMode.RightContainsLeft => right.IndexOf(left, caseInsensitive ? StringComparison.InvariantCultureIgnoreCase : StringComparison.InvariantCulture) >= 0, 
			_ => left.EndsWith(right, caseInsensitive, CultureInfo.InvariantCulture), 
		};
	}
}
