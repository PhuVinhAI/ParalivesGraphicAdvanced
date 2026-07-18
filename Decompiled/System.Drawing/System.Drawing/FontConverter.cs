using System.ComponentModel;
using Unity;

namespace System.Drawing;

/// <summary>Converts <see cref="T:System.Drawing.Font" /> objects from one data type to another.</summary>
public class FontConverter : TypeConverter
{
	/// <summary>
	///   <see cref="T:System.Drawing.FontConverter.FontNameConverter" /> is a type converter that is used to convert a font name to and from various other representations.</summary>
	public sealed class FontNameConverter : TypeConverter, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.FontConverter.FontNameConverter" /> class.</summary>
		public FontNameConverter()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		/// <summary>Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.</summary>
		void IDisposable.Dispose()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Converts font units to and from other unit types.</summary>
	public class FontUnitConverter : EnumConverter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.FontConverter.FontUnitConverter" /> class.</summary>
		public FontUnitConverter()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new <see cref="T:System.Drawing.FontConverter" /> object.</summary>
	public FontConverter()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
