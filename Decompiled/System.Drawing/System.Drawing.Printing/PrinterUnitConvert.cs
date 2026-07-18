using Unity;

namespace System.Drawing.Printing;

/// <summary>Specifies a series of conversion methods that are useful when interoperating with the Win32 printing API. This class cannot be inherited.</summary>
public sealed class PrinterUnitConvert
{
	internal PrinterUnitConvert()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Converts a double-precision floating-point number from one <see cref="T:System.Drawing.Printing.PrinterUnit" /> type to another <see cref="T:System.Drawing.Printing.PrinterUnit" /> type.</summary>
	/// <param name="value">The <see cref="T:System.Drawing.Point" /> being converted.</param>
	/// <param name="fromUnit">The unit to convert from.</param>
	/// <param name="toUnit">The unit to convert to.</param>
	/// <returns>A double-precision floating-point number that represents the converted <see cref="T:System.Drawing.Printing.PrinterUnit" />.</returns>
	public static double Convert(double value, PrinterUnit fromUnit, PrinterUnit toUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(double);
	}

	/// <summary>Converts a <see cref="T:System.Drawing.Point" /> from one <see cref="T:System.Drawing.Printing.PrinterUnit" /> type to another <see cref="T:System.Drawing.Printing.PrinterUnit" /> type.</summary>
	/// <param name="value">The <see cref="T:System.Drawing.Point" /> being converted.</param>
	/// <param name="fromUnit">The unit to convert from.</param>
	/// <param name="toUnit">The unit to convert to.</param>
	/// <returns>A <see cref="T:System.Drawing.Point" /> that represents the converted <see cref="T:System.Drawing.Printing.PrinterUnit" />.</returns>
	public static Point Convert(Point value, PrinterUnit fromUnit, PrinterUnit toUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(Point);
	}

	/// <summary>Converts a <see cref="T:System.Drawing.Printing.Margins" /> from one <see cref="T:System.Drawing.Printing.PrinterUnit" /> type to another <see cref="T:System.Drawing.Printing.PrinterUnit" /> type.</summary>
	/// <param name="value">The <see cref="T:System.Drawing.Printing.Margins" /> being converted.</param>
	/// <param name="fromUnit">The unit to convert from.</param>
	/// <param name="toUnit">The unit to convert to.</param>
	/// <returns>A <see cref="T:System.Drawing.Printing.Margins" /> that represents the converted <see cref="T:System.Drawing.Printing.PrinterUnit" />.</returns>
	public static Margins Convert(Margins value, PrinterUnit fromUnit, PrinterUnit toUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Converts a <see cref="T:System.Drawing.Rectangle" /> from one <see cref="T:System.Drawing.Printing.PrinterUnit" /> type to another <see cref="T:System.Drawing.Printing.PrinterUnit" /> type.</summary>
	/// <param name="value">The <see cref="T:System.Drawing.Rectangle" /> being converted.</param>
	/// <param name="fromUnit">The unit to convert from.</param>
	/// <param name="toUnit">The unit to convert to.</param>
	/// <returns>A <see cref="T:System.Drawing.Rectangle" /> that represents the converted <see cref="T:System.Drawing.Printing.PrinterUnit" />.</returns>
	public static Rectangle Convert(Rectangle value, PrinterUnit fromUnit, PrinterUnit toUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(Rectangle);
	}

	/// <summary>Converts a <see cref="T:System.Drawing.Size" /> from one <see cref="T:System.Drawing.Printing.PrinterUnit" /> type to another <see cref="T:System.Drawing.Printing.PrinterUnit" /> type.</summary>
	/// <param name="value">The <see cref="T:System.Drawing.Size" /> being converted.</param>
	/// <param name="fromUnit">The unit to convert from.</param>
	/// <param name="toUnit">The unit to convert to.</param>
	/// <returns>A <see cref="T:System.Drawing.Size" /> that represents the converted <see cref="T:System.Drawing.Printing.PrinterUnit" />.</returns>
	public static Size Convert(Size value, PrinterUnit fromUnit, PrinterUnit toUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(Size);
	}

	/// <summary>Converts a 32-bit signed integer from one <see cref="T:System.Drawing.Printing.PrinterUnit" /> type to another <see cref="T:System.Drawing.Printing.PrinterUnit" /> type.</summary>
	/// <param name="value">The value being converted.</param>
	/// <param name="fromUnit">The unit to convert from.</param>
	/// <param name="toUnit">The unit to convert to.</param>
	/// <returns>A 32-bit signed integer that represents the converted <see cref="T:System.Drawing.Printing.PrinterUnit" />.</returns>
	public static int Convert(int value, PrinterUnit fromUnit, PrinterUnit toUnit)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}
}
