using System.Collections.Specialized;
using System.Security.Permissions;
using System.Xml;
using Unity;

namespace System.Configuration;

/// <summary>Provides a <see cref="T:System.Configuration.ProtectedConfigurationProvider" /> object that uses the Windows data protection API (DPAPI) to encrypt and decrypt configuration data.</summary>
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DpapiProtectedConfigurationProvider : ProtectedConfigurationProvider
{
	/// <summary>Gets a value that indicates whether the <see cref="T:System.Configuration.DpapiProtectedConfigurationProvider" /> object is using machine-specific or user-account-specific protection.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see cref="T:System.Configuration.DpapiProtectedConfigurationProvider" /> is using machine-specific protection; <see langword="false" /> if it is using user-account-specific protection.</returns>
	public bool UseMachineProtection
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.DpapiProtectedConfigurationProvider" /> class using default settings.</summary>
	public DpapiProtectedConfigurationProvider()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Decrypts the passed <see cref="T:System.Xml.XmlNode" /> object.</summary>
	/// <param name="encryptedNode">The <see cref="T:System.Xml.XmlNode" /> object to decrypt.</param>
	/// <returns>A decrypted <see cref="T:System.Xml.XmlNode" /> object.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
	///   <paramref name="encryptedNode" /> does not have <see cref="P:System.Xml.XmlNode.Name" /> set to "EncryptedData" and <see cref="T:System.Xml.XmlNodeType" /> set to <see cref="F:System.Xml.XmlNodeType.Element" />.  
	/// -or-
	///  <paramref name="encryptedNode" /> does not have a child node named "CipherData" with a child node named "CipherValue".  
	/// -or-
	///  The child node named "CipherData" is an empty node.</exception>
	public override XmlNode Decrypt(XmlNode encryptedNode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Encrypts the passed <see cref="T:System.Xml.XmlNode" /> object.</summary>
	/// <param name="node">The <see cref="T:System.Xml.XmlNode" /> object to encrypt.</param>
	/// <returns>An encrypted <see cref="T:System.Xml.XmlNode" /> object.</returns>
	public override XmlNode Encrypt(XmlNode node)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Initializes the provider with default settings.</summary>
	/// <param name="name">The provider name to use for the object.</param>
	/// <param name="configurationValues">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> collection of values to use when initializing the object.</param>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
	///   <paramref name="configurationValues" /> contains an unrecognized configuration setting.</exception>
	public override void Initialize(string name, NameValueCollection configurationValues)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
