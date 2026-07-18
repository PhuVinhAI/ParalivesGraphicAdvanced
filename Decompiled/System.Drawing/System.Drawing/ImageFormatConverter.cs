using System.ComponentModel;
using Unity;

namespace System.Drawing;

/// <summary>
///   <see cref="T:System.Drawing.ImageFormatConverter" /> is a class that can be used to convert <see cref="T:System.Drawing.Imaging.ImageFormat" /> objects from one data type to another. Access this class through the <see cref="T:System.ComponentModel.TypeDescriptor" /> object.</summary>
public class ImageFormatConverter : TypeConverter
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.ImageFormatConverter" /> class.</summary>
	public ImageFormatConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
