using System;

namespace IxMilia.ThreeMf;

internal static class ThreeMfTileStyleExtensions
{
	private const string WrapStyle = "wrap";

	private const string MirrorStyle = "mirror";

	private const string ClampStyle = "clamp";

	public static string ToTileStyleString(this ThreeMfTileStyle tileStyle)
	{
		return tileStyle switch
		{
			ThreeMfTileStyle.Wrap => "wrap", 
			ThreeMfTileStyle.Mirror => "mirror", 
			ThreeMfTileStyle.Clamp => "clamp", 
			_ => throw new InvalidOperationException(), 
		};
	}

	public static ThreeMfTileStyle ParseTileStyle(string tileStyle)
	{
		switch (tileStyle)
		{
		case "wrap":
		case null:
			return ThreeMfTileStyle.Wrap;
		case "mirror":
			return ThreeMfTileStyle.Mirror;
		case "clamp":
			return ThreeMfTileStyle.Clamp;
		default:
			throw new ThreeMfParseException("Invalid tile style '" + tileStyle + "'.");
		}
	}
}
