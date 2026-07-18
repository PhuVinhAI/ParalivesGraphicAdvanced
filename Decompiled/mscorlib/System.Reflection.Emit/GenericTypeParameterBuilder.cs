using System.Globalization;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit;

/// <summary>Defines and creates generic type parameters for dynamically defined generic types and methods. This class cannot be inherited.</summary>
public abstract class GenericTypeParameterBuilder : TypeInfo
{
	/// <summary>Gets an <see cref="T:System.Reflection.Assembly" /> object representing the dynamic assembly that contains the generic type definition the current type parameter belongs to.</summary>
	/// <returns>An <see cref="T:System.Reflection.Assembly" /> object representing the dynamic assembly that contains the generic type definition the current type parameter belongs to.</returns>
	public override Assembly Assembly
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Gets <see langword="null" /> in all cases.</summary>
	/// <returns>A null reference (<see langword="Nothing" /> in Visual Basic) in all cases.</returns>
	public override string AssemblyQualifiedName
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Gets the base type constraint of the current generic type parameter.</summary>
	/// <returns>A <see cref="T:System.Type" /> object that represents the base type constraint of the generic type parameter, or <see langword="null" /> if the type parameter has no base type constraint.</returns>
	public override Type BaseType
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Gets <see langword="null" /> in all cases.</summary>
	/// <returns>A null reference (<see langword="Nothing" /> in Visual Basic) in all cases.</returns>
	public override string FullName
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override Guid GUID
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Gets the dynamic module that contains the generic type parameter.</summary>
	/// <returns>A <see cref="T:System.Reflection.Module" /> object that represents the dynamic module that contains the generic type parameter.</returns>
	public override Module Module
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Gets the name of the generic type parameter.</summary>
	/// <returns>The name of the generic type parameter.</returns>
	public override string Name
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Gets <see langword="null" /> in all cases.</summary>
	/// <returns>A null reference (<see langword="Nothing" /> in Visual Basic) in all cases.</returns>
	public override string Namespace
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	/// <summary>Gets the current generic type parameter.</summary>
	/// <returns>The current <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" /> object.</returns>
	public override Type UnderlyingSystemType
	{
		get
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Throws a <see cref="T:System.NotSupportedException" /> in all cases.</summary>
	/// <returns>The type referred to by the current array type, pointer type, or <see langword="ByRef" /> type; or <see langword="null" /> if the current type is not an array type, is not a pointer type, and is not passed by reference.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override Type GetElementType()
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Sets the base type that a type must inherit in order to be substituted for the type parameter.</summary>
	/// <param name="baseTypeConstraint">The <see cref="T:System.Type" /> that must be inherited by any type that is to be substituted for the type parameter.</param>
	public void SetBaseTypeConstraint(Type baseTypeConstraint)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Set a custom attribute using a custom attribute builder.</summary>
	/// <param name="customBuilder">An instance of a helper class that defines the custom attribute.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="customBuilder" /> is <see langword="null" />.</exception>
	public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Sets a custom attribute using a specified custom attribute blob.</summary>
	/// <param name="con">The constructor for the custom attribute.</param>
	/// <param name="binaryAttribute">A byte blob representing the attribute.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="con" /> is <see langword="null" />.  
	/// -or-  
	/// <paramref name="binaryAttribute" /> is a null reference.</exception>
	public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Sets the variance characteristics and special constraints of the generic parameter, such as the parameterless constructor constraint.</summary>
	/// <param name="genericParameterAttributes">A bitwise combination of <see cref="T:System.Reflection.GenericParameterAttributes" /> values that represent the variance characteristics and special constraints of the generic type parameter.</param>
	public void SetGenericParameterAttributes(GenericParameterAttributes genericParameterAttributes)
	{
		throw new PlatformNotSupportedException();
	}

	/// <summary>Sets the interfaces a type must implement in order to be substituted for the type parameter.</summary>
	/// <param name="interfaceConstraints">An array of <see cref="T:System.Type" /> objects that represent the interfaces a type must implement in order to be substituted for the type parameter.</param>
	public void SetInterfaceConstraints(Type[] interfaceConstraints)
	{
		throw new PlatformNotSupportedException();
	}

	protected override TypeAttributes GetAttributeFlagsImpl()
	{
		ThrowStub.ThrowNotSupportedException();
		return default(TypeAttributes);
	}

	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="bindingAttr">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	[ComVisible(true)]
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override object[] GetCustomAttributes(bool inherit)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="attributeType">The type of attribute to search for. Only attributes that are assignable to this type are returned.</param>
	/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="name">Not supported.</param>
	/// <param name="bindingAttr">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="bindingAttr">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override EventInfo[] GetEvents(BindingFlags bindingAttr)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="name">Not supported.</param>
	/// <param name="bindingAttr">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override FieldInfo GetField(string name, BindingFlags bindingAttr)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="bindingAttr">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override FieldInfo[] GetFields(BindingFlags bindingAttr)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="name">The name of the interface.</param>
	/// <param name="ignoreCase">
	///   <see langword="true" /> to search without regard for case; <see langword="false" /> to make a case-sensitive search.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override Type GetInterface(string name, bool ignoreCase)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override Type[] GetInterfaces()
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="bindingAttr">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="bindingAttr">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="name">Not supported.</param>
	/// <param name="bindingAttr">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override Type GetNestedType(string name, BindingFlags bindingAttr)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="bindingAttr">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override Type[] GetNestedTypes(BindingFlags bindingAttr)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="bindingAttr">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	protected override bool HasElementTypeImpl()
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="name">Not supported.</param>
	/// <param name="invokeAttr">Not supported.</param>
	/// <param name="binder">Not supported.</param>
	/// <param name="target">Not supported.</param>
	/// <param name="args">Not supported.</param>
	/// <param name="modifiers">Not supported.</param>
	/// <param name="culture">Not supported.</param>
	/// <param name="namedParameters">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
	{
		ThrowStub.ThrowNotSupportedException();
		return null;
	}

	protected override bool IsArrayImpl()
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	protected override bool IsByRefImpl()
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	protected override bool IsCOMObjectImpl()
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Not supported for incomplete generic type parameters.</summary>
	/// <param name="attributeType">Not supported.</param>
	/// <param name="inherit">Not supported.</param>
	/// <returns>Not supported for incomplete generic type parameters.</returns>
	/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
	public override bool IsDefined(Type attributeType, bool inherit)
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	protected override bool IsPointerImpl()
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	protected override bool IsPrimitiveImpl()
	{
		ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}
}
