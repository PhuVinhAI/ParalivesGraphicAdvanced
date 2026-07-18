using System.Collections.Generic;

namespace TriLibCore.Extensions;

public static class DictionaryExtensions
{
	public static bool TryGetValueSafe<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, out TValue value)
	{
		if (key == null)
		{
			value = default(TValue);
			return false;
		}
		return dictionary.TryGetValue(key, out value);
	}
}
