using System.Runtime.InteropServices;
using Unity;

namespace System.Drawing.Imaging;

/// <summary>Contains information about a windows-format (WMF) metafile.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 2)]
public sealed class MetaHeader
{
	/// <summary>Gets or sets the size, in bytes, of the header file.</summary>
	/// <returns>The size, in bytes, of the header file.</returns>
	public short HeaderSize
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(short);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the size, in bytes, of the largest record in the associated <see cref="T:System.Drawing.Imaging.Metafile" /> object.</summary>
	/// <returns>The size, in bytes, of the largest record in the associated <see cref="T:System.Drawing.Imaging.Metafile" /> object.</returns>
	public int MaxRecord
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

	/// <summary>Gets or sets the maximum number of objects that exist in the <see cref="T:System.Drawing.Imaging.Metafile" /> object at the same time.</summary>
	/// <returns>The maximum number of objects that exist in the <see cref="T:System.Drawing.Imaging.Metafile" /> object at the same time.</returns>
	public short NoObjects
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(short);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Not used. Always returns 0.</summary>
	/// <returns>Always 0.</returns>
	public short NoParameters
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(short);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the size, in bytes, of the associated <see cref="T:System.Drawing.Imaging.Metafile" /> object.</summary>
	/// <returns>The size, in bytes, of the associated <see cref="T:System.Drawing.Imaging.Metafile" /> object.</returns>
	public int Size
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

	/// <summary>Gets or sets the type of the associated <see cref="T:System.Drawing.Imaging.Metafile" /> object.</summary>
	/// <returns>The type of the associated <see cref="T:System.Drawing.Imaging.Metafile" /> object.</returns>
	public short Type
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(short);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the version number of the header format.</summary>
	/// <returns>The version number of the header format.</returns>
	public short Version
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(short);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see langword="MetaHeader" /> class.</summary>
	public MetaHeader()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
