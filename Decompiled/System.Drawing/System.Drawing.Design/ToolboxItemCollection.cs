using System.Collections;
using System.Security.Permissions;
using Unity;

namespace System.Drawing.Design;

/// <summary>Represents a collection of toolbox items.</summary>
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class ToolboxItemCollection : ReadOnlyCollectionBase
{
	/// <summary>Gets the <see cref="T:System.Drawing.Design.ToolboxItem" /> at the specified index.</summary>
	/// <param name="index">The index of the object to get or set.</param>
	/// <returns>A <see cref="T:System.Drawing.Design.ToolboxItem" /> at each valid index in the collection.</returns>
	public ToolboxItem this[int index]
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Design.ToolboxItemCollection" /> class using the specified collection.</summary>
	/// <param name="value">A <see cref="T:System.Drawing.Design.ToolboxItemCollection" /> to fill the new collection with.</param>
	public ToolboxItemCollection(ToolboxItemCollection value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Design.ToolboxItemCollection" /> class using the specified array of toolbox items.</summary>
	/// <param name="value">An array of type <see cref="T:System.Drawing.Design.ToolboxItem" /> containing the toolbox items to fill the collection with.</param>
	public ToolboxItemCollection(ToolboxItem[] value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Indicates whether the collection contains the specified <see cref="T:System.Drawing.Design.ToolboxItem" />.</summary>
	/// <param name="value">A <see cref="T:System.Drawing.Design.ToolboxItem" /> to search the collection for.</param>
	/// <returns>
	///   <see langword="true" /> if the collection contains the specified object; otherwise, <see langword="false" />.</returns>
	public bool Contains(ToolboxItem value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Copies the collection to the specified array beginning with the specified destination index.</summary>
	/// <param name="array">The array to copy to.</param>
	/// <param name="index">The index to begin copying to.</param>
	public void CopyTo(ToolboxItem[] array, int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets the index of the specified <see cref="T:System.Drawing.Design.ToolboxItem" />, if it exists in the collection.</summary>
	/// <param name="value">A <see cref="T:System.Drawing.Design.ToolboxItem" /> to get the index of in the collection.</param>
	/// <returns>The index of the specified <see cref="T:System.Drawing.Design.ToolboxItem" />.</returns>
	public int IndexOf(ToolboxItem value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}
}
