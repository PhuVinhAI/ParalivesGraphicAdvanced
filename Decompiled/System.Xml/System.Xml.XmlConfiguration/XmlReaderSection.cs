using System.ComponentModel;
using Unity;

namespace System.Xml.XmlConfiguration;

/// <summary>Represents an XML reader section.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class XmlReaderSection
{
	internal static bool ProhibitDefaultUrlResolver => false;

	/// <summary>Gets or sets the string that represents a boolean value indicating whether white spaces are collapsed into empty strings. The default value is "false".</summary>
	/// <returns>A string that represents a boolean value indicating whether white spaces are collapsed into empty strings.</returns>
	public string CollapseWhiteSpaceIntoEmptyStringString
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private bool _CollapseWhiteSpaceIntoEmptyString
	{
		get
		{
			XmlConvert.TryToBoolean(CollapseWhiteSpaceIntoEmptyStringString, out var result);
			return result;
		}
	}

	internal static bool CollapseWhiteSpaceIntoEmptyString => false;

	/// <summary>Gets or sets the string that represents the prohibit default resolver.</summary>
	/// <returns>A <see cref="T:System.String" /> that represents the prohibit default resolver.</returns>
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
		if (ProhibitDefaultUrlResolver)
		{
			return null;
		}
		return new XmlUrlResolver();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlConfiguration.XmlReaderSection" /> class.</summary>
	public XmlReaderSection()
	{
	}
}
