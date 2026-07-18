using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UIOccupationOffers : UIWindow
{
	public TranslatedText LabelNoMoreJobPostings;

	public UIList UIListOffers;

	public UIList UIListDomains;

	public GameObject PanelFilter;

	public RectTransform ButtonFilterByDomain;

	public TranslatedText DomainsFiltered;

	private ulong _selectedFilterDomain;

	private ulong _currentCharacterGenderGUID;

	private bool _showFilters;

	public AssetCharacter Character { get; private set; }

	public OccupationOffer OfferToDisplay { get; set; }

	public OccupationOffer[] OccupationOffers { get; private set; }

	public void Init(ulong characterGUID, OccupationOffer[] occupationOffers, bool showFilters = false)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		Character = character;
		_currentCharacterGenderGUID = PersonalityManager.Instance.GetGenderFromPronouns(Character);
		OfferToDisplay = null;
		OccupationOffers = occupationOffers;
		_showFilters = showFilters;
		PanelFilter.SetActive(showFilters);
		Occupations occupations = Settings.Get<Occupations>();
		if (showFilters && occupations.AllDomains != null && occupations.AllDomains.Length != 0)
		{
			int num = 0;
			OccupationDomain[] allDomains = occupations.AllDomains;
			foreach (OccupationDomain domain in allDomains)
			{
				if (num == 0)
				{
					_selectedFilterDomain = occupations.AllDomains[0].GUID;
				}
				UIListDomains.GetOrReplaceItemAtIndex<UIOccupationOffersDomainItem>(num++).Refresh(this, domain);
			}
			UIListDomains.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		}
		LabelNoMoreJobPostings.Key = (showFilters ? "UIOccupationOffers_NoMoreJobPostingsForThisDomain" : "UIOccupationOffers_NoMoreJobPostings");
	}

	private void Update()
	{
		if (!base.IsVisible || OccupationOffers == null)
		{
			return;
		}
		Occupations occupations = Settings.Get<Occupations>();
		if (_showFilters)
		{
			foreach (UIListItemBase currentItem in UIListDomains.CurrentItems)
			{
				UIOccupationOffersDomainItem uIOccupationOffersDomainItem = currentItem as UIOccupationOffersDomainItem;
				uIOccupationOffersDomainItem.Button.IsOn = uIOccupationOffersDomainItem._domainGUID == _selectedFilterDomain;
			}
		}
		int num = 0;
		List<OccupationOffer> list = new List<OccupationOffer>();
		OccupationOffer[] occupationOffers = OccupationOffers;
		foreach (OccupationOffer occupationOffer in occupationOffers)
		{
			Occupation occupationByGUID = occupations.GetOccupationByGUID(occupationOffer.Occupation);
			bool flag = false;
			if (_showFilters && _selectedFilterDomain != 0L)
			{
				flag = false;
				UlongAndGuid[] domains = occupationByGUID.Domains;
				for (int j = 0; j < domains.Length; j++)
				{
					if (domains[j] == _selectedFilterDomain)
					{
						flag = true;
					}
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				list.Add(occupationOffer);
			}
		}
		list.Sort(delegate(OccupationOffer x, OccupationOffer y)
		{
			int num2 = x.RequiredApplicationPoints.CompareTo(y.RequiredApplicationPoints);
			if (num2 == 0)
			{
				num2 = x.StartingRank.CompareTo(y.StartingRank);
			}
			return num2;
		});
		foreach (OccupationOffer item in list)
		{
			UIListOffers.GetOrReplaceItemAtIndex<UIOccupationOfferItem>(num++).Refresh(this, item, _currentCharacterGenderGUID);
		}
		LabelNoMoreJobPostings.gameObject.SetActive(num == 0);
		UIListOffers.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	public void ToggleSelectedDomain(ulong domain)
	{
		_selectedFilterDomain = domain;
	}

	public override void Show()
	{
		base.Show();
	}

	public override void Back()
	{
		Hide();
	}
}
