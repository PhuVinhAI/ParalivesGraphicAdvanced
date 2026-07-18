namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Letter
{
	public bool Enabled = true;

	public ulong GUID;

	[TranslatedText("Letter_", "")]
	public string DisplayName;

	[TranslatedText("Letter_Title_", "")]
	public string MailTitle;

	public bool CustomLocalizationParameterOrder;

	[VisibilityBasedOnBoolField("CustomLocalizationParameterOrder", true)]
	public EnumAndGuid<MailLocalizationProperty>[] LocalizationParametersOrder;

	public LetterAddressedTo AddressedTo;

	public SentBy SentBy;

	public LetterDisplayFormat DisplayFormat;

	[AssetInspector(AssetType.Texture)]
	public ulong Image;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public UlongAndGuid[] Gifts;

	public int MoneyGift;
}
