using System.Configuration;
using Unity;

namespace System.Transactions.Configuration;

/// <summary>Represents an XML section in a configuration file that contains default values of a transaction. This class cannot be inherited.</summary>
public sealed class DefaultSettingsSection : ConfigurationSection
{
	/// <summary>Gets the name of the transaction manager.</summary>
	/// <returns>The name of the transaction manager. The default value is an empty string.</returns>
	/// <exception cref="T:System.NotSupportedException">An attempt to set this property to fully qualified domain names or IP addresses.</exception>
	/// <exception cref="T:System.Transactions.TransactionAbortedException">An attempt to set this property to localhost.</exception>
	public string DistributedTransactionManagerName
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

	protected override ConfigurationPropertyCollection Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets a default time after which a transaction times out.</summary>
	/// <returns>A <see cref="T:System.TimeSpan" /> object. The default property is 00:01:00.</returns>
	/// <exception cref="T:System.ArgumentOutOfRangeException">An attempt to set this property to negative values.</exception>
	public TimeSpan Timeout
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(TimeSpan);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Transactions.Configuration.DefaultSettingsSection" /> class.</summary>
	public DefaultSettingsSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
