using Unity;

namespace System.Configuration;

/// <summary>Contains metadata about an individual section within the configuration hierarchy. This class cannot be inherited.</summary>
public sealed class SectionInformation
{
	/// <summary>Gets or sets a value that indicates where in the configuration file hierarchy the associated configuration section can be defined.</summary>
	/// <returns>A value that indicates where in the configuration file hierarchy the associated <see cref="T:System.Configuration.ConfigurationSection" /> object can be declared.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
	public ConfigurationAllowDefinition AllowDefinition
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(ConfigurationAllowDefinition);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value that indicates where in the configuration file hierarchy the associated configuration section can be declared.</summary>
	/// <returns>A value that indicates where in the configuration file hierarchy the associated <see cref="T:System.Configuration.ConfigurationSection" /> object can be declared for .exe files.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
	public ConfigurationAllowExeDefinition AllowExeDefinition
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(ConfigurationAllowExeDefinition);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value that indicates whether the configuration section allows the <see langword="location" /> attribute.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see langword="location" /> attribute is allowed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
	public bool AllowLocation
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

	/// <summary>Gets or sets a value that indicates whether the associated configuration section can be overridden by lower-level configuration files.</summary>
	/// <returns>
	///   <see langword="true" /> if the section can be overridden; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	public bool AllowOverride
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

	/// <summary>Gets or sets the name of the include file in which the associated configuration section is defined, if such a file exists.</summary>
	/// <returns>The name of the include file in which the associated <see cref="T:System.Configuration.ConfigurationSection" /> is defined, if such a file exists; otherwise, an empty string ("").</returns>
	public string ConfigSource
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

	/// <summary>Gets the <see cref="T:System.Configuration.ConfigurationBuilder" /> object for this configuration section.</summary>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationBuilder" /> object for this configuration section.</returns>
	public ConfigurationBuilder ConfigurationBuilder
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets a value that indicates whether the associated configuration section will be saved even if it has not been modified.</summary>
	/// <returns>
	///   <see langword="true" /> if the associated <see cref="T:System.Configuration.ConfigurationSection" /> object will be saved even if it has not been modified; otherwise, <see langword="false" />. The default is <see langword="false" />.  
	///
	///  If the configuration file is saved (even if there are no modifications), ASP.NET restarts the application.</returns>
	public bool ForceSave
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

	/// <summary>Gets or sets a value that indicates whether the settings that are specified in the associated configuration section are inherited by applications that reside in a subdirectory of the relevant application.</summary>
	/// <returns>
	///   <see langword="true" /> if the settings specified in this <see cref="T:System.Configuration.ConfigurationSection" /> object are inherited by child applications; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	public bool InheritInChildApplications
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

