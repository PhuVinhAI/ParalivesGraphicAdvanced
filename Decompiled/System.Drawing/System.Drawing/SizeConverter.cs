using System.ComponentModel;
using Unity;

namespace System.Drawing;

/// <summary>The <see cref="T:System.Drawing.SizeConverter" /> class is used to convert from one data type to another. Access this class through the <see cref="T:System.ComponentModel.TypeDescriptor" /> object.</summary>
public class SizeConverter : TypeConverter
{
	/// <summary>Initializes a new <see cref="T:System.Drawing.SizeConverter" /> object.</summary>
	public SizeConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
