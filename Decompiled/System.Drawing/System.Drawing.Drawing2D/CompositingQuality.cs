namespace System.Drawing.Drawing2D;

/// <summary>Specifies the quality level to use during compositing.</summary>
public enum CompositingQuality
{
	/// <summary>Assume linear values.</summary>
	AssumeLinear = 4,
	/// <summary>Default quality.</summary>
	Default = 0,
	/// <summary>Gamma correction is used.</summary>
	GammaCorrected = 3,
	/// <summary>High quality, low speed compositing.</summary>
	HighQuality = 2,
	/// <summary>High speed, low quality.</summary>
	HighSpeed = 1,
	/// <summary>Invalid quality.</summary>
	Invalid = -1
}