	/// <summary>Gets a value that indicates whether the configuration section must be declared in the configuration file.</summary>
	/// <returns>
	///   <see langword="true" /> if the associated <see cref="T:System.Configuration.ConfigurationSection" /> object must be declared in the configuration file; otherwise, <see langword="false" />.</returns>
	public bool IsDeclarationRequired
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value that indicates whether the associated configuration section is declared in the configuration file.</summary>
	/// <returns>
	///   <see langword="true" /> if this <see cref="T:System.Configuration.ConfigurationSection" /> is declared in the configuration file; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	public bool IsDeclared
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value that indicates whether the associated configuration section is locked.</summary>
	/// <returns>
	///   <see langword="true" /> if the section is locked; otherwise, <see langword="false" />.</returns>
	public bool IsLocked
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value that indicates whether the associated configuration section is protected.</summary>
	/// <returns>
	///   <see langword="true" /> if this <see cref="T:System.Configuration.ConfigurationSection" /> is protected; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	public bool IsProtected
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets the name of the associated configuration section.</summary>
	/// <returns>The complete name of the configuration section.</returns>
	public string Name
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the <see cref="T:System.Configuration.OverrideMode" /> enumeration value that specifies whether the associated configuration section can be overridden by child configuration files.</summary>
	/// <returns>One of the <see cref="T:System.Configuration.OverrideMode" /> enumeration values.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">An attempt was made to change both the <see cref="P:System.Configuration.SectionInformation.AllowOverride" /> and <see cref="P:System.Configuration.SectionInformation.OverrideMode" /> properties, which is not supported for compatibility reasons.</exception>
	public OverrideMode OverrideMode
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(OverrideMode);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets a value that specifies the default override behavior of a configuration section by child configuration files.</summary>
	/// <returns>One of the <see cref="T:System.Configuration.OverrideMode" /> enumeration values.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The override behavior is specified in a parent configuration section.</exception>
	public OverrideMode OverrideModeDefault
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(OverrideMode);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets the override behavior of a configuration section that is in turn based on whether child configuration files can lock the configuration section.</summary>
	/// <returns>One of the <see cref="T:System.Configuration.OverrideMode" /> enumeration values.</returns>
	public OverrideMode OverrideModeEffective
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(OverrideMode);
		}
	}

	/// <summary>Gets the protected configuration provider for the associated configuration section.</summary>
	/// <returns>The protected configuration provider for this <see cref="T:System.Configuration.ConfigurationSection" /> object.</returns>
	public ProtectedConfigurationProvider ProtectionProvider
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a value that indicates whether the associated configuration section requires access permissions.</summary>
	/// <returns>
	///   <see langword="true" /> if the <see langword="requirePermission" /> attribute is set to <see langword="true" />; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
	public bool RequirePermission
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

	/// <summary>Gets or sets a value that specifies whether a change in an external configuration include file requires an application restart.</summary>
	/// <returns>
	///   <see langword="true" /> if a change in an external configuration include file requires an application restart; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
	public bool RestartOnExternalChanges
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

	/// <summary>Gets the name of the associated configuration section.</summary>
	/// <returns>The name of the associated <see cref="T:System.Configuration.ConfigurationSection" /> object.</returns>
	public string SectionName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the section class name.</summary>
	/// <returns>The name of the class that is associated with this <see cref="T:System.Configuration.ConfigurationSection" /> section.</returns>
	/// <exception cref="T:System.ArgumentException">The selected value is <see langword="null" /> or an empty string ("").</exception>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The selected value conflicts with a value that is already defined.</exception>
	public string Type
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

	internal SectionInformation()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Forces the associated configuration section to appear in the configuration file.</summary>
	public void ForceDeclaration()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Forces the associated configuration section to appear in the configuration file, or removes an existing section from the configuration file.</summary>
	/// <param name="force">
	///   <see langword="true" /> if the associated section should be written in the configuration file; otherwise, <see langword="false" />.</param>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
	///   <paramref name="force" /> is <see langword="true" /> and the associated section cannot be exported to the child configuration file, or it is undeclared.</exception>
	public void ForceDeclaration(bool force)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets the configuration section that contains the configuration section associated with this object.</summary>
	/// <returns>The configuration section that contains the <see cref="T:System.Configuration.ConfigurationSection" /> that is associated with this <see cref="T:System.Configuration.SectionInformation" /> object.</returns>
	/// <exception cref="T:System.InvalidOperationException">The method is invoked from a parent section.</exception>
	public ConfigurationSection GetParentSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Returns an XML node object that represents the associated configuration-section object.</summary>
	/// <returns>The XML representation for this configuration section.</returns>
	/// <exception cref="T:System.InvalidOperationException">This configuration object is locked and cannot be edited.</exception>
	public string GetRawXml()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Marks a configuration section for protection.</summary>
	/// <param name="protectionProvider">The name of the protection provider to use.</param>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Configuration.SectionInformation.AllowLocation" /> property is set to <see langword="false" />.  
	/// -or-
	///  The target section is already a protected data section.</exception>
	public void ProtectSection(string protectionProvider)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Causes the associated configuration section to inherit all its values from the parent section.</summary>
	/// <exception cref="T:System.InvalidOperationException">This method cannot be called outside editing mode.</exception>
	public void RevertToParent()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Sets the object to an XML representation of the associated configuration section within the configuration file.</summary>
	/// <param name="rawXml">The XML to use.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="rawXml" /> is <see langword="null" />.</exception>
	public void SetRawXml(string rawXml)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the protected configuration encryption from the associated configuration section.</summary>
	public void UnprotectSection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
