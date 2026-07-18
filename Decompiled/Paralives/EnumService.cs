using System;

public class EnumService
{
	public static T Parse<T>(string value)
	{
		return (T)Enum.Parse(typeof(T), value);
	}

	public static bool TryParse<T>(string value, out T result)
	{
		try
		{
			result = Parse<T>(value);
			return true;
		}
		catch
		{
			result = default(T);
			return false;
		}
	}
}
