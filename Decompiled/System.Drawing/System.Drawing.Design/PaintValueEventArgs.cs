using System.ComponentModel;
using System.Security.Permissions;
using Unity;

namespace System.Drawing.Design;

/// <summary>Provides data for the <see cref="M:System.Drawing.Design.UITypeEditor.PaintValue(System.Object,System.Drawing.Graphics,System.Drawing.Rectangle)" /> method.</summary>
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PaintValueEventArgs : EventArgs
{
	/// <summary>Gets the rectangle that indicates the area in which the painting should be done.</summary>
	/// <returns>The rectangle that indicates the area in which the painting should be done.</returns>
	public Rectangle Bounds
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Rectangle);
		}
	}

	/// <summary>Gets the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> interface to be used to gain additional information about the context this value appears in.</summary>
	/// <returns>An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that indicates the context of the event.</returns>
	public ITypeDescriptorContext Context
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the <see cref="T:System.Drawing.Graphics" /> object with which painting should be done.</summary>
	/// <returns>A <see cref="T:System.Drawing.Graphics" /> object to use for painting.</returns>
	public Graphics Graphics
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the value to paint.</summary>
	/// <returns>An object indicating what to paint.</returns>
	public object Value
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Design.PaintValueEventArgs" /> class using the specified values.</summary>
	/// <param name="context">The context in which the value appears.</param>
	/// <param name="value">The value to paint.</param>
	/// <param name="graphics">The <see cref="T:System.Drawing.Graphics" /> object with which drawing is to be done.</param>
	/// <param name="bounds">The <see cref="T:System.Drawing.Rectangle" /> in which drawing is to be done.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="graphics" /> is <see langword="null" />.</exception>
	public PaintValueEventArgs(ITypeDescriptorContext context, object value, Graphics graphics, Rectangle bounds)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
