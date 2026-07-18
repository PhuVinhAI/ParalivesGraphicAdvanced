using Unity;

namespace System.Security.Cryptography.X509Certificates;

/// <summary>Provides extension methods for retrieving <see cref="T:System.Security.Cryptography.DSA" /> implementations for the public and private keys of an <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" />. </summary>
public static class DSACertificateExtensions
{
	/// <summary>Gets the <see cref="T:System.Security.Cryptography.DSA" /> private key from the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" />.</summary>
	/// <param name="certificate">The certificate. </param>
	/// <returns>The private key, or <see langword="null" /> if the certificate does not have a DSA private key. </returns>
	/// <exception cref="T:System.ArgumentNullException">
	///         <paramref name="certificate" /> is <see langword="null" />. </exception>
	[SecuritySafeCritical]
	public static DSA GetDSAPrivateKey(this X509Certificate2 certificate)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the <see cref="T:System.Security.Cryptography.DSA" /> public key from the <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" />.</summary>
	/// <param name="certificate">The certificate. </param>
	/// <returns>The public key, or <see langword="null" /> if the certificate does not have a DSA public key. </returns>
	/// <exception cref="T:System.ArgumentNullException">
	///         <paramref name="certificate" /> is <see langword="null" />. </exception>
	/// <exception cref="T:System.Security.Cryptography.CryptographicException">Windows reports an error. See the <see cref="P:System.Exception.Message" /> property for more information. </exception>
	[SecuritySafeCritical]
	public static DSA GetDSAPublicKey(this X509Certificate2 certificate)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
