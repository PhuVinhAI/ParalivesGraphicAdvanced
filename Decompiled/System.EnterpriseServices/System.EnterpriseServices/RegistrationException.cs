using Unity;

namespace System.EnterpriseServices;

/// <summary>The exception that is thrown when a registration error is detected.</summary>
[Serializable]
public sealed class RegistrationException : SystemException
{
	/// <summary>Gets an array of <see cref="T:System.EnterpriseServices.RegistrationErrorInfo" /> objects that describe registration errors.</summary>
	/// <returns>The array of <see cref="T:System.EnterpriseServices.RegistrationErrorInfo" /> objects.</returns>
	public RegistrationErrorInfo[] ErrorInfo
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.RegistrationException" /> class.</summary>
	public RegistrationException()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.RegistrationException" /> class with a specified error message.</summary>
	/// <param name="msg">The message displayed to the client when the exception is thrown.</param>
	public RegistrationException(string msg)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.EnterpriseServices.RegistrationException" /> class with a specified error message and nested exception.</summary>
	/// <param name="msg">The message displayed to the client when the exception is thrown.</param>
	/// <param name="inner">The nested exception.</param>
	public RegistrationException(string msg, Exception inner)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
