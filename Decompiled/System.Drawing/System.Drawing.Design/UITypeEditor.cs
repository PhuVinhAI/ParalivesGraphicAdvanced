using System.ComponentModel;
using System.Security.Permissions;
using Unity;

namespace System.Drawing.Design;

/// <summary>Provides a base class that can be used to design value editors that can provide a user interface (UI) for representing and editing the values of objects of the supported data types.</summary>
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class UITypeEditor
{
	/// <summary>Gets a value indicating whether drop-down editors should be resizable by the user.</summary>
	/// <returns>
	///   <see langword="true" /> if drop-down editors are resizable; otherwise, <see langword="false" />.</returns>
	public virtual bool IsDropDownResizable
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Design.UITypeEditor" /> class.</summary>
	public UITypeEditor()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Edits the specified object's value using the editor style indicated by the <see cref="M:System.Drawing.Design.UITypeEditor.GetEditStyle" /> method.</summary>
	/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
	/// <param name="provider">An <see cref="T:System.IServiceProvider" /> that this editor can use to obtain services.</param>
	/// <param name="value">The object to edit.</param>
	/// <returns>The new value of the object. If the value of the object has not changed, this should return the same object it was passed.</returns>
	public virtual object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Edits the value of the specified object using the editor style indicated by the <see cref="M:System.Drawing.Design.UITypeEditor.GetEditStyle" /> method.</summary>
	/// <param name="provider">An <see cref="T:System.IServiceProvider" /> that this editor can use to obtain services.</param>
	/// <param name="value">The object to edit.</param>
	/// <returns>The new value of the object.</returns>
	public object EditValue(IServiceProvider provider, object value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the editor style used by the <see cref="M:System.Drawing.Design.UITypeEditor.EditValue(System.IServiceProvider,System.Object)" /> method.</summary>
	/// <returns>A <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> enumeration value that indicates the style of editor used by the current <see cref="T:System.Drawing.Design.UITypeEditor" />. By default, this method will return <see cref="F:System.Drawing.Design.UITypeEditorEditStyle.None" />.</returns>
	public UITypeEditorEditStyle GetEditStyle()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(UITypeEditorEditStyle);
	}

	/// <summary>Gets the editor style used by the <see cref="M:System.Drawing.Design.UITypeEditor.EditValue(System.IServiceProvider,System.Object)" /> method.</summary>
	/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
	/// <returns>A <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> value that indicates the style of editor used by the <see cref="M:System.Drawing.Design.UITypeEditor.EditValue(System.IServiceProvider,System.Object)" /> method. If the <see cref="T:System.Drawing.Design.UITypeEditor" /> does not support this method, then <see cref="M:System.Drawing.Design.UITypeEditor.GetEditStyle" /> will return <see cref="F:System.Drawing.Design.UITypeEditorEditStyle.None" />.</returns>
	public virtual UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(UITypeEditorEditStyle);
	}

	/// <summary>Indicates whether this editor supports painting a representation of an object's value.</summary>
	/// <returns>
	///   <see langword="true" /> if <see cref="M:System.Drawing.Design.UITypeEditor.PaintValue(System.Object,System.Drawing.Graphics,System.Drawing.Rectangle)" /> is implemented; otherwise, <see langword="false" />.</returns>
	public bool GetPaintValueSupported()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether the specified context supports painting a representation of an object's value within the specified context.</summary>
	/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
	/// <returns>
	///   <see langword="true" /> if <see cref="M:System.Drawing.Design.UITypeEditor.PaintValue(System.Object,System.Drawing.Graphics,System.Drawing.Rectangle)" /> is implemented; otherwise, <see langword="false" />.</returns>
	public virtual bool GetPaintValueSupported(ITypeDescriptorContext context)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Paints a representation of the value of an object using the specified <see cref="T:System.Drawing.Design.PaintValueEventArgs" />.</summary>
	/// <param name="e">A <see cref="T:System.Drawing.Design.PaintValueEventArgs" /> that indicates what to paint and where to paint it.</param>
	public virtual void PaintValue(PaintValueEventArgs e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Paints a representation of the value of the specified object to the specified canvas.</summary>
	/// <param name="value">The object whose value this type editor will display.</param>
	/// <param name="canvas">A drawing canvas on which to paint the representation of the object's value.</param>
	/// <param name="rectangle">A <see cref="T:System.Drawing.Rectangle" /> within whose boundaries to paint the value.</param>
	public void PaintValue(object value, Graphics canvas, Rectangle rectangle)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
