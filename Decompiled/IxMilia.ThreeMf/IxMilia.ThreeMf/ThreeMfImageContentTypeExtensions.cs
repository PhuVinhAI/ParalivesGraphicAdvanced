using System;

namespace IxMilia.ThreeMf;

internal static class ThreeMfImageContentTypeExtensions
{
	private const string JpegContentType = "image/jpeg";

	private const string PngContentType = "image/png";

	public static string ToContentTypeString(this ThreeMfImageContentType contentType)
	{
		return contentType switch
		{
			ThreeMfImageContentType.Jpeg => "image/jpeg", 
			ThreeMfImageContentType.Png => "image/png", 
			_ => throw new InvalidOperationException(), 
		};
	}

	public static string ToExtensionString(this ThreeMfImageContentType contentType)
	{
		return contentType switch
		{
			ThreeMfImageContentType.Jpeg => ".jpg", 
			ThreeMfImageContentType.Png => ".png", 
			_ => throw new InvalidOperationException(), 
		};
	}

	public static ThreeMfImageContentType ParseContentType(string contentType)
	{
		if (!(contentType == "image/jpeg"))
		{
			if (contentType == "image/png")
			{
				return ThreeMfImageContentType.Png;
			}
			throw new ThreeMfParseException("Invalid image content type '" + contentType + "'.");
		}
		return ThreeMfImageContentType.Jpeg;
	}
}
