using Unity;

namespace System.Drawing;

/// <summary>Provides a graphics buffer for double buffering.</summary>
public sealed class BufferedGraphics : IDisposable
{
	/// <summary>Gets a <see cref="T:System.Drawing.Graphics" /> object that outputs to the graphics buffer.</summary>
	/// <returns>A <see cref="T:System.Drawing.Graphics" /> object that outputs to the graphics buffer.</returns>
	public Graphics Graphics
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal BufferedGraphics()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Releases all resources used by the <see cref="T:System.Drawing.BufferedGraphics" /> object.</summary>
	public void Dispose()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes the contents of the graphics buffer to the default device.</summary>
	public void Render()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes the contents of the graphics buffer to the specified <see cref="T:System.Drawing.Graphics" /> object.</summary>
	/// <param name="target">A <see cref="T:System.Drawing.Graphics" /> object to which to write the contents of the graphics buffer.</param>
	public void Render(Graphics target)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes the contents of the graphics buffer to the device context associated with the specified <see cref="T:System.IntPtr" /> handle.</summary>
	/// <param name="targetDC">An <see cref="T:System.IntPtr" /> that points to the device context to which to write the contents of the graphics buffer.</param>
	public void Render(IntPtr targetDC)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
