namespace TriLibCore.Extensions;

public static class StringExtensions
{
	private const int MaxStrings = 256;

	private static readonly string[] Buffer = new string[256];

	public static int SplitNoAlloc(this string value, char separator, out string[] buffer)
	{
		buffer = Buffer;
		if (value == null)
		{
			return 0;
		}
		int num = buffer.Length;
		int num2 = 0;
		int num3 = 0;
		int num4;
		while ((num4 = value.IndexOf(separator, num2)) != -1)
		{
			if (++num3 == num)
			{
				buffer[num3 - 1] = value.Substring(num2);
				break;
			}
			buffer[num3 - 1] = value.Substring(num2, num4 - num2);
			num2 = num4 + 1;
		}
		if (num3 < num && value.Length >= num2)
		{
			buffer[num3++] = string.Intern(value.Substring(num2));
		}
		return num3;
	}
}
