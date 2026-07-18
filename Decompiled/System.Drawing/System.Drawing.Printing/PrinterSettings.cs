using System.Collections;
using System.ComponentModel;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using Unity;

namespace System.Drawing.Printing;

/// <summary>Specifies information about how a document is printed, including the printer that prints it, when printing from a Windows Forms application.</summary>
[Serializable]
public class PrinterSettings : ICloneable
{
	/// <summary>Contains a collection of <see cref="T:System.Drawing.Printing.PaperSize" /> objects.</summary>
	public class PaperSizeCollection : ICollection, IEnumerable
	{
		/// <summary>Gets the number of different paper sizes in the collection.</summary>
		/// <returns>The number of different paper sizes in the collection.</returns>
		public int Count
		{
			get
			{
				Unity.ThrowStub.ThrowNotSupportedException();
				return default(int);
			}
		}

		/// <summary>Gets the <see cref="T:System.Drawing.Printing.PaperSize" /> at a specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Drawing.Printing.PaperSize" /> to get.</param>
		/// <returns>The <see cref="T:System.Drawing.Printing.PaperSize" /> at the specified index.</returns>
		public virtual PaperSize this[int index]
		{
			get
			{
				Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSizeCollection" /> class.</summary>
		/// <param name="array">An array of type <see cref="T:System.Drawing.Printing.PaperSize" />.</param>
		public PaperSizeCollection(PaperSize[] array)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		[SpecialName]
		int ICollection.get_Count()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}

		[SpecialName]
		bool ICollection.get_IsSynchronized()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		[SpecialName]
		object ICollection.get_SyncRoot()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		/// <summary>Adds a <see cref="T:System.Drawing.Printing.PrinterResolution" /> to the end of the collection.</summary>
		/// <param name="paperSize">The <see cref="T:System.Drawing.Printing.PaperSize" /> to add to the collection.</param>
		/// <returns>The zero-based index of the newly added item.</returns>
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Add(PaperSize paperSize)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}

		/// <summary>Copies the contents of the current <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSizeCollection" /> to the specified array, starting at the specified index.</summary>
		/// <param name="paperSizes">A zero-based array that receives the items copied from the <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSizeCollection" />.</param>
		/// <param name="index">The index at which to start copying items.</param>
		public void CopyTo(PaperSize[] paperSizes, int index)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		/// <summary>Returns an enumerator that can iterate through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSizeCollection" />.</returns>
		public IEnumerator GetEnumerator()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" />.</summary>
		/// <param name="array">A zero-based array that receives the items copied from the collection.</param>
		/// <param name="index">The index at which to start copying items.</param>
		void ICollection.CopyTo(Array array, int index)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IEnumerable.GetEnumerator" />.</summary>
		/// <returns>An enumerator associated with the collection.</returns>
		IEnumerator IEnumerable.GetEnumerator()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Contains a collection of <see cref="T:System.Drawing.Printing.PaperSource" /> objects.</summary>
	public class PaperSourceCollection : ICollection, IEnumerable
	{
		/// <summary>Gets the number of different paper sources in the collection.</summary>
		/// <returns>The number of different paper sources in the collection.</returns>
		public int Count
		{
			get
			{
				Unity.ThrowStub.ThrowNotSupportedException();
				return default(int);
			}
		}

		/// <summary>Gets the <see cref="T:System.Drawing.Printing.PaperSource" /> at a specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Drawing.Printing.PaperSource" /> to get.</param>
		/// <returns>The <see cref="T:System.Drawing.Printing.PaperSource" /> at the specified index.</returns>
		public virtual PaperSource this[int index]
		{
			get
			{
				Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSourceCollection" /> class.</summary>
		/// <param name="array">An array of type <see cref="T:System.Drawing.Printing.PaperSource" />.</param>
		public PaperSourceCollection(PaperSource[] array)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		[SpecialName]
		int ICollection.get_Count()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}

		[SpecialName]
		bool ICollection.get_IsSynchronized()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		[SpecialName]
		object ICollection.get_SyncRoot()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		/// <summary>Adds the specified <see cref="T:System.Drawing.Printing.PaperSource" /> to end of the <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSourceCollection" />.</summary>
		/// <param name="paperSource">The <see cref="T:System.Drawing.Printing.PaperSource" /> to add to the collection.</param>
		/// <returns>The zero-based index where the <see cref="T:System.Drawing.Printing.PaperSource" /> was added.</returns>
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Add(PaperSource paperSource)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}

