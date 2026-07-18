using System.Xml;
using Unity;

namespace System.Configuration;

/// <summary>Provides a wrapper type definition for configuration sections that are not handled by the <see cref="N:System.Configuration" /> types.</summary>
public sealed class IgnoreSection : ConfigurationSection
{
	protected internal override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.IgnoreSection" /> class.</summary>
	public IgnoreSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected internal override void DeserializeSection(XmlReader xmlReader)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected internal override bool IsModified()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	protected internal override void Reset(ConfigurationElement parentSection)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected internal override void ResetModified()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	protected internal override string SerializeSection(ConfigurationElement parentSection, string name, ConfigurationSaveMode saveMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
