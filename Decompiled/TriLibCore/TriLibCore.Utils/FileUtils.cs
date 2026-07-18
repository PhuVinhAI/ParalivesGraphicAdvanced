using System;
using System.IO;

namespace TriLibCore.Utils;

public static class FileUtils
{
	public static string FindFile(string basePath, string originalPath)
	{
		originalPath = SanitizePath(originalPath);
		string filename = GetFilename(originalPath);
		string text = originalPath;
		if (basePath != null && !File.Exists(text) && originalPath.StartsWith(".."))
		{
			text = SanitizePath(basePath + originalPath);
		}
		if (basePath != null && !File.Exists(text))
		{
			text = SanitizePath(basePath + "/" + originalPath);
		}
		if (!File.Exists(text))
		{
			text = filename;
		}
		if (basePath != null && !File.Exists(text))
		{
			text = SanitizePath(basePath + "/" + filename);
		}
		if (File.Exists(text))
		{
			return text;
		}
		return null;
	}

	public static string GetShortFilename(string filename)
	{
		if (string.IsNullOrWhiteSpace(filename))
		{
			return null;
		}
		filename = SanitizePath(filename);
		int num = filename.LastIndexOf("/");
		if (num >= 0)
		{
			return filename.Substring(num + 1);
		}
		return filename;
	}

	public static string GetFileDirectory(string filename)
	{
		if (string.IsNullOrWhiteSpace(filename))
		{
			return null;
		}
		filename = SanitizePath(filename);
		int num = filename.LastIndexOf("/");
		if (num >= 0)
		{
			return filename.Substring(0, num);
		}
		return null;
	}

	public static string GetFilenameWithoutExtension(string filename)
	{
		if (filename == null)
		{
			return null;
		}
		filename = SanitizePath(filename);
		int num = filename.LastIndexOf('.');
		if (num < 0)
		{
			return filename;
		}
		int num2 = filename.LastIndexOf("/", StringComparison.Ordinal);
		if (num2 >= 0)
		{
			return filename.Substring(num2 + 1, num - num2 - 1);
		}
		return filename.Substring(0, num);
	}

	public static string GetFileExtension(string path, bool includeDot = true)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return null;
		}
		path = SanitizePath(path);
		int num = path.LastIndexOf('.');
		if (num < 0)
		{
			return null;
		}
		return path.Substring(includeDot ? num : (num + 1)).ToLowerInvariant();
	}

	public static string GetFilename(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return null;
		}
		path = SanitizePath(path);
		string fileName = Path.GetFileName(path);
		if (path == fileName)
		{
			int num = path.LastIndexOf("/");
			if (num >= 0)
			{
				return path.Substring(num + 1);
			}
			return path;
		}
		return fileName;
	}

	public static byte[] LoadFileData(string filename)
	{
		try
		{
			if (filename == null)
			{
				return new byte[0];
			}
			return File.ReadAllBytes(SanitizePath(filename));
		}
		catch (Exception)
		{
			return new byte[0];
		}
	}

	public static FileStream LoadFileStream(string filename)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(filename))
			{
				return null;
			}
			return new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static string SanitizePath(string path)
	{
		path = path.Replace('\\', '/');
		return path;
	}
}
