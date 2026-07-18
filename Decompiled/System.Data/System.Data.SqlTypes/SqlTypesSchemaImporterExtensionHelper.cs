using System.CodeDom;
using System.CodeDom.Compiler;
using System.Xml.Schema;
using System.Xml.Serialization;
using System.Xml.Serialization.Advanced;
using Unity;

namespace System.Data.SqlTypes;

/// <summary>The <see cref="T:System.Data.SqlTypes.SqlTypesSchemaImporterExtensionHelper" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
public class SqlTypesSchemaImporterExtensionHelper : SchemaImporterExtension
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.SqlTypesSchemaImporterExtensionHelper" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	protected static readonly string SqlTypesNamespace;

	/// <summary>The <see cref="T:System.Data.SqlTypes.SqlTypesSchemaImporterExtensionHelper" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	/// <param name="name">The name as a string.</param>
	/// <param name="destinationType">The destination type as a string.</param>
	public SqlTypesSchemaImporterExtensionHelper(string name, string destinationType)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>The <see cref="T:System.Data.SqlTypes.SqlTypesSchemaImporterExtensionHelper" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	/// <param name="name">The name as a string.</param>
	/// <param name="destinationType">The destination type as a string.</param>
	/// <param name="direct">A Boolean.</param>
	public SqlTypesSchemaImporterExtensionHelper(string name, string destinationType, bool direct)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>The <see cref="T:System.Data.SqlTypes.SqlTypesSchemaImporterExtensionHelper" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	/// <param name="name">The name as a string.</param>
	/// <param name="targetNamespace">The target namespace.</param>
	/// <param name="references">String array of references.</param>
	/// <param name="namespaceImports">Array of CodeNamespaceImport objects.</param>
	/// <param name="destinationType">The destination type as a string.</param>
	/// <param name="direct">A Boolean for direct.</param>
	public SqlTypesSchemaImporterExtensionHelper(string name, string targetNamespace, string[] references, CodeNamespaceImport[] namespaceImports, string destinationType, bool direct)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>The <see cref="T:System.Data.SqlTypes.SqlTypesSchemaImporterExtensionHelper" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	/// <param name="name">
	///   <paramref name="name" />
	/// </param>
	/// <param name="xmlNamespace">
	///   <paramref name="xmlNamespace" />
	/// </param>
	/// <param name="context">
	///   <paramref name="context" />
	/// </param>
	/// <param name="schemas">
	///   <paramref name="schemas" />
	/// </param>
	/// <param name="importer">
	///   <paramref name="importer" />
	/// </param>
	/// <param name="compileUnit">
	///   <paramref name="compileUnit" />
	/// </param>
	/// <param name="mainNamespace">
	///   <paramref name="mainNamespace" />
	/// </param>
	/// <param name="options">
	///   <paramref name="options" />
	/// </param>
	/// <param name="codeProvider">
	///   <paramref name="codeProvider" />
	/// </param>
	/// <returns>The <see cref="T:System.Data.SqlTypes.SqlTypesSchemaImporterExtensionHelper" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</returns>
	public override string ImportSchemaType(string name, string xmlNamespace, XmlSchemaObject context, XmlSchemas schemas, XmlSchemaImporter importer, CodeCompileUnit compileUnit, CodeNamespace mainNamespace, CodeGenerationOptions options, CodeDomProvider codeProvider)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>The <see cref="T:System.Data.SqlTypes.SqlTypesSchemaImporterExtensionHelper" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	/// <param name="type">
	///   <paramref name="type" />
	/// </param>
	/// <param name="context">
	///   <paramref name="context" />
	/// </param>
	/// <param name="schemas">
	///   <paramref name="schemas" />
	/// </param>
	/// <param name="importer">
	///   <paramref name="importer" />
	/// </param>
	/// <param name="compileUnit">
	///   <paramref name="compileUnit" />
	/// </param>
	/// <param name="mainNamespace">
	///   <paramref name="mainNamespace" />
	/// </param>
	/// <param name="options">
	///   <paramref name="options" />
	/// </param>
	/// <param name="codeProvider">
	///   <paramref name="codeProvider" />
	/// </param>
	/// <returns>The <see cref="T:System.Data.SqlTypes.SqlTypesSchemaImporterExtensionHelper" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</returns>
	public override string ImportSchemaType(XmlSchemaType type, XmlSchemaObject context, XmlSchemas schemas, XmlSchemaImporter importer, CodeCompileUnit compileUnit, CodeNamespace mainNamespace, CodeGenerationOptions options, CodeDomProvider codeProvider)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
