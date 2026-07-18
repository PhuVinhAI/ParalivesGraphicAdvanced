using System.Runtime.InteropServices;

namespace System.CodeDom;

/// <summary>Defines identifiers used to indicate the direction of parameter and argument declarations.</summary>
[Serializable]
[ComVisible(true)]
public enum FieldDirection
{
	/// <summary>An incoming field.</summary>
	In,
	/// <summary>An outgoing field.</summary>
	Out,
	/// <summary>A field by reference.</summary>
	Ref
}
