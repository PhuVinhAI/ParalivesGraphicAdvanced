using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using Unity;

namespace System.Reflection.Emit;

/// <summary>Defines and represents a field. This class cannot be inherited.</summary>
public abstract class FieldBuilder : FieldInfo, _FieldBuilder
{
	/// <summary>Indicates the attributes of this field. This property is read-only.</summary>
	/// <returns>The attributes of this field.</returns>
	public override FieldAttributes Attributes
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Indicates a reference to the <see cref="T:System.Type" /> object for the type that declares this field. This property is read-only.</summary>
	/// <returns>A reference to the <see cref="T:System.Type" /> object for the type that declares this field.</returns>
	public override Type DeclaringType
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Indicates the <see cref="T:System.Type" /> object that represents the type of this field. This property is read-only.</summary>
	/// <returns>The <see cref="T:System.Type" /> object that represents the type of this field.</returns>
	public override Type FieldType
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Indicates the name of this field. This property is read-only.</summary>
	/// <returns>A <see cref="T:System.String" /> containing the name of this field.</returns>
	public override string Name
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Indicates the internal metadata handle for this field. This property is read-only.</summary>
	/// <returns>The internal metadata handle for this field.</returns>
	/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
	public override RuntimeFieldHandle FieldHandle
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return default(RuntimeFieldHandle);
		}
	}

	/// <summary>Indicates the reference to the <see cref="T:System.Type" /> object from which this object was obtained. This property is read-only.</summary>
	/// <returns>A reference to the <see cref="T:System.Type" /> object from which this instance was obtained.</returns>
	public override Type ReflectedType
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Retrieves the value of the field supported by the given object.</summary>
	/// <param name="obj">The object on which to access the field.</param>
	/// <returns>An <see cref="T:System.Object" /> containing the value of the field reflected by this instance.</returns>
	/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
	public override object GetValue(object obj)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Sets the default value of this field.</summary>
	/// <param name="defaultValue">The new default value for this field.</param>
	/// <exception cref="T:System.InvalidOperationException">The containing type has been created using <see cref="M:System.Reflection.Emit.TypeBuilder.CreateType" />.</exception>
	/// <exception cref="T:System.ArgumentException">The field is not one of the supported types.  
	///  -or-  
	///  The type of <paramref name="defaultValue" /> does not match the type of the field.  
	///  -or-  
	///  The field is of type <see cref="T:System.Object" /> or other reference type, <paramref name="defaultValue" /> is not <see langword="null" />, and the value cannot be assigned to the reference type.</exception>
	public void SetConstant(object defaultValue)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Sets a custom attribute using a custom attribute builder.</summary>
	/// <param name="customBuilder">An instance of a helper class to define the custom attribute.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="con" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.InvalidOperationException">The parent type of this field is complete.</exception>
	public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Sets a custom attribute using a specified custom attribute blob.</summary>
	/// <param name="con">The constructor for the custom attribute.</param>
	/// <param name="binaryAttribute">A byte blob representing the attributes.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="con" /> or <paramref name="binaryAttribute" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.InvalidOperationException">The parent type of this field is complete.</exception>
	public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Specifies the field layout.</summary>
	/// <param name="iOffset">The offset of the field within the type containing this field.</param>
	/// <exception cref="T:System.InvalidOperationException">The containing type has been created using <see cref="M:System.Reflection.Emit.TypeBuilder.CreateType" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="iOffset" /> is less than zero.</exception>
	public void SetOffset(int iOffset)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Returns all the custom attributes defined for this field.</summary>
	/// <param name="inherit">Controls inheritance of custom attributes from base classes.</param>
	/// <returns>An array of type <see cref="T:System.Object" /> representing all the custom attributes of the constructor represented by this <see cref="T:System.Reflection.Emit.FieldBuilder" /> instance.</returns>
	/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
	public override object[] GetCustomAttributes(bool inherit)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns all the custom attributes defined for this field identified by the given type.</summary>
	/// <param name="attributeType">The custom attribute type.</param>
	/// <param name="inherit">Controls inheritance of custom attributes from base classes.</param>
	/// <returns>An array of type <see cref="T:System.Object" /> representing all the custom attributes of the constructor represented by this <see cref="T:System.Reflection.Emit.FieldBuilder" /> instance.</returns>
	/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
	public override object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns the token representing this field.</summary>
	/// <returns>The <see cref="T:System.Reflection.Emit.FieldToken" /> object that represents the token for this field.</returns>
	public FieldToken GetToken()
	{
		ThrowStub.ThrowNotSupportedException();
		return default(FieldToken);
	}

	/// <summary>Indicates whether an attribute having the specified type is defined on a field.</summary>
	/// <param name="attributeType">The type of the attribute.</param>
	/// <param name="inherit">Controls inheritance of custom attributes from base classes.</param>
	/// <returns>
	///   <see langword="true" /> if one or more instance of <paramref name="attributeType" /> is defined on this field; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.NotSupportedException">This method is not currently supported. Retrieve the field using <see cref="M:System.Type.GetField(System.String,System.Reflection.BindingFlags)" /> and call <see cref="M:System.Reflection.MemberInfo.IsDefined(System.Type,System.Boolean)" /> on the returned <see cref="T:System.Reflection.FieldInfo" />.</exception>
	public override bool IsDefined(Type attributeType, bool inherit)
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Describes the native marshaling of the field.</summary>
	/// <param name="unmanagedMarshal">A descriptor specifying the native marshalling of this field.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="unmanagedMarshal" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.InvalidOperationException">The containing type has been created using <see cref="M:System.Reflection.Emit.TypeBuilder.CreateType" />.</exception>
	[Obsolete("An alternate API is available: Emit the MarshalAs custom attribute instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	[SecuritySafeCritical]
	public void SetMarshal(UnmanagedMarshal unmanagedMarshal)
	{
		ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the value of the field supported by the given object.</summary>
	/// <param name="obj">The object on which to access the field.</param>
	/// <param name="val">The value to assign to the field.</param>
	/// <param name="invokeAttr">A member of <see langword="IBinder" /> that specifies the type of binding that is desired (for example, IBinder.CreateInstance, IBinder.ExactBinding).</param>
	/// <param name="binder">A set of properties and enabling for binding, coercion of argument types, and invocation of members using reflection. If binder is null, then IBinder.DefaultBinding is used.</param>
	/// <param name="culture">The software preferences of a particular culture.</param>
	/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
	public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
	{
		ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Maps a set of names to a corresponding set of dispatch identifiers.</summary>
	/// <param name="riid">Reserved for future use. Must be IID_NULL.</param>
	/// <param name="rgszNames">Passed-in array of names to be mapped.</param>
	/// <param name="cNames">Count of the names to be mapped.</param>
	/// <param name="lcid">The locale context in which to interpret the names.</param>
	/// <param name="rgDispId">Caller-allocated array which receives the IDs corresponding to the names.</param>
	/// <exception cref="T:System.NotImplementedException">The method is called late-bound using the COM IDispatch interface.</exception>
	void _FieldBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
	{
		ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Retrieves the type information for an object, which can then be used to get the type information for an interface.</summary>
	/// <param name="iTInfo">The type information to return.</param>
	/// <param name="lcid">The locale identifier for the type information.</param>
	/// <param name="ppTInfo">Receives a pointer to the requested type information object.</param>
	/// <exception cref="T:System.NotImplementedException">The method is called late-bound using the COM IDispatch interface.</exception>
	void _FieldBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
	{
		ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Retrieves the number of type information interfaces that an object provides (either 0 or 1).</summary>
	/// <param name="pcTInfo">Points to a location that receives the number of type information interfaces provided by the object.</param>
	/// <exception cref="T:System.NotImplementedException">The method is called late-bound using the COM IDispatch interface.</exception>
	void _FieldBuilder.GetTypeInfoCount(out uint pcTInfo)
	{
		ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Provides access to properties and methods exposed by an object.</summary>
	/// <param name="dispIdMember">Identifies the member.</param>
	/// <param name="riid">Reserved for future use. Must be IID_NULL.</param>
	/// <param name="lcid">The locale context in which to interpret arguments.</param>
	/// <param name="wFlags">Flags describing the context of the call.</param>
	/// <param name="pDispParams">Pointer to a structure containing an array of arguments, an array of argument DISPIDs for named arguments, and counts for the number of elements in the arrays.</param>
	/// <param name="pVarResult">Pointer to the location where the result is to be stored.</param>
	/// <param name="pExcepInfo">Pointer to a structure that contains exception information.</param>
	/// <param name="puArgErr">The index of the first argument that has an error.</param>
	/// <exception cref="T:System.NotImplementedException">The method is called late-bound using the COM IDispatch interface.</exception>
	void _FieldBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
	{
		ThrowStub.ThrowNotSupportedException();
	}
}