		/// <summary>Copies the contents of the current <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSourceCollection" /> to the specified array, starting at the specified index.</summary>
		/// <param name="paperSources">A zero-based array that receives the items copied from the <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSourceCollection" />.</param>
		/// <param name="index">The index at which to start copying items.</param>
		public void CopyTo(PaperSource[] paperSources, int index)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		/// <summary>Returns an enumerator that can iterate through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSourceCollection" />.</returns>
		public IEnumerator GetEnumerator()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" />.</summary>
		/// <param name="array">The destination array for the contents of the collection.</param>
		/// <param name="index">The index at which to start the copy operation.</param>
		void ICollection.CopyTo(Array array, int index)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IEnumerable.GetEnumerator" />.</summary>
		IEnumerator IEnumerable.GetEnumerator()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Contains a collection of <see cref="T:System.Drawing.Printing.PrinterResolution" /> objects.</summary>
	public class PrinterResolutionCollection : ICollection, IEnumerable
	{
		/// <summary>Gets the number of available printer resolutions in the collection.</summary>
		/// <returns>The number of available printer resolutions in the collection.</returns>
		public int Count
		{
			get
			{
				Unity.ThrowStub.ThrowNotSupportedException();
				return default(int);
			}
		}

		/// <summary>Gets the <see cref="T:System.Drawing.Printing.PrinterResolution" /> at a specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Drawing.Printing.PrinterResolution" /> to get.</param>
		/// <returns>The <see cref="T:System.Drawing.Printing.PrinterResolution" /> at the specified index.</returns>
		public virtual PrinterResolution this[int index]
		{
			get
			{
				Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PrinterSettings.PrinterResolutionCollection" /> class.</summary>
		/// <param name="array">An array of type <see cref="T:System.Drawing.Printing.PrinterResolution" />.</param>
		public PrinterResolutionCollection(PrinterResolution[] array)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		[SpecialName]
		int ICollection.get_Count()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}

		[SpecialName]
		bool ICollection.get_IsSynchronized()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		[SpecialName]
		object ICollection.get_SyncRoot()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		/// <summary>Adds a <see cref="T:System.Drawing.Printing.PrinterResolution" /> to the end of the collection.</summary>
		/// <param name="printerResolution">The <see cref="T:System.Drawing.Printing.PrinterResolution" /> to add to the collection.</param>
		/// <returns>The zero-based index of the newly added item.</returns>
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Add(PrinterResolution printerResolution)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}

		/// <summary>Copies the contents of the current <see cref="T:System.Drawing.Printing.PrinterSettings.PrinterResolutionCollection" /> to the specified array, starting at the specified index.</summary>
		/// <param name="printerResolutions">A zero-based array that receives the items copied from the <see cref="T:System.Drawing.Printing.PrinterSettings.PrinterResolutionCollection" />.</param>
		/// <param name="index">The index at which to start copying items.</param>
		public void CopyTo(PrinterResolution[] printerResolutions, int index)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		/// <summary>Returns an enumerator that can iterate through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Drawing.Printing.PrinterSettings.PrinterResolutionCollection" />.</returns>
		public IEnumerator GetEnumerator()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" />.</summary>
		/// <param name="array">The destination array.</param>
		/// <param name="index">The index at which to start the copy operation.</param>
		void ICollection.CopyTo(Array array, int index)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IEnumerable.GetEnumerator" />.</summary>
		IEnumerator IEnumerable.GetEnumerator()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Contains a collection of <see cref="T:System.String" /> objects.</summary>
	public class StringCollection : ICollection, IEnumerable
	{
		/// <summary>Gets the number of strings in the collection.</summary>
		/// <returns>The number of strings in the collection.</returns>
		public int Count
		{
			get
			{
				Unity.ThrowStub.ThrowNotSupportedException();
				return default(int);
			}
		}

		/// <summary>Gets the <see cref="T:System.String" /> at a specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.String" /> to get.</param>
		/// <returns>The <see cref="T:System.String" /> at the specified index.</returns>
		public virtual string this[int index]
		{
			get
			{
				Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PrinterSettings.StringCollection" /> class.</summary>
		/// <param name="array">An array of type <see cref="T:System.String" />.</param>
		public StringCollection(string[] array)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		[SpecialName]
		int ICollection.get_Count()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}

		[SpecialName]
		bool ICollection.get_IsSynchronized()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		[SpecialName]
		object ICollection.get_SyncRoot()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		/// <summary>Adds a string to the end of the collection.</summary>
		/// <param name="value">The string to add to the collection.</param>
		/// <returns>The zero-based index of the newly added item.</returns>
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Add(string value)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}

