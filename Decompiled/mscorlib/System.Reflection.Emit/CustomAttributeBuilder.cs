using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit;

/// <summary>Helps build custom attributes.</summary>
public class CustomAttributeBuilder : _CustomAttributeBuilder
{
	/// <summary>Initializes an instance of the <see langword="CustomAttributeBuilder" /> class given the constructor for the custom attribute and the arguments to the constructor.</summary>
	/// <param name="con">The constructor for the custom attribute.</param>
	/// <param name="constructorArgs">The arguments to the constructor of the custom attribute.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="con" /> is static or private.  
	/// -or-  
	/// The number of supplied arguments does not match the number of parameters of the constructor as required by the calling convention of the constructor.  
	/// -or-  
	/// The type of supplied argument does not match the type of the parameter declared in the constructor.  
	/// -or-  
	/// A supplied argument is a reference type other than <see cref="T:System.String" /> or <see cref="T:System.Type" />.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="con" /> or <paramref name="constructorArgs" /> is <see langword="null" />.</exception>
	public CustomAttributeBuilder(ConstructorInfo con, object[] constructorArgs)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Initializes an instance of the <see langword="CustomAttributeBuilder" /> class given the constructor for the custom attribute, the arguments to the constructor, and a set of named field/value pairs.</summary>
	/// <param name="con">The constructor for the custom attribute.</param>
	/// <param name="constructorArgs">The arguments to the constructor of the custom attribute.</param>
	/// <param name="namedFields">Named fields of the custom attribute.</param>
	/// <param name="fieldValues">Values for the named fields of the custom attribute.</param>
	/// <exception cref="T:System.ArgumentException">The lengths of the <paramref name="namedFields" /> and <paramref name="fieldValues" /> arrays are different.  
	///  -or-  
	///  <paramref name="con" /> is static or private.  
	///  -or-  
	///  The number of supplied arguments does not match the number of parameters of the constructor as required by the calling convention of the constructor.  
	///  -or-  
	///  The type of supplied argument does not match the type of the parameter declared in the constructor.  
	///  -or-  
	///  The types of the field values do not match the types of the named fields.  
	///  -or-  
	///  The field does not belong to the same class or base class as the constructor.  
	///  -or-  
	///  A supplied argument or named field is a reference type other than <see cref="T:System.String" /> or <see cref="T:System.Type" />.</exception>
	/// <exception cref="T:System.ArgumentNullException">One of the parameters is <see langword="null" />.</exception>
	public CustomAttributeBuilder(ConstructorInfo con, object[] constructorArgs, FieldInfo[] namedFields, object[] fieldValues)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Initializes an instance of the <see langword="CustomAttributeBuilder" /> class given the constructor for the custom attribute, the arguments to the constructor, and a set of named property or value pairs.</summary>
	/// <param name="con">The constructor for the custom attribute.</param>
	/// <param name="constructorArgs">The arguments to the constructor of the custom attribute.</param>
	/// <param name="namedProperties">Named properties of the custom attribute.</param>
	/// <param name="propertyValues">Values for the named properties of the custom attribute.</param>
	/// <exception cref="T:System.ArgumentException">The lengths of the <paramref name="namedProperties" /> and <paramref name="propertyValues" /> arrays are different.  
	///  -or-  
	///  <paramref name="con" /> is static or private.  
	///  -or-  
	///  The number of supplied arguments does not match the number of parameters of the constructor as required by the calling convention of the constructor.  
	///  -or-  
	///  The type of supplied argument does not match the type of the parameter declared in the constructor.  
	///  -or-  
	///  The types of the property values do not match the types of the named properties.  
	///  -or-  
	///  A property has no setter method.  
	///  -or-  
	///  The property does not belong to the same class or base class as the constructor.  
	///  -or-  
	///  A supplied argument or named property is a reference type other than <see cref="T:System.String" /> or <see cref="T:System.Type" />.</exception>
	/// <exception cref="T:System.ArgumentNullException">One of the parameters is <see langword="null" />.</exception>
	public CustomAttributeBuilder(ConstructorInfo con, object[] constructorArgs, PropertyInfo[] namedProperties, object[] propertyValues)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Initializes an instance of the <see langword="CustomAttributeBuilder" /> class given the constructor for the custom attribute, the arguments to the constructor, a set of named property or value pairs, and a set of named field or value pairs.</summary>
	/// <param name="con">The constructor for the custom attribute.</param>
	/// <param name="constructorArgs">The arguments to the constructor of the custom attribute.</param>
	/// <param name="namedProperties">Named properties of the custom attribute.</param>
	/// <param name="propertyValues">Values for the named properties of the custom attribute.</param>
	/// <param name="namedFields">Named fields of the custom attribute.</param>
	/// <param name="fieldValues">Values for the named fields of the custom attribute.</param>
	/// <exception cref="T:System.ArgumentException">The lengths of the <paramref name="namedProperties" /> and <paramref name="propertyValues" /> arrays are different.  
	///  -or-  
	///  The lengths of the <paramref name="namedFields" /> and <paramref name="fieldValues" /> arrays are different.  
	///  -or-  
	///  <paramref name="con" /> is static or private.  
	///  -or-  
	///  The number of supplied arguments does not match the number of parameters of the constructor as required by the calling convention of the constructor.  
	///  -or-  
	///  The type of supplied argument does not match the type of the parameter declared in the constructor.  
	///  -or-  
	///  The types of the property values do not match the types of the named properties.  
	///  -or-  
	///  The types of the field values do not match the types of the corresponding field types.  
	///  -or-  
	///  A property has no setter.  
	///  -or-  
	///  The property or field does not belong to the same class or base class as the constructor.  
	///  -or-  
	///  A supplied argument, named property, or named field is a reference type other than <see cref="T:System.String" /> or <see cref="T:System.Type" />.</exception>
	/// <exception cref="T:System.ArgumentNullException">One of the parameters is <see langword="null" />.</exception>
	public CustomAttributeBuilder(ConstructorInfo con, object[] constructorArgs, PropertyInfo[] namedProperties, object[] propertyValues, FieldInfo[] namedFields, object[] fieldValues)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Maps a set of names to a corresponding set of dispatch identifiers.</summary>
	/// <param name="riid">Reserved for future use. Must be IID_NULL.</param>
	/// <param name="rgszNames">Passed-in array of names to be mapped.</param>
	/// <param name="cNames">Count of the names to be mapped.</param>
	/// <param name="lcid">The locale context in which to interpret the names.</param>
	/// <param name="rgDispId">Caller-allocated array which receives the IDs corresponding to the names.</param>
	/// <exception cref="T:System.NotImplementedException">The method is called late-bound using the COM IDispatch interface.</exception>
	void _CustomAttributeBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
	{
		ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Retrieves the type information for an object, which can then be used to get the type information for an interface.</summary>
	/// <param name="iTInfo">The type information to return.</param>
	/// <param name="lcid">The locale identifier for the type information.</param>
	/// <param name="ppTInfo">Receives a pointer to the requested type information object.</param>
	/// <exception cref="T:System.NotImplementedException">The method is called late-bound using the COM IDispatch interface.</exception>
	void _CustomAttributeBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
	{
		ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Retrieves the number of type information interfaces that an object provides (either 0 or 1).</summary>
	/// <param name="pcTInfo">Points to a location that receives the number of type information interfaces provided by the object.</param>
	/// <exception cref="T:System.NotImplementedException">The method is called late-bound using the COM IDispatch interface.</exception>
	void _CustomAttributeBuilder.GetTypeInfoCount(out uint pcTInfo)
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
	void _CustomAttributeBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
	{
		ThrowStub.ThrowNotSupportedException();
	}
}
