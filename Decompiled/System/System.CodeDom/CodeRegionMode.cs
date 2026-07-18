using System.Runtime.InteropServices;

namespace System.CodeDom;

/// <summary>Specifies the start or end of a code region.</summary>
[Serializable]
[ComVisible(true)]
public enum CodeRegionMode
{
	/// <summary>End of the region.</summary>
	End = 2,
	/// <summary>Not used.</summary>
	None = 0,
	/// <summary>Start of the region.</summary>
	Start = 1
}