		/// <summary>Copies the contents of the current <see cref="T:System.Drawing.Printing.PrinterSettings.PrinterResolutionCollection" /> to the specified array, starting at the specified index</summary>
		/// <param name="strings">A zero-based array that receives the items copied from the <see cref="T:System.Drawing.Printing.PrinterSettings.StringCollection" />.</param>
		/// <param name="index">The index at which to start copying items.</param>
		public void CopyTo(string[] strings, int index)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		/// <summary>Returns an enumerator that can iterate through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Drawing.Printing.PrinterSettings.StringCollection" />.</returns>
		public IEnumerator GetEnumerator()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.ICollection.CopyTo(System.Array,System.Int32)" />.</summary>
		/// <param name="array">The array for items to be copied to.</param>
		/// <param name="index">The starting index.</param>
		void ICollection.CopyTo(Array array, int index)
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IEnumerable.GetEnumerator" />.</summary>
		IEnumerator IEnumerable.GetEnumerator()
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a value indicating whether the printer supports double-sided printing.</summary>
	/// <returns>
	///   <see langword="true" /> if the printer supports double-sided printing; otherwise, <see langword="false" />.</returns>
	public bool CanDuplex
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets or sets a value indicating whether the printed document is collated.</summary>
	/// <returns>
	///   <see langword="true" /> if the printed document is collated; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	public bool Collate
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the number of copies of the document to print.</summary>
	/// <returns>The number of copies to print. The default is 1.</returns>
	/// <exception cref="T:System.ArgumentException">The value of the <see cref="P:System.Drawing.Printing.PrinterSettings.Copies" /> property is less than zero.</exception>
	public short Copies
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

	/// <summary>Gets the default page settings for this printer.</summary>
	/// <returns>A <see cref="T:System.Drawing.Printing.PageSettings" /> that represents the default page settings for this printer.</returns>
	public PageSettings DefaultPageSettings
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the printer setting for double-sided printing.</summary>
	/// <returns>One of the <see cref="T:System.Drawing.Printing.Duplex" /> values. The default is determined by the printer.</returns>
	/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The value of the <see cref="P:System.Drawing.Printing.PrinterSettings.Duplex" /> property is not one of the <see cref="T:System.Drawing.Printing.Duplex" /> values.</exception>
	public Duplex Duplex
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(Duplex);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the page number of the first page to print.</summary>
	/// <returns>The page number of the first page to print.</returns>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Drawing.Printing.PrinterSettings.FromPage" /> property's value is less than zero.</exception>
	public int FromPage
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

	/// <summary>Gets the names of all printers installed on the computer.</summary>
	/// <returns>A <see cref="T:System.Drawing.Printing.PrinterSettings.StringCollection" /> that represents the names of all printers installed on the computer.</returns>
	/// <exception cref="T:System.ComponentModel.Win32Exception">The available printers could not be enumerated.</exception>
	public static StringCollection InstalledPrinters
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a value indicating whether the <see cref="P:System.Drawing.Printing.PrinterSettings.PrinterName" /> property designates the default printer, except when the user explicitly sets <see cref="P:System.Drawing.Printing.PrinterSettings.PrinterName" />.</summary>
	/// <returns>
	///   <see langword="true" /> if <see cref="P:System.Drawing.Printing.PrinterSettings.PrinterName" /> designates the default printer; otherwise, <see langword="false" />.</returns>
	public bool IsDefaultPrinter
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value indicating whether the printer is a plotter.</summary>
	/// <returns>
	///   <see langword="true" /> if the printer is a plotter; <see langword="false" /> if the printer is a raster.</returns>
	public bool IsPlotter
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value indicating whether the <see cref="P:System.Drawing.Printing.PrinterSettings.PrinterName" /> property designates a valid printer.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see cref="P:System.Drawing.Printing.PrinterSettings.PrinterName" /> property designates a valid printer; otherwise, <see langword="false" />.</returns>
	public bool IsValid
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets the angle, in degrees, that the portrait orientation is rotated to produce the landscape orientation.</summary>
	/// <returns>The angle, in degrees, that the portrait orientation is rotated to produce the landscape orientation.</returns>
	public int LandscapeAngle
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the maximum number of copies that the printer enables the user to print at a time.</summary>
	/// <returns>The maximum number of copies that the printer enables the user to print at a time.</returns>
	public int MaximumCopies
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets or sets the maximum <see cref="P:System.Drawing.Printing.PrinterSettings.FromPage" /> or <see cref="P:System.Drawing.Printing.PrinterSettings.ToPage" /> that can be selected in a <see cref="T:System.Windows.Forms.PrintDialog" />.</summary>
	/// <returns>The maximum <see cref="P:System.Drawing.Printing.PrinterSettings.FromPage" /> or <see cref="P:System.Drawing.Printing.PrinterSettings.ToPage" /> that can be selected in a <see cref="T:System.Windows.Forms.PrintDialog" />.</returns>
	/// <exception cref="T:System.ArgumentException">The value of the <see cref="P:System.Drawing.Printing.PrinterSettings.MaximumPage" /> property is less than zero.</exception>
	public int MaximumPage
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

