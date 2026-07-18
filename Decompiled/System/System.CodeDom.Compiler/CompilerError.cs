using System.Security.Permissions;
using Unity;

namespace System.CodeDom.Compiler;

/// <summary>Represents a compiler error or warning.</summary>
[Serializable]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CompilerError
{
	/// <summary>Gets or sets the column number where the source of the error occurs.</summary>
	/// <returns>The column number of the source file where the compiler encountered the error.</returns>
	public int Column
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

	/// <summary>Gets or sets the error number.</summary>
	/// <returns>The error number as a string.</returns>
	public string ErrorNumber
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

	/// <summary>Gets or sets the text of the error message.</summary>
	/// <returns>The text of the error message.</returns>
	public string ErrorText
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

	/// <summary>Gets or sets the file name of the source file that contains the code which caused the error.</summary>
	/// <returns>The file name of the source file that contains the code which caused the error.</returns>
	public string FileName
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

	/// <summary>Gets or sets a value that indicates whether the error is a warning.</summary>
	/// <returns>
	///   <see langword="true" /> if the error is a warning; otherwise, <see langword="false" />.</returns>
	public bool IsWarning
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

	/// <summary>Gets or sets the line number where the source of the error occurs.</summary>
	/// <returns>The line number of the source file where the compiler encountered the error.</returns>
	public int Line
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerError" /> class.</summary>
	public CompilerError()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerError" /> class using the specified file name, line, column, error number, and error text.</summary>
	/// <param name="fileName">The file name of the file that the compiler was compiling when it encountered the error.</param>
	/// <param name="line">The line of the source of the error.</param>
	/// <param name="column">The column of the source of the error.</param>
	/// <param name="errorNumber">The error number of the error.</param>
	/// <param name="errorText">The error message text.</param>
	public CompilerError(string fileName, int line, int column, string errorNumber, string errorText)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
