using System.Collections.Generic;
using System.Security.Permissions;
using Unity;

namespace System.CodeDom.Compiler;

/// <summary>Represents the configuration settings of a language provider. This class cannot be inherited.</summary>
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class CompilerInfo
{
	/// <summary>Gets the type of the configured <see cref="T:System.CodeDom.Compiler.CodeDomProvider" /> implementation.</summary>
	/// <returns>A read-only <see cref="T:System.Type" /> instance that represents the configured language provider type.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationException">The language provider is not configured on this computer.</exception>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Cannot locate the type because it is a <see langword="null" /> or empty string.  
	///  -or-  
	///  Cannot locate the type because the name for the <see cref="T:System.CodeDom.Compiler.CodeDomProvider" /> cannot be found in the configuration file.</exception>
	public Type CodeDomProviderType
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Returns a value indicating whether the language provider implementation is configured on the computer.</summary>
	/// <returns>
	///   <see langword="true" /> if the language provider implementation type is configured on the computer; otherwise, <see langword="false" />.</returns>
	public bool IsCodeDomProviderTypeValid
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	internal CompilerInfo()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets the configured compiler settings for the language provider implementation.</summary>
	/// <returns>A read-only <see cref="T:System.CodeDom.Compiler.CompilerParameters" /> instance that contains the compiler options and settings configured for the language provider.</returns>
	public CompilerParameters CreateDefaultCompilerParameters()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns a <see cref="T:System.CodeDom.Compiler.CodeDomProvider" /> instance for the current language provider settings.</summary>
	/// <returns>A CodeDOM provider associated with the language provider configuration.</returns>
	public CodeDomProvider CreateProvider()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns a <see cref="T:System.CodeDom.Compiler.CodeDomProvider" /> instance for the current language provider settings and specified options.</summary>
	/// <param name="providerOptions">A collection of provider options from the configuration file.</param>
	/// <returns>A CodeDOM provider associated with the language provider configuration and specified options.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="providerOptions" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.InvalidOperationException">The provider does not support options.</exception>
	public CodeDomProvider CreateProvider(IDictionary<string, string> providerOptions)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns the file name extensions supported by the language provider.</summary>
	/// <returns>An array of file name extensions supported by the language provider.</returns>
	public string[] GetExtensions()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the language names supported by the language provider.</summary>
	/// <returns>An array of language names supported by the language provider.</returns>
	public string[] GetLanguages()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
