using TMPro;
using UnityEngine;

public class AssetFont : AssetData
{
	private TMP_FontAsset _fontAsset;

	public const string TTFFileExtension = "ttf";

	public override AssetType AssetType => AssetType.Font;

	public TMP_FontAsset FontAsset
	{
		get
		{
			if (!base.IsLoaded)
			{
				Font font = new Font(base.FilePath);
				_fontAsset = TMP_FontAsset.CreateFontAsset(font);
				base.IsLoaded = true;
			}
			return _fontAsset;
		}
	}
}
