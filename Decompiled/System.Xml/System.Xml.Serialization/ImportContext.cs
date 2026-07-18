using System.Collections;
using System.Collections.Specialized;

namespace System.Xml.Serialization;

/// <summary>Describes the context in which a set of schema is bound to .NET Framework code entities.</summary>
public class ImportContext
{
	private bool _shareTypes;

	private CodeIdentifiers _typeIdentifiers;

	private StringCollection _warnings = new StringCollection();

	internal Hashtable MappedTypes;

	internal Hashtable DataMappedTypes;

	internal Hashtable SharedAnonymousTypes;

	/// <summary>Gets a value that determines whether custom types are shared.</summary>
	/// <returns>
	///     <see langword="true" />, if custom types are shared among schema; otherwise, <see langword="false" />.</returns>
	public bool ShareTypes => _shareTypes;

	/// <summary>Gets a set of code entities to which the context applies.</summary>
	/// <returns>A <see cref="T:System.Xml.Serialization.CodeIdentifiers" /> that specifies the code entities to which the context applies.</returns>
	public CodeIdentifiers TypeIdentifiers => _typeIdentifiers;

	/// <summary>Gets a collection of warnings that are generated when importing the code entity descriptions.</summary>
	/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> that contains warnings that were generated when importing the code entity descriptions.</returns>
	public StringCollection Warnings => _warnings;

	/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.ImportContext" /> class for the given code identifiers, with the given type-sharing option.</summary>
	/// <param name="identifiers">The code entities to which the context applies.</param>
	/// <param name="shareTypes">A <see cref="T:System.Boolean" /> value that determines whether custom types are shared among schema.</param>
	public ImportContext(CodeIdentifiers identifiers, bool shareTypes)
	{
		_typeIdentifiers = identifiers;
		_shareTypes = shareTypes;
		if (shareTypes)
		{
			MappedTypes = new Hashtable();
			DataMappedTypes = new Hashtable();
			SharedAnonymousTypes = new Hashtable();
		}
	}
}
