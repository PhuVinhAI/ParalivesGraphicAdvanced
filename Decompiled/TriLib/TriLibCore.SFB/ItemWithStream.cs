using System.IO;

namespace TriLibCore.SFB;

public class ItemWithStream
{
	public string Name { get; set; }

	public Stream Stream { private get; set; }

	public bool HasData
	{
		get
		{
			if (string.IsNullOrWhiteSpace(Name))
			{
				return Stream != null;
			}
			return true;
		}
	}

	public Stream OpenStream()
	{
		if (Stream == null && Name != null)
		{
			return File.OpenRead(Name);
		}
		return Stream;
	}
}