	/// <summary>Gets or sets the minimum <see cref="P:System.Drawing.Printing.PrinterSettings.FromPage" /> or <see cref="P:System.Drawing.Printing.PrinterSettings.ToPage" /> that can be selected in a <see cref="T:System.Windows.Forms.PrintDialog" />.</summary>
	/// <returns>The minimum <see cref="P:System.Drawing.Printing.PrinterSettings.FromPage" /> or <see cref="P:System.Drawing.Printing.PrinterSettings.ToPage" /> that can be selected in a <see cref="T:System.Windows.Forms.PrintDialog" />.</returns>
	/// <exception cref="T:System.ArgumentException">The value of the <see cref="P:System.Drawing.Printing.PrinterSettings.MinimumPage" /> property is less than zero.</exception>
	public int MinimumPage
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

	/// <summary>Gets the paper sizes that are supported by this printer.</summary>
	/// <returns>A <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSizeCollection" /> that represents the paper sizes that are supported by this printer.</returns>
	public PaperSizeCollection PaperSizes
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the paper source trays that are available on the printer.</summary>
	/// <returns>A <see cref="T:System.Drawing.Printing.PrinterSettings.PaperSourceCollection" /> that represents the paper source trays that are available on this printer.</returns>
	public PaperSourceCollection PaperSources
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the name of the printer to use.</summary>
	/// <returns>The name of the printer to use.</returns>
	public string PrinterName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets all the resolutions that are supported by this printer.</summary>
	/// <returns>A <see cref="T:System.Drawing.Printing.PrinterSettings.PrinterResolutionCollection" /> that represents the resolutions that are supported by this printer.</returns>
	public PrinterResolutionCollection PrinterResolutions
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the file name, when printing to a file.</summary>
	/// <returns>The file name, when printing to a file.</returns>
	public string PrintFileName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the page numbers that the user has specified to be printed.</summary>
	/// <returns>One of the <see cref="T:System.Drawing.Printing.PrintRange" /> values.</returns>
	/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The value of the <see cref="P:System.Drawing.Printing.PrinterSettings.PrintRange" /> property is not one of the <see cref="T:System.Drawing.Printing.PrintRange" /> values.</exception>
	public PrintRange PrintRange
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(PrintRange);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value indicating whether the printing output is sent to a file instead of a port.</summary>
	/// <returns>
	///   <see langword="true" /> if the printing output is sent to a file; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	public bool PrintToFile
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets a value indicating whether this printer supports color printing.</summary>
	/// <returns>
	///   <see langword="true" /> if this printer supports color; otherwise, <see langword="false" />.</returns>
	public bool SupportsColor
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets or sets the number of the last page to print.</summary>
	/// <returns>The number of the last page to print.</returns>
	/// <exception cref="T:System.ArgumentException">The value of the <see cref="P:System.Drawing.Printing.PrinterSettings.ToPage" /> property is less than zero.</exception>
	public int ToPage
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

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Printing.PrinterSettings" /> class.</summary>
	public PrinterSettings()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates a copy of this <see cref="T:System.Drawing.Printing.PrinterSettings" />.</summary>
	/// <returns>A copy of this object.</returns>
	public object Clone()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns a <see cref="T:System.Drawing.Graphics" /> that contains printer information that is useful when creating a <see cref="T:System.Drawing.Printing.PrintDocument" />.</summary>
	/// <returns>A <see cref="T:System.Drawing.Graphics" /> that contains information from a printer.</returns>
	/// <exception cref="T:System.Drawing.Printing.InvalidPrinterException">The printer named in the <see cref="P:System.Drawing.Printing.PrinterSettings.PrinterName" /> property does not exist.</exception>
	public Graphics CreateMeasurementGraphics()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns a <see cref="T:System.Drawing.Graphics" /> that contains printer information, optionally specifying the origin at the margins.</summary>
	/// <param name="honorOriginAtMargins">
	///   <see langword="true" /> to indicate the origin at the margins; otherwise, <see langword="false" />.</param>
	/// <returns>A <see cref="T:System.Drawing.Graphics" /> that contains printer information from the <see cref="T:System.Drawing.Printing.PageSettings" />.</returns>
	public Graphics CreateMeasurementGraphics(bool honorOriginAtMargins)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns a <see cref="T:System.Drawing.Graphics" /> that contains printer information associated with the specified <see cref="T:System.Drawing.Printing.PageSettings" />.</summary>
	/// <param name="pageSettings">The <see cref="T:System.Drawing.Printing.PageSettings" /> to retrieve a graphics object for.</param>
	/// <returns>A <see cref="T:System.Drawing.Graphics" /> that contains printer information from the <see cref="T:System.Drawing.Printing.PageSettings" />.</returns>
	public Graphics CreateMeasurementGraphics(PageSettings pageSettings)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a <see cref="T:System.Drawing.Graphics" /> associated with the specified page settings and optionally specifying the origin at the margins.</summary>
	/// <param name="pageSettings">The <see cref="T:System.Drawing.Printing.PageSettings" /> to retrieve a <see cref="T:System.Drawing.Graphics" /> object for.</param>
	/// <param name="honorOriginAtMargins">
	///   <see langword="true" /> to specify the origin at the margins; otherwise, <see langword="false" />.</param>
	/// <returns>A <see cref="T:System.Drawing.Graphics" /> that contains printer information from the <see cref="T:System.Drawing.Printing.PageSettings" />.</returns>
	public Graphics CreateMeasurementGraphics(PageSettings pageSettings, bool honorOriginAtMargins)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a handle to a <see langword="DEVMODE" /> structure that corresponds to the printer settings.</summary>
	/// <returns>A handle to a <see langword="DEVMODE" /> structure.</returns>
	/// <exception cref="T:System.Drawing.Printing.InvalidPrinterException">The printer named in the <see cref="P:System.Drawing.Printing.PrinterSettings.PrinterName" /> property does not exist.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">The printer's initialization information could not be retrieved.</exception>
	public IntPtr GetHdevmode()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(IntPtr);
	}

