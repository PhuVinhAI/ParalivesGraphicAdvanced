using UnityEngine;
using UnityEngine.UI;

public class UIProfileSimpleImageAndTextItem : UIListItemBase
{
	public Image Image;

	public TranslatedText Text;

	public void Refresh(string translatedTextKey, string[] parameters = null, ulong spriteGUID = 0uL)
	{
		Text.Key = translatedTextKey;
		Text.SetParameters(parameters);
		Sprite sprite = AssetManager.Instance.GetSprite(spriteGUID);
		if (sprite != null)
		{
			Image.sprite = sprite;
		}
	}
}
