using System;
using System.Collections.Generic;

namespace TriLibCore.SFB;

public class StandaloneFileBrowser
{
	private static readonly IStandaloneFileBrowser<ItemWithStream> _platformWrapper = new StandaloneFileBrowserWindows();

	public static IList<ItemWithStream> OpenFilePanel(string title, string directory, string extension, bool multiselect)
	{
		ExtensionFilter[] extensions = (string.IsNullOrEmpty(extension) ? null : new ExtensionFilter[1]
		{
			new ExtensionFilter("", extension)
		});
		return OpenFilePanel(title, directory, extensions, multiselect);
	}

	public static IList<ItemWithStream> OpenFilePanel(string title, string directory, ExtensionFilter[] extensions, bool multiselect)
	{
		return _platformWrapper.OpenFilePanel(title, directory, extensions, multiselect);
	}

	public static void OpenFilePanelAsync(string title, string directory, string extension, bool multiselect, Action<IList<ItemWithStream>> cb)
	{
		ExtensionFilter[] extensions = (string.IsNullOrEmpty(extension) ? null : new ExtensionFilter[1]
		{
			new ExtensionFilter("", extension)
		});
		OpenFilePanelAsync(title, directory, extensions, multiselect, cb);
	}

	public static void OpenFilePanelAsync(string title, string directory, ExtensionFilter[] extensions, bool multiselect, Action<IList<ItemWithStream>> cb)
	{
		_platformWrapper.OpenFilePanelAsync(title, directory, extensions, multiselect, cb);
	}

	public static IList<ItemWithStream> OpenFolderPanel(string title, string directory, bool multiselect)
	{
		return _platformWrapper.OpenFolderPanel(title, directory, multiselect);
	}

	public static void OpenFolderPanelAsync(string title, string directory, bool multiselect, Action<IList<ItemWithStream>> cb)
	{
		_platformWrapper.OpenFolderPanelAsync(title, directory, multiselect, cb);
	}

	public static ItemWithStream SaveFilePanel(string title, string directory, string defaultName, string extension)
	{
		ExtensionFilter[] extensions = (string.IsNullOrEmpty(extension) ? null : new ExtensionFilter[1]
		{
			new ExtensionFilter("", extension)
		});
		return SaveFilePanel(title, directory, defaultName, extensions);
	}

	public static ItemWithStream SaveFilePanel(string title, string directory, string defaultName, ExtensionFilter[] extensions)
	{
		return _platformWrapper.SaveFilePanel(title, directory, defaultName, extensions);
	}

	public static void SaveFilePanelAsync(string title, string directory, string defaultName, string extension, Action<ItemWithStream> cb)
	{
		ExtensionFilter[] extensions = (string.IsNullOrEmpty(extension) ? null : new ExtensionFilter[1]
		{
			new ExtensionFilter("", extension)
		});
		SaveFilePanelAsync(title, directory, defaultName, extensions, cb);
	}

	public static void SaveFilePanelAsync(string title, string directory, string defaultName, ExtensionFilter[] extensions, Action<ItemWithStream> cb)
	{
		_platformWrapper.SaveFilePanelAsync(title, directory, defaultName, extensions, cb);
	}
}
