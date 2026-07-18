using Setting;
using UnityEngine.UI;

public class UIOccupationOffersDomainItem : UIListItemBase
{
	public TranslatedText DomainLabel;

	public ParaToggle Button;

	public Image DomainIcon;

	private UIOccupationOffers _ui;

	public ulong _domainGUID { get; private set; }

	public void Refresh(UIOccupationOffers ui, OccupationDomain domain)
	{
		DomainLabel.Key = "OccupationDomain_" + domain.DisplayName;
		DomainIcon.sprite = AssetManager.Instance.GetSprite(domain.Icon);
		_ui = ui;
		_domainGUID = domain.GUID;
	}

	public void OnClickDomain()
	{
		_ui.ToggleSelectedDomain(_domainGUID);
	}
}
