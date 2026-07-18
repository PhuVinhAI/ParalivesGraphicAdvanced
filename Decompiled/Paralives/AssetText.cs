using System.IO;

public class AssetText : AssetData
{
	private string _text;

	public override AssetType AssetType => AssetType.Text;

	public string Text
	{
		get
		{
			if (!base.IsLoaded)
			{
				_text = LoadText(base.FilePath);
				base.IsLoaded = true;
			}
			return _text;
		}
	}

	public static string LoadText(string filePath)
	{
		return File.ReadAllText(filePath);
	}

	public override void TriggerLoadProcess()
	{
		_ = Text;
	}

	public override void Unload()
	{
		base.Unload();
		_text = null;
	}
}
