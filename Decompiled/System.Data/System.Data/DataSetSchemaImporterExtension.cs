using System.CodeDom;
using System.CodeDom.Compiler;
using System.Xml.Schema;
using System.Xml.Serialization;
using System.Xml.Serialization.Advanced;
using Unity;

namespace System.Data;

/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
public class DataSetSchemaImporterExtension : SchemaImporterExtension
{
	/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	public DataSetSchemaImporterExtension()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	/// <param name="name">
	///   <paramref name="name" />
	/// </param>
	/// <param name="schemaNamespace">
	///   <paramref name="schemaNamespace" />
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
	/// <returns>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</returns>
	public override string ImportSchemaType(string name, string schemaNamespace, XmlSchemaObject context, XmlSchemas schemas, XmlSchemaImporter importer, CodeCompileUnit compileUnit, CodeNamespace mainNamespace, CodeGenerationOptions options, CodeDomProvider codeProvider)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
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
	/// <returns>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</returns>
	public override string ImportSchemaType(XmlSchemaType type, XmlSchemaObject context, XmlSchemas schemas, XmlSchemaImporter importer, CodeCompileUnit compileUnit, CodeNamespace mainNamespace, CodeGenerationOptions options, CodeDomProvider codeProvider)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
