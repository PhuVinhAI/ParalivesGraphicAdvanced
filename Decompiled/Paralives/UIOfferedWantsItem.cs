using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIOfferedWantsItem : UIListItemBase
{
	[Header("References")]
	public TooltipOpenerSimple Tooltip;

	public Image WantIcon;

	public SmallCharacterThumbnailList CharacterList;

	public TextMeshProUGUI WantNameLabel;

	private AssetCharacterOfferedWant _want;

	public void Init(AssetCharacterOfferedWant want)
	{
		_want = want;
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(want.WantGUID);
		BrainTriggerAndLogic brainTriggerAndLogicByGUID = Settings.Get<BrainLogic>().GetBrainTriggerAndLogicByGUID(want.BrainLogicGUID);
		string wantFullName = WantsManager.Instance.GetWantFullName(wantByGUID, want);
		WantNameLabel.text = wantFullName;
		Tooltip.TranslationKeyOfTextToShow = "BrainLogic_" + brainTriggerAndLogicByGUID.DisplayName;
		CharacterList.UpdateCharacter(want.OtherCharacterGUID);
		WantIcon.gameObject.SetActive(wantByGUID.Icon != 0);
		WantIcon.sprite = AssetManager.Instance.GetSprite(wantByGUID.Icon);
	}

	protected override void OnClick()
	{
		WantsTutorialManager.Instance.AdvanceTutorial();
		WantClicked();
	}

	public void WantClicked()
	{
		UI.Get<UIThoughts>(0).UIWants2.OnWantItemClicked(_want);
		UI.Get<UIOfferedWants>(0).Hide();
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(_want.WantGUID, "Want");
	}
}
