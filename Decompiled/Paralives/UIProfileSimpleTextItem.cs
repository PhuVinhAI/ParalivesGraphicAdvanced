public class UIProfileSimpleTextItem : UIListItemBase
{
	public TranslatedText Text;

	public void Refresh(string translatedTextKey, string[] parameters = null)
	{
		Text.Key = translatedTextKey;
		Text.SetParameters(parameters);
	}
}
