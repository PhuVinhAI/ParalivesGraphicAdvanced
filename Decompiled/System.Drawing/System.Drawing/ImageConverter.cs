using System.ComponentModel;
using Unity;

namespace System.Drawing;

/// <summary>
///   <see cref="T:System.Drawing.ImageConverter" /> is a class that can be used to convert <see cref="T:System.Drawing.Image" /> objects from one data type to another. Access this class through the <see cref="T:System.ComponentModel.TypeDescriptor" /> object.</summary>
public class ImageConverter : TypeConverter
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.ImageConverter" /> class.</summary>
	public ImageConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
