using System.ComponentModel;
using Unity;

namespace System.Drawing.Printing;

/// <summary>Specifies the dimensions of the margins of a printed page.</summary>
[Serializable]
[TypeConverter(typeof(MarginsConverter))]
public class Margins : ICloneable
{
	/// <summary>Gets or sets the bottom margin, in hundredths of an inch.</summary>
	/// <returns>The bottom margin, in hundredths of an inch.</returns>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Drawing.Printing.Margins.Bottom" /> property is set to a value that is less than 0.</exception>
	public int Bottom
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the left margin width, in hundredths of an inch.</summary>
	/// <returns>The left margin width, in hundredths of an inch.</returns>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Drawing.Printing.Margins.Left" /> property is set to a value that is less than 0.</exception>
	public int Left
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the right margin width, in hundredths of an inch.</summary>
	/// <returns>The right margin width, in hundredths of an inch.</returns>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Drawing.Printing.Margins.Right" /> property is set to a value that is less than 0.</exception>
	public int Right
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the top margin width, in hundredths of an inch.</summary>
	/// <returns>The top margin width, in hundredths of an inch.</returns>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Drawing.Printing.Margins.Top" /> property is set to a value that is less than 0.</exception>
	public int Top
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.Margins" /> class with 1-inch wide margins.</summary>
	public Margins()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.Margins" /> class with the specified left, right, top, and bottom margins.</summary>
	/// <param name="left">The left margin, in hundredths of an inch.</param>
	/// <param name="right">The right margin, in hundredths of an inch.</param>
	/// <param name="top">The top margin, in hundredths of an inch.</param>
	/// <param name="bottom">The bottom margin, in hundredths of an inch.</param>
	/// <exception cref="T:System.ArgumentException">The <paramref name="left" /> parameter value is less than 0.  
	///  -or-  
	///  The <paramref name="right" /> parameter value is less than 0.  
	///  -or-  
	///  The <paramref name="top" /> parameter value is less than 0.  
	///  -or-  
	///  The <paramref name="bottom" /> parameter value is less than 0.</exception>
	public Margins(int left, int right, int top, int bottom)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Retrieves a duplicate of this object, member by member.</summary>
	/// <returns>A duplicate of this object.</returns>
	public object Clone()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Compares two <see cref="T:System.Drawing.Printing.Margins" /> to determine if they have the same dimensions.</summary>
	/// <param name="m1">The first <see cref="T:System.Drawing.Printing.Margins" /> to compare for equality.</param>
	/// <param name="m2">The second <see cref="T:System.Drawing.Printing.Margins" /> to compare for equality.</param>
	/// <returns>
	///   <see langword="true" /> to indicate the <see cref="P:System.Drawing.Printing.Margins.Left" />, <see cref="P:System.Drawing.Printing.Margins.Right" />, <see cref="P:System.Drawing.Printing.Margins.Top" />, and <see cref="P:System.Drawing.Printing.Margins.Bottom" /> properties of both margins have the same value; otherwise, <see langword="false" />.</returns>
	public static bool operator ==(Margins m1, Margins m2)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Compares two <see cref="T:System.Drawing.Printing.Margins" /> to determine whether they are of unequal width.</summary>
	/// <param name="m1">The first <see cref="T:System.Drawing.Printing.Margins" /> to compare for inequality.</param>
	/// <param name="m2">The second <see cref="T:System.Drawing.Printing.Margins" /> to compare for inequality.</param>
	/// <returns>
	///   <see langword="true" /> to indicate if the <see cref="P:System.Drawing.Printing.Margins.Left" />, <see cref="P:System.Drawing.Printing.Margins.Right" />, <see cref="P:System.Drawing.Printing.Margins.Top" />, or <see cref="P:System.Drawing.Printing.Margins.Bottom" /> properties of both margins are not equal; otherwise, <see langword="false" />.</returns>
	public static bool operator !=(Margins m1, Margins m2)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}
}
