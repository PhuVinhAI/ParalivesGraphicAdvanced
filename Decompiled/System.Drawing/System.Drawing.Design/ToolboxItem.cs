using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Drawing.Design;

/// <summary>Provides a base implementation of a toolbox item.</summary>
[Serializable]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ToolboxItem : ISerializable
{
	/// <summary>Gets or sets the name of the assembly that contains the type or types that the toolbox item creates.</summary>
	/// <returns>An <see cref="T:System.Reflection.AssemblyName" /> that indicates the assembly containing the type or types to create.</returns>
	public AssemblyName AssemblyName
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

	/// <summary>Gets or sets a bitmap to represent the toolbox item in the toolbox.</summary>
	/// <returns>A <see cref="T:System.Drawing.Bitmap" /> that represents the toolbox item in the toolbox.</returns>
	public Bitmap Bitmap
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

	/// <summary>Gets or sets the company name for this <see cref="T:System.Drawing.Design.ToolboxItem" />.</summary>
	/// <returns>A <see cref="T:System.String" /> that specifies the company for this <see cref="T:System.Drawing.Design.ToolboxItem" />.</returns>
	public string Company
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

	/// <summary>Gets the component type for this <see cref="T:System.Drawing.Design.ToolboxItem" />.</summary>
	/// <returns>A <see cref="T:System.String" /> that specifies the component type for this <see cref="T:System.Drawing.Design.ToolboxItem" />.</returns>
	public virtual string ComponentType
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the <see cref="T:System.Reflection.AssemblyName" /> for the toolbox item.</summary>
	/// <returns>An array of <see cref="T:System.Reflection.AssemblyName" /> objects.</returns>
	public AssemblyName[] DependentAssemblies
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

	/// <summary>Gets or sets the description for this <see cref="T:System.Drawing.Design.ToolboxItem" />.</summary>
	/// <returns>A <see cref="T:System.String" /> that specifies the description for this <see cref="T:System.Drawing.Design.ToolboxItem" />.</returns>
	public string Description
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

	/// <summary>Gets or sets the display name for the toolbox item.</summary>
	/// <returns>The display name for the toolbox item.</returns>
	public string DisplayName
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

	/// <summary>Gets or sets the filter that determines whether the toolbox item can be used on a destination component.</summary>
	/// <returns>An <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.ComponentModel.ToolboxItemFilterAttribute" /> objects.</returns>
	public ICollection Filter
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

	/// <summary>Gets a value indicating whether the toolbox item is transient.</summary>
	/// <returns>
	///   <see langword="true" />, if this toolbox item should not be stored in any toolbox database when an application that is providing a toolbox closes; otherwise, <see langword="false" />.</returns>
	public bool IsTransient
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets a value indicating whether the <see cref="T:System.Drawing.Design.ToolboxItem" /> is currently locked.</summary>
	/// <returns>
	///   <see langword="true" /> if the toolbox item is locked; otherwise, <see langword="false" />.</returns>
	public virtual bool Locked
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets or sets the original bitmap that will be used in the toolbox for this item.</summary>
	/// <returns>A <see cref="T:System.Drawing.Bitmap" /> that represents the toolbox item in the toolbox.</returns>
	public Bitmap OriginalBitmap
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

	/// <summary>Gets a dictionary of properties.</summary>
	/// <returns>A dictionary of name/value pairs (the names are property names and the values are property values).</returns>
	public IDictionary Properties
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the fully qualified name of the type of <see cref="T:System.ComponentModel.IComponent" /> that the toolbox item creates when invoked.</summary>
	/// <returns>The fully qualified type name of the type of component that this toolbox item creates.</returns>
	public string TypeName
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

	/// <summary>Gets the version for this <see cref="T:System.Drawing.Design.ToolboxItem" />.</summary>
	/// <returns>A <see cref="T:System.String" /> that specifies the version for this <see cref="T:System.Drawing.Design.ToolboxItem" />.</returns>
	public virtual string Version
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Occurs immediately after components are created.</summary>
	public event ToolboxComponentsCreatedEventHandler ComponentsCreated
	{
		add
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
		remove
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Occurs when components are about to be created.</summary>
	public event ToolboxComponentsCreatingEventHandler ComponentsCreating
	{
		add
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
		remove
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Design.ToolboxItem" /> class.</summary>
	public ToolboxItem()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Design.ToolboxItem" /> class that creates the specified type of component.</summary>
	/// <param name="toolType">The type of <see cref="T:System.ComponentModel.IComponent" /> that the toolbox item creates.</param>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Drawing.Design.ToolboxItem" /> was locked.</exception>
	public ToolboxItem(Type toolType)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Throws an exception if the toolbox item is currently locked.</summary>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Drawing.Design.ToolboxItem" /> is locked.</exception>
	protected void CheckUnlocked()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates the components that the toolbox item is configured to create.</summary>
	/// <returns>An array of created <see cref="T:System.ComponentModel.IComponent" /> objects.</returns>
	public IComponent[] CreateComponents()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates the components that the toolbox item is configured to create, using the specified designer host.</summary>
	/// <param name="host">The <see cref="T:System.ComponentModel.Design.IDesignerHost" /> to use when creating the components.</param>
	/// <returns>An array of created <see cref="T:System.ComponentModel.IComponent" /> objects.</returns>
	public IComponent[] CreateComponents(IDesignerHost host)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates the components that the toolbox item is configured to create, using the specified designer host and default values.</summary>
	/// <param name="host">The <see cref="T:System.ComponentModel.Design.IDesignerHost" /> to use when creating the components.</param>
	/// <param name="defaultValues">A dictionary of property name/value pairs of default values with which to initialize the component.</param>
	/// <returns>An array of created <see cref="T:System.ComponentModel.IComponent" /> objects.</returns>
	public IComponent[] CreateComponents(IDesignerHost host, IDictionary defaultValues)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a component or an array of components when the toolbox item is invoked.</summary>
	/// <param name="host">The <see cref="T:System.ComponentModel.Design.IDesignerHost" /> to host the toolbox item.</param>
	/// <returns>An array of created <see cref="T:System.ComponentModel.IComponent" /> objects.</returns>
	protected virtual IComponent[] CreateComponentsCore(IDesignerHost host)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates an array of components when the toolbox item is invoked.</summary>
	/// <param name="host">The designer host to use when creating components.</param>
	/// <param name="defaultValues">A dictionary of property name/value pairs of default values with which to initialize the component.</param>
	/// <returns>An array of created <see cref="T:System.ComponentModel.IComponent" /> objects.</returns>
	protected virtual IComponent[] CreateComponentsCore(IDesignerHost host, IDictionary defaultValues)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Loads the state of the toolbox item from the specified serialization information object.</summary>
	/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to load from.</param>
	/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that indicates the stream characteristics.</param>
	protected virtual void Deserialize(SerializationInfo info, StreamingContext context)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Filters a property value before returning it.</summary>
	/// <param name="propertyName">The name of the property to filter.</param>
	/// <param name="value">The value against which to filter the property.</param>
	/// <returns>A filtered property value.</returns>
	protected virtual object FilterPropertyValue(string propertyName, object value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Enables access to the type associated with the toolbox item.</summary>
	/// <param name="host">The designer host to query for <see cref="T:System.ComponentModel.Design.ITypeResolutionService" />.</param>
	/// <returns>The type associated with the toolbox item.</returns>
	public Type GetType(IDesignerHost host)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates an instance of the specified type, optionally using a specified designer host and assembly name.</summary>
	/// <param name="host">The <see cref="T:System.ComponentModel.Design.IDesignerHost" /> for the current document. This can be <see langword="null" />.</param>
	/// <param name="assemblyName">An <see cref="T:System.Reflection.AssemblyName" /> that indicates the assembly that contains the type to load. This can be <see langword="null" />.</param>
	/// <param name="typeName">The name of the type to create an instance of.</param>
	/// <param name="reference">A value indicating whether or not to add a reference to the assembly that contains the specified type to the designer host's set of references.</param>
	/// <returns>An instance of the specified type, if it can be located.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="typeName" /> is not specified.</exception>
	protected virtual Type GetType(IDesignerHost host, AssemblyName assemblyName, string typeName, bool reference)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Initializes the current toolbox item with the specified type to create.</summary>
	/// <param name="type">The <see cref="T:System.Type" /> that the toolbox item creates.</param>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Drawing.Design.ToolboxItem" /> was locked.</exception>
	public virtual void Initialize(Type type)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Locks the toolbox item and prevents changes to its properties.</summary>
	public virtual void Lock()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Raises the <see cref="E:System.Drawing.Design.ToolboxItem.ComponentsCreated" /> event.</summary>
	/// <param name="args">A <see cref="T:System.Drawing.Design.ToolboxComponentsCreatedEventArgs" /> that provides data for the event.</param>
	protected virtual void OnComponentsCreated(ToolboxComponentsCreatedEventArgs args)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Raises the <see cref="E:System.Drawing.Design.ToolboxItem.ComponentsCreating" /> event.</summary>
	/// <param name="args">A <see cref="T:System.Drawing.Design.ToolboxComponentsCreatingEventArgs" /> that provides data for the event.</param>
	protected virtual void OnComponentsCreating(ToolboxComponentsCreatingEventArgs args)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Saves the state of the toolbox item to the specified serialization information object.</summary>
	/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to save to.</param>
	/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that indicates the stream characteristics.</param>
	protected virtual void Serialize(SerializationInfo info, StreamingContext context)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>For a description of this member, see the <see cref="M:System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo,System.Runtime.Serialization.StreamingContext)" /> method.</summary>
	/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
	/// <param name="context">The destination (see <see cref="T:System.Runtime.Serialization.StreamingContext" />) for this serialization.</param>
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Validates that an object is of a given type.</summary>
	/// <param name="propertyName">The name of the property to validate.</param>
	/// <param name="value">Optional value against which to validate.</param>
	/// <param name="expectedType">The expected type of the property.</param>
	/// <param name="allowNull">
	///   <see langword="true" /> to allow <see langword="null" />; otherwise, <see langword="false" />.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />, and <paramref name="allowNull" /> is <see langword="false" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="value" /> is not the type specified by <paramref name="expectedType" />.</exception>
	protected void ValidatePropertyType(string propertyName, object value, Type expectedType, bool allowNull)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Validates a property before it is assigned to the property dictionary.</summary>
	/// <param name="propertyName">The name of the property to validate.</param>
	/// <param name="value">The value against which to validate.</param>
	/// <returns>The value used to perform validation.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />, and <paramref name="propertyName" /> is "IsTransient".</exception>
	protected virtual object ValidatePropertyValue(string propertyName, object value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
