using Unity;

namespace System.EnterpriseServices;

/// <summary>Retrieves extended error information about methods related to multiple COM+ objects. This also includes methods that install, import, and export COM+ applications and components. This class cannot be inherited.</summary>
[Serializable]
public sealed class RegistrationErrorInfo
{
	/// <summary>Gets the error code for the object or file.</summary>
	/// <returns>The error code for the object or file.</returns>
	public int ErrorCode
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
	}

	/// <summary>Gets the description of the <see cref="P:System.EnterpriseServices.RegistrationErrorInfo.ErrorCode" />.</summary>
	/// <returns>The description of the <see cref="P:System.EnterpriseServices.RegistrationErrorInfo.ErrorCode" />.</returns>
	public string ErrorString
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the key value for the object that caused the error, if applicable.</summary>
	/// <returns>The key value for the object that caused the error, if applicable.</returns>
	public string MajorRef
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a precise specification of the item that caused the error, such as a property name.</summary>
	/// <returns>A precise specification of the item, such as a property name, that caused the error. If multiple errors occurred, or this does not apply, <see cref="P:System.EnterpriseServices.RegistrationErrorInfo.MinorRef" /> returns the string "&lt;Invalid&gt;".</returns>
	public string MinorRef
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the name of the object or file that caused the error.</summary>
	/// <returns>The name of the object or file that caused the error.</returns>
	public string Name
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	internal RegistrationErrorInfo()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
