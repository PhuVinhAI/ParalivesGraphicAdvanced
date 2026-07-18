using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace TriLibCore.SFB;

public class StandaloneFileBrowserWindows : IStandaloneFileBrowser<ItemWithStream>
{
	private const int BufferSize = 2048;

	[DllImport("StandaloneFileBrowser", CharSet = CharSet.Unicode)]
	private static extern bool DialogOpenFilePanel(IntPtr buffer, int bufferSize, [MarshalAs(UnmanagedType.LPWStr)] string title, [MarshalAs(UnmanagedType.LPWStr)] string directory, [MarshalAs(UnmanagedType.LPWStr)] string extension, bool multiselect);

	[DllImport("StandaloneFileBrowser", CharSet = CharSet.Unicode)]
	private static extern bool DialogOpenFilePanelAsync(IntPtr buffer, int bufferSize, [MarshalAs(UnmanagedType.LPWStr)] string title, [MarshalAs(UnmanagedType.LPWStr)] string directory, [MarshalAs(UnmanagedType.LPWStr)] string extension, bool multiselect, AsyncCallback callback);

	[DllImport("StandaloneFileBrowser", CharSet = CharSet.Unicode)]
	private static extern bool DialogOpenFolderPanel(IntPtr buffer, int bufferSize, [MarshalAs(UnmanagedType.LPWStr)] string title, [MarshalAs(UnmanagedType.LPWStr)] string directory, bool multiselect);

	[DllImport("StandaloneFileBrowser", CharSet = CharSet.Unicode)]
	private static extern void DialogOpenFolderPanelAsync(IntPtr buffer, int bufferSize, [MarshalAs(UnmanagedType.LPWStr)] string title, [MarshalAs(UnmanagedType.LPWStr)] string directory, bool multiselect, AsyncCallback callback);

	[DllImport("StandaloneFileBrowser", CharSet = CharSet.Unicode)]
	private static extern bool DialogSaveFilePanel(IntPtr buffer, int bufferSize, [MarshalAs(UnmanagedType.LPWStr)] string title, [MarshalAs(UnmanagedType.LPWStr)] string directory, [MarshalAs(UnmanagedType.LPWStr)] string defaultName, [MarshalAs(UnmanagedType.LPWStr)] string extension);

	[DllImport("StandaloneFileBrowser", CharSet = CharSet.Unicode)]
	private static extern void DialogSaveFilePanelAsync(IntPtr buffer, int bufferSize, [MarshalAs(UnmanagedType.LPWStr)] string title, [MarshalAs(UnmanagedType.LPWStr)] string directory, [MarshalAs(UnmanagedType.LPWStr)] string defaultName, [MarshalAs(UnmanagedType.LPWStr)] string extension, AsyncCallback callback);

	public IList<ItemWithStream> OpenFilePanel(string title, string directory, ExtensionFilter[] extensions, bool multiselect)
	{
		List<ItemWithStream> list = new List<ItemWithStream>();
		char[] array = new char[2048];
		GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
		if (DialogOpenFilePanel(gCHandle.AddrOfPinnedObject(), 2048, title, directory, GetFilterFromFileExtensionList(extensions), multiselect))
		{
			ParseResults(array, list, multiselect);
		}
		gCHandle.Free();
		return list.ToArray();
	}

	public void OpenFilePanelAsync(string title, string directory, ExtensionFilter[] extensions, bool multiselect, Action<IList<ItemWithStream>> cb)
	{
		cb(OpenFilePanel(title, directory, extensions, multiselect));
	}

	public IList<ItemWithStream> OpenFolderPanel(string title, string directory, bool multiselect)
	{
		List<ItemWithStream> list = new List<ItemWithStream>();
		char[] array = new char[2048];
		GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
		if (DialogOpenFolderPanel(gCHandle.AddrOfPinnedObject(), 2048, title, directory, multiselect))
		{
			ParseResults(array, list, multiselect);
		}
		gCHandle.Free();
		return list;
	}

	public void OpenFolderPanelAsync(string title, string directory, bool multiselect, Action<IList<ItemWithStream>> cb)
	{
		cb(OpenFolderPanel(title, directory, multiselect));
	}

	public ItemWithStream SaveFilePanel(string title, string directory, string defaultName, ExtensionFilter[] extensions)
	{
		List<ItemWithStream> list = new List<ItemWithStream>();
		char[] array = new char[2048];
		GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
		if (DialogSaveFilePanel(gCHandle.AddrOfPinnedObject(), 2048, title, directory, defaultName, GetFilterFromFileExtensionList(extensions)))
		{
			ParseResults(array, list, multiselect: false);
		}
		gCHandle.Free();
		if (list.Count <= 0)
		{
			return null;
		}
		return list[0];
	}

	public void SaveFilePanelAsync(string title, string directory, string defaultName, ExtensionFilter[] extensions, Action<ItemWithStream> cb)
	{
		cb(SaveFilePanel(title, directory, defaultName, extensions));
	}

	private static string GetFilterFromFileExtensionList(ExtensionFilter[] extensions)
	{
		string text = "";
		if (extensions != null)
		{
			for (int i = 0; i < extensions.Length; i++)
			{
				ExtensionFilter extensionFilter = extensions[i];
				string[] extensions2;
				if (!string.IsNullOrWhiteSpace(extensionFilter.Name))
				{
					text += extensionFilter.Name;
				}
				else
				{
					string text2 = "";
					extensions2 = extensionFilter.Extensions;
					foreach (string text3 in extensions2)
					{
						if (text2 != "")
						{
							text2 += ",";
						}
						text2 = text2 + "(*" + ((text3[0] == '.') ? text3.Substring(1) : text3) + ")";
					}
					text += text2;
				}
				text += "\0";
				extensions2 = extensionFilter.Extensions;
				foreach (string text4 in extensions2)
				{
					text = text + "*" + ((text4[0] == '.') ? text4.Substring(1) : text4) + ";";
				}
				text += "\0";
			}
		}
		return text + "\0";
	}

	private static void ParseResults(char[] buffer, List<ItemWithStream> results, bool multiselect)
	{
		List<char> list = new List<char>();
		foreach (char c in buffer)
		{
			if (c == '\0')
			{
				string text = new string(list.ToArray());
				if (!string.IsNullOrWhiteSpace(text) && text != "\0")
				{
					string name = ((multiselect && results.Count > 0) ? (results[0].Name + "\\" + text) : text);
					results.Add(new ItemWithStream
					{
						Name = name
					});
				}
				list.Clear();
			}
			else
			{
				list.Add(c);
			}
		}
		if (multiselect && results.Count > 1)
		{
			results.RemoveAt(0);
		}
	}
}
