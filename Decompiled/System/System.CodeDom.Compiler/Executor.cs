using System.Security.Permissions;
using Unity;

namespace System.CodeDom.Compiler;

/// <summary>Provides command execution functions for invoking compilers. This class cannot be inherited.</summary>
[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
public static class Executor
{
	/// <summary>Executes the command using the specified temporary files and waits for the call to return.</summary>
	/// <param name="cmd">The command to execute.</param>
	/// <param name="tempFiles">A <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> with which to manage and store references to intermediate files generated during compilation.</param>
	public static void ExecWait(string cmd, TempFileCollection tempFiles)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Executes the specified command using the specified user token and temporary files, and waits for the call to return, storing output and error information from the compiler in the specified strings.</summary>
	/// <param name="userToken">The token to start the compiler process with.</param>
	/// <param name="cmd">The command to execute.</param>
	/// <param name="tempFiles">A <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> with which to manage and store references to intermediate files generated during compilation.</param>
	/// <param name="outputName">A reference to a string that will store the compiler's message output.</param>
	/// <param name="errorName">A reference to a string that will store the name of the error or errors encountered.</param>
	/// <returns>The return value from the compiler.</returns>
	public static int ExecWaitWithCapture(IntPtr userToken, string cmd, TempFileCollection tempFiles, ref string outputName, ref string errorName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Executes the specified command using the specified user token, current directory, and temporary files; then waits for the call to return, storing output and error information from the compiler in the specified strings.</summary>
	/// <param name="userToken">The token to start the compiler process with.</param>
	/// <param name="cmd">The command to execute.</param>
	/// <param name="currentDir">The directory to start the process in.</param>
	/// <param name="tempFiles">A <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> with which to manage and store references to intermediate files generated during compilation.</param>
	/// <param name="outputName">A reference to a string that will store the compiler's message output.</param>
	/// <param name="errorName">A reference to a string that will store the name of the error or errors encountered.</param>
	/// <returns>The return value from the compiler.</returns>
	public static int ExecWaitWithCapture(IntPtr userToken, string cmd, string currentDir, TempFileCollection tempFiles, ref string outputName, ref string errorName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Executes the specified command using the specified temporary files and waits for the call to return, storing output and error information from the compiler in the specified strings.</summary>
	/// <param name="cmd">The command to execute.</param>
	/// <param name="tempFiles">A <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> with which to manage and store references to intermediate files generated during compilation.</param>
	/// <param name="outputName">A reference to a string that will store the compiler's message output.</param>
	/// <param name="errorName">A reference to a string that will store the name of the error or errors encountered.</param>
	/// <returns>The return value from the compiler.</returns>
	public static int ExecWaitWithCapture(string cmd, TempFileCollection tempFiles, ref string outputName, ref string errorName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Executes the specified command using the specified current directory and temporary files, and waits for the call to return, storing output and error information from the compiler in the specified strings.</summary>
	/// <param name="cmd">The command to execute.</param>
	/// <param name="currentDir">The current directory.</param>
	/// <param name="tempFiles">A <see cref="T:System.CodeDom.Compiler.TempFileCollection" /> with which to manage and store references to intermediate files generated during compilation.</param>
	/// <param name="outputName">A reference to a string that will store the compiler's message output.</param>
	/// <param name="errorName">A reference to a string that will store the name of the error or errors encountered.</param>
	/// <returns>The return value from the compiler.</returns>
	public static int ExecWaitWithCapture(string cmd, string currentDir, TempFileCollection tempFiles, ref string outputName, ref string errorName)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}
}