	/// <summary>Creates a handle to a <see langword="DEVMODE" /> structure that corresponds to the printer and the page settings specified through the <paramref name="pageSettings" /> parameter.</summary>
	/// <param name="pageSettings">The <see cref="T:System.Drawing.Printing.PageSettings" /> object that the <see langword="DEVMODE" /> structure's handle corresponds to.</param>
	/// <returns>A handle to a <see langword="DEVMODE" /> structure.</returns>
	/// <exception cref="T:System.Drawing.Printing.InvalidPrinterException">The printer named in the <see cref="P:System.Drawing.Printing.PrinterSettings.PrinterName" /> property does not exist.</exception>
	/// <exception cref="T:System.ComponentModel.Win32Exception">The printer's initialization information could not be retrieved.</exception>
	public IntPtr GetHdevmode(PageSettings pageSettings)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(IntPtr);
	}

	/// <summary>Creates a handle to a <see langword="DEVNAMES" /> structure that corresponds to the printer settings.</summary>
	/// <returns>A handle to a <see langword="DEVNAMES" /> structure.</returns>
	public IntPtr GetHdevnames()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(IntPtr);
	}

	/// <summary>Gets a value indicating whether the printer supports printing the specified image file.</summary>
	/// <param name="image">The image to print.</param>
	/// <returns>
	///   <see langword="true" /> if the printer supports printing the specified image; otherwise, <see langword="false" />.</returns>
	public bool IsDirectPrintingSupported(Image image)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Returns a value indicating whether the printer supports printing the specified image format.</summary>
	/// <param name="imageFormat">An <see cref="T:System.Drawing.Imaging.ImageFormat" /> to print.</param>
	/// <returns>
	///   <see langword="true" /> if the printer supports printing the specified image format; otherwise, <see langword="false" />.</returns>
	public bool IsDirectPrintingSupported(ImageFormat imageFormat)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Copies the relevant information out of the given handle and into the <see cref="T:System.Drawing.Printing.PrinterSettings" />.</summary>
	/// <param name="hdevmode">The handle to a Win32 <see langword="DEVMODE" /> structure.</param>
	/// <exception cref="T:System.ArgumentException">The printer handle is not valid.</exception>
	public void SetHdevmode(IntPtr hdevmode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Copies the relevant information out of the given handle and into the <see cref="T:System.Drawing.Printing.PrinterSettings" />.</summary>
	/// <param name="hdevnames">The handle to a Win32 <see langword="DEVNAMES" /> structure.</param>
	/// <exception cref="T:System.ArgumentException">The printer handle is invalid.</exception>
	public void SetHdevnames(IntPtr hdevnames)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
