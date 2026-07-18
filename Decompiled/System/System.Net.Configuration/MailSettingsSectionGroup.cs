using System.Configuration;
using Unity;

namespace System.Net.Configuration;

/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.MailSettingsSectionGroup" /> class.</summary>
public sealed class MailSettingsSectionGroup : ConfigurationSectionGroup
{
	/// <summary>Gets the SMTP settings for the local computer.</summary>
	/// <returns>A <see cref="T:System.Net.Configuration.SmtpSection" /> object that contains configuration information for the local computer.</returns>
	public SmtpSection Smtp
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.MailSettingsSectionGroup" /> class.</summary>
	public MailSettingsSectionGroup()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
