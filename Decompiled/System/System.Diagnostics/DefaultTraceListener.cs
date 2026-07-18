using System.IO;
using System.Runtime.CompilerServices;

namespace System.Diagnostics;

/// <summary>Provides the default output methods and behavior for tracing.</summary>
public class DefaultTraceListener : TraceListener
{
	private static readonly bool OnWin32;

	private const string ConsoleOutTrace = "Console.Out";

	private const string ConsoleErrorTrace = "Console.Error";

	private static readonly string MonoTracePrefix;

	private static readonly string MonoTraceFile;

	private string logFileName;

	private bool assertUiEnabled;

	/// <summary>Gets or sets a value indicating whether the application is running in user-interface mode.</summary>
	/// <returns>
	///   <see langword="true" /> if user-interface mode is enabled; otherwise, <see langword="false" />.</returns>
	[System.MonoTODO("AssertUiEnabled defaults to False; should follow Environment.UserInteractive.")]
	public bool AssertUiEnabled
	{
		get
		{
			return assertUiEnabled;
		}
		set
		{
			assertUiEnabled = value;
		}
	}

	/// <summary>Gets or sets the name of a log file to write trace or debug messages to.</summary>
	/// <returns>The name of a log file to write trace or debug messages to.</returns>
	[System.MonoTODO]
	public string LogFileName
	{
		get
		{
			return logFileName;
		}
		set
		{
			logFileName = value;
		}
	}

	static DefaultTraceListener()
	{
		OnWin32 = Path.DirectorySeparatorChar == '\\';
		if (OnWin32)
		{
			return;
		}
		string text = Environment.GetEnvironmentVariable("MONO_TRACE_LISTENER");
		if (text == null)
		{
			text = "Console.Out";
		}
		if (text != null)
		{
			string text2 = null;
			string text3 = null;
			if (text.StartsWith("Console.Out"))
			{
				text2 = "Console.Out";
				text3 = GetPrefix(text, "Console.Out");
			}
			else if (text.StartsWith("Console.Error"))
			{
				text2 = "Console.Error";
				text3 = GetPrefix(text, "Console.Error");
			}
			else
			{
				text2 = text;
				text3 = "";
			}
			MonoTraceFile = text2;
			MonoTracePrefix = text3;
		}
	}

	private static string GetPrefix(string var, string target)
	{
		if (var.Length > target.Length)
		{
			return var.Substring(target.Length + 1);
		}
		return "";
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.DefaultTraceListener" /> class with "Default" as its <see cref="P:System.Diagnostics.TraceListener.Name" /> property value.</summary>
	public DefaultTraceListener()
		: base("Default")
	{
	}

	/// <summary>Emits or displays a message and a stack trace for an assertion that always fails.</summary>
	/// <param name="message">The message to emit or display.</param>
	public override void Fail(string message)
	{
		base.Fail(message);
	}

	/// <summary>Emits or displays detailed messages and a stack trace for an assertion that always fails.</summary>
	/// <param name="message">The message to emit or display.</param>
	/// <param name="detailMessage">The detailed message to emit or display.</param>
	public override void Fail(string message, string detailMessage)
	{
		base.Fail(message, detailMessage);
		WriteLine(new StackTrace().ToString());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void WriteWindowsDebugString(string message);

	private void WriteDebugString(string message)
	{
		if (OnWin32)
		{
			WriteWindowsDebugString(message);
		}
		else
		{
			WriteMonoTrace(message);
		}
	}

	private void WriteMonoTrace(string message)
	{
		string monoTraceFile = MonoTraceFile;
		if (!(monoTraceFile == "Console.Out"))
		{
			if (monoTraceFile == "Console.Error")
			{
				Console.Error.Write(message);
			}
			else
			{
				WriteLogFile(message, MonoTraceFile);
			}
		}
		else
		{
			Console.Out.Write(message);
		}
	}

	private void WritePrefix()
	{
		if (!OnWin32)
		{
			WriteMonoTrace(MonoTracePrefix);
		}
	}

	private void WriteImpl(string message)
	{
		if (base.NeedIndent)
		{
			WriteIndent();
			WritePrefix();
		}
		if (Debugger.IsLogging())
		{
			Debugger.Log(0, null, message);
		}
		else
		{
			WriteDebugString(message);
		}
		WriteLogFile(message, LogFileName);
	}

	private void WriteLogFile(string message, string logFile)
	{
		if (logFile != null && logFile.Length != 0)
		{
			FileInfo fileInfo = new FileInfo(logFile);
			StreamWriter streamWriter = null;
			try
			{
				streamWriter = ((!fileInfo.Exists) ? fileInfo.CreateText() : fileInfo.AppendText());
			}
			catch
			{
				return;
			}
			using (streamWriter)
			{
				streamWriter.Write(message);
				streamWriter.Flush();
			}
		}
	}

	/// <summary>Writes the output to the <see langword="OutputDebugString" /> function and to the <see cref="M:System.Diagnostics.Debugger.Log(System.Int32,System.String,System.String)" /> method.</summary>
	/// <param name="message">The message to write to <see langword="OutputDebugString" /> and <see cref="M:System.Diagnostics.Debugger.Log(System.Int32,System.String,System.String)" />.</param>
	public override void Write(string message)
	{
		WriteImpl(message);
	}

	/// <summary>Writes the output to the <see langword="OutputDebugString" /> function and to the <see cref="M:System.Diagnostics.Debugger.Log(System.Int32,System.String,System.String)" /> method, followed by a carriage return and line feed (\r\n).</summary>
	/// <param name="message">The message to write to <see langword="OutputDebugString" /> and <see cref="M:System.Diagnostics.Debugger.Log(System.Int32,System.String,System.String)" />.</param>
	public override void WriteLine(string message)
	{
		string message2 = message + Environment.NewLine;
		WriteImpl(message2);
		base.NeedIndent = true;
	}
}
