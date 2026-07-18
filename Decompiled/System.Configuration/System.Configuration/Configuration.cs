using System.Runtime.Versioning;
using System.Security.Permissions;
using Unity;

namespace System.Configuration;

/// <summary>Represents a configuration file that is applicable to a particular computer, application, or resource. This class cannot be inherited.</summary>
public sealed class Configuration
{
	/// <summary>Gets the <see cref="T:System.Configuration.AppSettingsSection" /> object configuration section that applies to this <see cref="T:System.Configuration.Configuration" /> object.</summary>
	/// <returns>An <see cref="T:System.Configuration.AppSettingsSection" /> object representing the <see langword="appSettings" /> configuration section that applies to this <see cref="T:System.Configuration.Configuration" /> object.</returns>
	public AppSettingsSection AppSettings
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Specifies a function delegate that is used to transform assembly strings in configuration files.</summary>
	/// <returns>A delegate that transforms type strings. The default value is <see langword="null" />.</returns>
	public Func<string, string> AssemblyStringTransformer
	{
		get
		{
			//IL_0007: Expected O, but got I4
			Unity.ThrowStub.ThrowNotSupportedException();
			return (Func<string, string>)0;
		}
		[ConfigurationPermission(SecurityAction.Demand, Unrestricted = true)]
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets a <see cref="T:System.Configuration.ConnectionStringsSection" /> configuration-section object that applies to this <see cref="T:System.Configuration.Configuration" /> object.</summary>
	/// <returns>A <see cref="T:System.Configuration.ConnectionStringsSection" /> configuration-section object representing the <see langword="connectionStrings" /> configuration section that applies to this <see cref="T:System.Configuration.Configuration" /> object.</returns>
	public ConnectionStringsSection ConnectionStrings
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the <see cref="T:System.Configuration.ContextInformation" /> object for the <see cref="T:System.Configuration.Configuration" /> object.</summary>
	/// <returns>The <see cref="T:System.Configuration.ContextInformation" /> object for the <see cref="T:System.Configuration.Configuration" /> object.</returns>
	public ContextInformation EvaluationContext
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the physical path to the configuration file represented by this <see cref="T:System.Configuration.Configuration" /> object.</summary>
	/// <returns>The physical path to the configuration file represented by this <see cref="T:System.Configuration.Configuration" /> object.</returns>
	public string FilePath
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a value that indicates whether a file exists for the resource represented by this <see cref="T:System.Configuration.Configuration" /> object.</summary>
	/// <returns>
	///   <see langword="true" /> if there is a configuration file; otherwise, <see langword="false" />.</returns>
	public bool HasFile
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets the locations defined within this <see cref="T:System.Configuration.Configuration" /> object.</summary>
	/// <returns>A <see cref="T:System.Configuration.ConfigurationLocationCollection" /> containing the locations defined within this <see cref="T:System.Configuration.Configuration" /> object.</returns>
	public ConfigurationLocationCollection Locations
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets a value indicating whether the configuration file has an XML namespace.</summary>
	/// <returns>
	///   <see langword="true" /> if the configuration file has an XML namespace; otherwise, <see langword="false" />.</returns>
	public bool NamespaceDeclared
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

	/// <summary>Gets the root <see cref="T:System.Configuration.ConfigurationSectionGroup" /> for this <see cref="T:System.Configuration.Configuration" /> object.</summary>
	/// <returns>The root section group for this <see cref="T:System.Configuration.Configuration" /> object.</returns>
	public ConfigurationSectionGroup RootSectionGroup
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a collection of the section groups defined by this configuration.</summary>
	/// <returns>A <see cref="T:System.Configuration.ConfigurationSectionGroupCollection" /> collection representing the collection of section groups for this <see cref="T:System.Configuration.Configuration" /> object.</returns>
	public ConfigurationSectionGroupCollection SectionGroups
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets a collection of the sections defined by this <see cref="T:System.Configuration.Configuration" /> object.</summary>
	/// <returns>A collection of the sections defined by this <see cref="T:System.Configuration.Configuration" /> object.</returns>
	public ConfigurationSectionCollection Sections
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Specifies the targeted version of the .NET Framework when a version earlier than the current one is targeted.</summary>
	/// <returns>The name of the targeted version of the .NET Framework. The default value is <see langword="null" />, which indicates that the current version is targeted.</returns>
	public FrameworkName TargetFramework
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		[ConfigurationPermission(SecurityAction.Demand, Unrestricted = true)]
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Specifies a function delegate that is used to transform type strings in configuration files.</summary>
	/// <returns>A delegate that transforms type strings. The default value is <see langword="null" />.</returns>
	public Func<string, string> TypeStringTransformer
	{
		get
		{
			//IL_0007: Expected O, but got I4
			Unity.ThrowStub.ThrowNotSupportedException();
			return (Func<string, string>)0;
		}
		[ConfigurationPermission(SecurityAction.Demand, Unrestricted = true)]
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	internal Configuration()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Returns the specified <see cref="T:System.Configuration.ConfigurationSection" /> object.</summary>
	/// <param name="sectionName">The path to the section to be returned.</param>
	/// <returns>The specified <see cref="T:System.Configuration.ConfigurationSection" /> object.</returns>
	public ConfigurationSection GetSection(string sectionName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets the specified <see cref="T:System.Configuration.ConfigurationSectionGroup" /> object.</summary>
	/// <param name="sectionGroupName">The path name of the <see cref="T:System.Configuration.ConfigurationSectionGroup" /> to return.</param>
	/// <returns>The <see cref="T:System.Configuration.ConfigurationSectionGroup" /> specified.</returns>
	public ConfigurationSectionGroup GetSectionGroup(string sectionGroupName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the current XML configuration file.</summary>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.  
	/// -or-
	///  The configuration file has changed.</exception>
	public void Save()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the current XML configuration file.</summary>
	/// <param name="saveMode">A <see cref="T:System.Configuration.ConfigurationSaveMode" /> value that determines which property values to save.</param>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.  
	/// -or-
	///  The configuration file has changed.</exception>
	public void Save(ConfigurationSaveMode saveMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the current XML configuration file.</summary>
	/// <param name="saveMode">A <see cref="T:System.Configuration.ConfigurationSaveMode" /> value that determines which property values to save.</param>
	/// <param name="forceSaveAll">
	///   <see langword="true" /> to save even if the configuration was not modified; otherwise, <see langword="false" />.</param>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.  
	/// -or-
	///  The configuration file has changed.</exception>
	public void Save(ConfigurationSaveMode saveMode, bool forceSaveAll)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the specified XML configuration file.</summary>
	/// <param name="filename">The path and file name to save the configuration file to.</param>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.  
	/// -or-
	///  The configuration file has changed.</exception>
	public void SaveAs(string filename)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the specified XML configuration file.</summary>
	/// <param name="filename">The path and file name to save the configuration file to.</param>
	/// <param name="saveMode">A <see cref="T:System.Configuration.ConfigurationSaveMode" /> value that determines which property values to save.</param>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The configuration file could not be written to.  
	/// -or-
	///  The configuration file has changed.</exception>
	public void SaveAs(string filename, ConfigurationSaveMode saveMode)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Writes the configuration settings contained within this <see cref="T:System.Configuration.Configuration" /> object to the specified XML configuration file.</summary>
	/// <param name="filename">The path and file name to save the configuration file to.</param>
	/// <param name="saveMode">A <see cref="T:System.Configuration.ConfigurationSaveMode" /> value that determines which property values to save.</param>
	/// <param name="forceSaveAll">
	///   <see langword="true" /> to save even if the configuration was not modified; otherwise, <see langword="false" />.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="filename" /> is null or an empty string ("").</exception>
	public void SaveAs(string filename, ConfigurationSaveMode saveMode, bool forceSaveAll)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
