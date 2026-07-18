using Unity;

namespace System.Drawing.Imaging;

/// <summary>An <see cref="T:System.Drawing.Imaging.Encoder" /> object encapsulates a globally unique identifier (GUID) that identifies the category of an image encoder parameter.</summary>
public sealed class Encoder
{
	/// <summary>An <see cref="T:System.Drawing.Imaging.Encoder" /> object that is initialized with the globally unique identifier for the chrominance table parameter category.</summary>
	public static readonly Encoder ChrominanceTable;

	/// <summary>An <see cref="T:System.Drawing.Imaging.Encoder" /> object that is initialized with the globally unique identifier for the color depth parameter category.</summary>
	public static readonly Encoder ColorDepth;

	/// <summary>An <see cref="T:System.Drawing.Imaging.Encoder" /> object that is initialized with the globally unique identifier for the compression parameter category.</summary>
	public static readonly Encoder Compression;

	/// <summary>Represents an <see cref="T:System.Drawing.Imaging.Encoder" /> object that is initialized with the globally unique identifier for the luminance table parameter category.</summary>
	public static readonly Encoder LuminanceTable;

	/// <summary>Gets an <see cref="T:System.Drawing.Imaging.Encoder" /> object that is initialized with the globally unique identifier for the quality parameter category.</summary>
	public static readonly Encoder Quality;

	/// <summary>Represents an <see cref="T:System.Drawing.Imaging.Encoder" /> object that is initialized with the globally unique identifier for the render method parameter category.</summary>
	public static readonly Encoder RenderMethod;

	/// <summary>Represents an <see cref="T:System.Drawing.Imaging.Encoder" /> object that is initialized with the globally unique identifier for the save flag parameter category.</summary>
	public static readonly Encoder SaveFlag;

	/// <summary>Represents an <see cref="T:System.Drawing.Imaging.Encoder" /> object that is initialized with the globally unique identifier for the scan method parameter category.</summary>
	public static readonly Encoder ScanMethod;

	/// <summary>Represents an <see cref="T:System.Drawing.Imaging.Encoder" /> object that is initialized with the globally unique identifier for the transformation parameter category.</summary>
	public static readonly Encoder Transformation;

	/// <summary>Represents an <see cref="T:System.Drawing.Imaging.Encoder" /> object that is initialized with the globally unique identifier for the version parameter category.</summary>
	public static readonly Encoder Version;

	/// <summary>Gets a globally unique identifier (GUID) that identifies an image encoder parameter category.</summary>
	/// <returns>The GUID that identifies an image encoder parameter category.</returns>
	public Guid Guid
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Imaging.Encoder" /> class from the specified globally unique identifier (GUID). The GUID specifies an image encoder parameter category.</summary>
	/// <param name="guid">A globally unique identifier that identifies an image encoder parameter category.</param>
	public Encoder(Guid guid)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
