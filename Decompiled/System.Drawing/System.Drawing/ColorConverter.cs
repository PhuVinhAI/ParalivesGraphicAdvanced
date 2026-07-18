using System.ComponentModel;
using Unity;

namespace System.Drawing;

/// <summary>Converts colors from one data type to another. Access this class through the <see cref="T:System.ComponentModel.TypeDescriptor" />.</summary>
public class ColorConverter : TypeConverter
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.ColorConverter" /> class.</summary>
	public ColorConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
