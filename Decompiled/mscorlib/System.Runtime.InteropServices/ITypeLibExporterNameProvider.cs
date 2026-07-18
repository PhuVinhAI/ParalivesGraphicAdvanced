namespace System.Runtime.InteropServices;

/// <summary>Provides control over the casing of names when exported to a type library.</summary>
[ComVisible(true)]
[Guid("FA1F3615-ACB9-486d-9EAC-1BEF87E36B09")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ITypeLibExporterNameProvider
{
	/// <summary>Returns a list of names to control the casing of.</summary>
	/// <returns>An array of strings, where each element contains the name of a type to control casing for.</returns>
	[return: MarshalAs(UnmanagedType.SafeArray)]
	string[] GetNames();
}
