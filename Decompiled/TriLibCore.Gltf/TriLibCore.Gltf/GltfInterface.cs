using System;
using Newtonsoft.Json.Linq;

namespace TriLibCore.Gltf;

public static class GltfInterface
{
	public static bool HasValue(this JToken token, string propertyName)
	{
		return token[propertyName] != null;
	}

	public static bool TryGetValue<T>(this JToken token, string propertyName, out T value) where T : struct
	{
		JToken jToken = token[propertyName];
		value = jToken?.Value<T>() ?? default(T);
		return jToken != null;
	}

	public static bool TryGetToken<T>(this JToken token, string propertyName, out T value) where T : JToken
	{
		JToken jToken = token[propertyName];
		value = (T)jToken;
		return jToken != null;
	}

	public static bool TryGetStringValue(this JToken token, string propertyName, out string value)
	{
		JToken jToken = token[propertyName];
		value = jToken?.Value<string>();
		return jToken != null;
	}

	public static T GetValue<T>(this JToken token, string propertyName, T defaultValue) where T : struct
	{
		return token[propertyName]?.Value<T>() ?? defaultValue;
	}

	public static T GetToken<T>(this JToken token, string propertyName) where T : JToken
	{
		return (T)token[propertyName];
	}

	public static T GetEnumValue<T>(this JToken token, string propertyName, int defaultValue) where T : Enum
	{
		return (T)(object)token.GetValue(propertyName, defaultValue);
	}

	public static string GetStringValue(this JToken token, string propertyName)
	{
		return token[propertyName]?.Value<string>();
	}
}
