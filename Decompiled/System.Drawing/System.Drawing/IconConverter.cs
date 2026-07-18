using System.ComponentModel;
using Unity;

namespace System.Drawing;

/// <summary>Converts an <see cref="T:System.Drawing.Icon" /> object from one data type to another. Access this class through the <see cref="T:System.ComponentModel.TypeDescriptor" /> object.</summary>
public class IconConverter : ExpandableObjectConverter
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.IconConverter" /> class.</summary>
	public IconConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
