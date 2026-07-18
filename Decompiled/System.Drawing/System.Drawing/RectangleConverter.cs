using System.ComponentModel;
using Unity;

namespace System.Drawing;

/// <summary>Converts rectangles from one data type to another. Access this class through the <see cref="T:System.ComponentModel.TypeDescriptor" />.</summary>
public class RectangleConverter : TypeConverter
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.RectangleConverter" /> class.</summary>
	public RectangleConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
