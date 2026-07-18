using System;
using System.Collections.Generic;

namespace TriLibCore.Utils;

public static class CustomDataHelper
{
	public static Dictionary<Type, object> CreateCustomDataDictionary()
	{
		return new Dictionary<Type, object>();
	}

	public static Dictionary<Type, object> CreateCustomDataDictionaryWithData<T>(T data) where T : class
	{
		return new Dictionary<Type, object> { 
		{
			typeof(T),
			data
		} };
	}

	public static T GetCustomData<T>(object customData) where T : class
	{
		if (customData is Dictionary<Type, object> dictionary && dictionary.TryGetValue(typeof(T), out var value))
		{
			return value as T;
		}
		return customData as T;
	}

	public static void SetCustomData<T>(ref object customData, T value) where T : class
	{
		if (customData is Dictionary<Type, object> dictionary)
		{
			dictionary[typeof(T)] = value;
		}
		customData = value;
	}
}
