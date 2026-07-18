using System.Collections.Specialized;
using System.Reflection;
using System.Security.Permissions;
using System.Security.Policy;
using Unity;

namespace System.CodeDom.Compiler;

/// <summary>Represents the results of compilation that are returned from a compiler.</summary>
[Serializable]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CompilerResults
{
	/// <summary>Gets or sets the compiled assembly.</summary>
	/// <returns>An <see cref="T:System.Reflection.Assembly" /> that indicates the compiled assembly.</returns>
	public Assembly CompiledAssembly
	{
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlEvidence)]
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the collection of compiler errors and warnings.</summary>
	/// <returns>A <see cref="T:System.CodeDom.Compiler.CompilerErrorCollection" /> that indicates the errors and warnings resulting from compilation, if any.</returns>
	public CompilerErrorCollection Errors
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Indicates the evidence object that represents the security policy permissions of the compiled assembly.</summary>
	/// <returns>An <see cref="T:System.Security.Policy.Evidence" /> object that represents the security policy permissions of the compiled assembly.</returns>
	public Evidence Evidence
	{
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[SecurityPermission(SecurityAction.Demand, ControlEvidence = true)]
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the compiler's return value.</summary>
	/// <returns>The compiler's return value.</returns>
	public int NativeCompilerReturnValue
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the compiler output messages.</summary>
	/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> that contains the output messages.</returns>
	public StringCollection Output
	{
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the path of the compiled assembly.</summary>
	/// <returns>The path of the assembly, or <see langword="null" /> if the assembly was generated in memory.</returns>
	public string PathToAssembly
	{
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the temporary file collection to use.</summary>
	/// <returns>A <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> with which to manage and store references to intermediate files generated during compilation.</returns>
	public TempFileCollection TempFiles
	{
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerResults" /> class that uses the specified temporary files.</summary>
	/// <param name="tempFiles">A <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> with which to manage and store references to intermediate files generated during compilation.</param>
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public CompilerResults(TempFileCollection tempFiles)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
