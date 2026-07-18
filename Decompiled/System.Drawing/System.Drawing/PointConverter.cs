using System.ComponentModel;
using Unity;

namespace System.Drawing;

/// <summary>Converts a <see cref="T:System.Drawing.Point" /> object from one data type to another.</summary>
public class PointConverter : TypeConverter
{
	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.PointConverter" /> class.</summary>
	public PointConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
