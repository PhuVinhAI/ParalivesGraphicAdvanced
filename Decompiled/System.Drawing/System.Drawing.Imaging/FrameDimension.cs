using Unity;

namespace System.Drawing.Imaging;

/// <summary>Provides properties that get the frame dimensions of an image. Not inheritable.</summary>
public sealed class FrameDimension
{
	/// <summary>Gets a globally unique identifier (GUID) that represents this <see cref="T:System.Drawing.Imaging.FrameDimension" /> object.</summary>
	/// <returns>A <see langword="Guid" /> structure that contains a GUID that represents this <see cref="T:System.Drawing.Imaging.FrameDimension" /> object.</returns>
	public Guid Guid
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Guid);
		}
	}

	/// <summary>Gets the page dimension.</summary>
	/// <returns>The page dimension.</returns>
	public static FrameDimension Page
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the resolution dimension.</summary>
	/// <returns>The resolution dimension.</returns>
	public static FrameDimension Resolution
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the time dimension.</summary>
	/// <returns>The time dimension.</returns>
	public static FrameDimension Time
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Imaging.FrameDimension" /> class using the specified <see langword="Guid" /> structure.</summary>
	/// <param name="guid">A <see langword="Guid" /> structure that contains a GUID for this <see cref="T:System.Drawing.Imaging.FrameDimension" /> object.</param>
	public FrameDimension(Guid guid)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
