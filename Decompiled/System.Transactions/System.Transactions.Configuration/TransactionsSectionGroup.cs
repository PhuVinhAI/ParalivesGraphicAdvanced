using System.Configuration;
using Unity;

namespace System.Transactions.Configuration;

/// <summary>Represents a configuration section that encapsulates and allows traversal of all the transaction configuration XML elements and attributes that are within this configuration section. This class cannot be inherited.</summary>
public sealed class TransactionsSectionGroup : ConfigurationSectionGroup
{
	/// <summary>Gets the default settings used to initialize the elements and attributes in a transactions section.</summary>
	/// <returns>A <see cref="T:System.Transactions.Configuration.DefaultSettingsSection" /> that represents the default settings. The default is a <see cref="T:System.Transactions.Configuration.DefaultSettingsSection" /> that is populated with default values.</returns>
	public DefaultSettingsSection DefaultSettings
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the configuration settings set at the machine level.</summary>
	/// <returns>A <see cref="T:System.Transactions.Configuration.MachineSettingsSection" /> that represents the configuration settings at the machine level. The default is a <see cref="T:System.Transactions.Configuration.MachineSettingsSection" /> that is populated with default values.</returns>
	public MachineSettingsSection MachineSettings
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Transactions.Configuration.TransactionsSectionGroup" /> class.</summary>
	public TransactionsSectionGroup()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Provides static access to a <see cref="T:System.Transactions.Configuration.TransactionsSectionGroup" />.</summary>
	/// <param name="config">A <see cref="T:System.Configuration.Configuration" /> representing the configuration settings that apply to a particular computer, application, or resource.</param>
	/// <returns>A <see cref="T:System.Transactions.Configuration.TransactionsSectionGroup" /> object.</returns>
	public static TransactionsSectionGroup GetSectionGroup(System.Configuration.Configuration config)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
