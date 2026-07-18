using System.ComponentModel;
using Unity;

namespace System.Xml.XmlConfiguration;

/// <summary>Represents an XSLT configuration section.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class XsltConfigSection
{
	private static bool s_ProhibitDefaultUrlResolver => false;

	internal static bool LimitXPathComplexity => true;

	internal static bool EnableMemberAccessForXslCompiledTransform => false;

	/// <summary>Gets or sets a string that represents the XSLT prohibit default resolver.</summary>
	/// <returns>A string that represents the XSLT prohibit default resolver.</returns>
	public string ProhibitDefaultResolverString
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

	internal static XmlResolver CreateDefaultResolver()
	{
		if (s_ProhibitDefaultUrlResolver)
		{
			return XmlNullResolver.Singleton;
		}
		return new XmlUrlResolver();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlConfiguration.XsltConfigSection" /> class.</summary>
	public XsltConfigSection()
	{
	}
}
