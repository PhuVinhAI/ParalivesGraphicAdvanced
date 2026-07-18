using Setting;
using UnityEngine;

public class UIStorytellerSelectionItem : UIListItemBase
{
	[Header("References")]
	public UIStorytellerPortrait UIStorytellerPortrait;

	public TooltipOpenerSimple TooltipOpenerSimple;

	public GameObject IconIsCustomStoryteller;

	private UIStorytellerSelection _uiStorytellerSelection;

	public Storyteller Storyteller { get; private set; }

	public bool IsCustomStoryteller { get; set; }

	public void Init(UIStorytellerSelection uiStorytellerSelection, Storyteller storyteller, bool isCustomStoryteller)
	{
		_uiStorytellerSelection = uiStorytellerSelection;
		Storyteller = storyteller;
		IsCustomStoryteller = isCustomStoryteller;
		IconIsCustomStoryteller.SetActive(isCustomStoryteller);
		UIStorytellerPortrait.RefreshStoryteller(storyteller);
		TooltipOpenerSimple.TranslationKeyOfTextToShow = (isCustomStoryteller ? "UIStoryteller_CustomStoryteller" : ("Storyteller_" + storyteller.DisplayName));
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		_uiStorytellerSelection.SetCurrentStoryteller(Storyteller, IsCustomStoryteller);
	}

	public override void OnF12SearchReferences()
	{
		if (!IsCustomStoryteller)
		{
			SettingSearchManager.Instance.CreateDirectRequest(Storyteller.GUID, base.OnF12SearchCompleted);
		}
	}
}
