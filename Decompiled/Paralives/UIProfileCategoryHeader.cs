public class UIProfileCategoryHeader : UIListItemBase
{
	public TranslatedText Text;

	public void Refresh(string translationKey)
	{
		Text.Key = translationKey;
	}
}
