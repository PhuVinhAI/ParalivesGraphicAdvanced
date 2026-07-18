using System.Collections.Generic;
using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITogetherCard : UIListItemBase
{
	[Header("Show/Hide Animation")]
	public UIContainer UIContainer;

	public AnimationContainerGroup UIAnimationContainerGroup;

	public float AnimationDelayBetweenCards;

	[Header("Visuals")]
	public CanvasGroup Canvas;

	public RectTransform Content;

	public Image ImageBackground;

	public Image BottomArrow;

	[Header("Card Content")]
	public TranslatedText Label;

	public Image ImageIconPersonality;

	public Image ImageInventoryItem;

	public TranslatedText LabelPersonalityTrait;

	public GameObject SuccessChanceContainer;

	public TextMeshProUGUI SuccessChanceLabel;

	public SmallCharacterThumbnailList CharacterThumbnails;

	public GameObject RelationshipLabelContainer;

	public TextMeshProUGUI RelationshipLabelText;

	[Header("Variants")]
	public GameObject ChangeVariantButton;

	public UIList FakeVariantsList;

	private int _cardIndex = -1;

	private ulong _characterGUID;

	private ulong _socialGroupGUID;

	private List<ulong> _charactersForced;

	private List<ulong> _targets = new List<ulong>();

	private List<TogetherCard> _variants;

	private int _variantIndex;

	private UICharacterItem _parent;

	private bool _hasSuccessChance;

	private ulong _skinGUID;

	private ulong _requestGUID;

	private Together _setting;

	public ulong CardGUID { get; set; }

	public void Init(ulong togetherCardGUID, int togetherCardIndex, ulong characterGUID, ulong socialGroupGUID, List<ulong> characters, ulong skinGUID, ulong requestGUID, bool isVariant = false)
	{
		_setting = Settings.Get<Together>();
		TogetherCard cardByGUID = _setting.GetCardByGUID(togetherCardGUID);
		base.Interactable = true;
		_parent = GetComponentInParent<UICharacterItem>();
		_targets = new List<ulong>();
		_charactersForced = new List<ulong>();
		if (cardByGUID.CardType == TogetherCardType.Storyteller)
		{
			_charactersForced = characters;
		}
		else
		{
			_targets = characters;
		}
		CardGUID = togetherCardGUID;
		_characterGUID = characterGUID;
		_socialGroupGUID = socialGroupGUID;
		_cardIndex = togetherCardIndex;
		_skinGUID = skinGUID;
		_requestGUID = requestGUID;
		if (!isVariant)
		{
			Paralives.UIAnimations.AnimationUnit[] animations = UIAnimationContainerGroup.Animations;
			foreach (Paralives.UIAnimations.AnimationUnit animationUnit in animations)
			{
				if (animationUnit is AnimationInOut)
				{
					((AnimationInOut)animationUnit).StartDelayIn = (float)togetherCardIndex * AnimationDelayBetweenCards;
				}
			}
			UIContainer.Show();
			Content.localEulerAngles = new Vector3(0f, 0f, Random.Range(_setting.RandomCardAngleRange.x, _setting.RandomCardAngleRange.y));
		}
		Label.Key = "TogetherCard_" + cardByGUID.DisplayName;
		if (cardByGUID.InjectSkinIntoCard && skinGUID != 0L)
		{
			Skins skins = Settings.Get<Skins>();
			Skin skinByGUID = skins.GetSkinByGUID(skinGUID);
			if (skinByGUID != null)
			{
				SkinProperty property = skinByGUID.GetProperty(skins.SkinSelectionUITitlePropertyTag);
				if (property != null)
				{
					Label.SetParameters(TranslationManager.Get("Skin_" + property.StringValue));
				}
			}
		}
		if (cardByGUID.InjectRequestIntoCard && requestGUID != 0L)
		{
			Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(requestGUID);
			if (goalByGUID != null)
			{
				Label.SetParameters(TranslationManager.Get("Goal_" + goalByGUID.DisplayName));
			}
		}
		ulong num = 0uL;
		ulong num2 = 0uL;
		float num3 = -1f;
		List<ContextRequirement> allCardRequirements = TogetherManager.Instance.GetAllCardRequirements(cardByGUID, onlyGetMultipleRequirements: false);
		if (allCardRequirements != null)
		{
			foreach (ContextRequirement item in allCardRequirements)
			{
				if (item.MustBeTrue)
				{
					if (item.Type == ContextRequirementType.HasPersonalityTrait)
					{
						num = item.PersonalityTrait;
					}
					if (item.Type == ContextRequirementType.HasItemInInventory)
					{
						num2 = item.CatalogueItem;
					}
					if (item.Type == ContextRequirementType.PersonalityTraitStat)
					{
						num = item.PersonalityTrait;
						num3 = item.Value;
					}
				}
			}
		}
		LabelPersonalityTrait.gameObject.SetActive(num != 0);
		ImageIconPersonality.gameObject.SetActive(num != 0);
		ImageInventoryItem.gameObject.SetActive(num2 != 0);
		if (num != 0L)
		{
			string text = TranslationManager.Get("Trait_" + Settings.Get<Personalities>().GetPersonalityTraitByGUID(num).DisplayName);
			if (num3 != -1f)
			{
				text = text + " " + num3;
			}
			LabelPersonalityTrait.Text.text = text;
		}
		if (num2 != 0L)
		{
			Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetItemThumbnailPath(num2));
			if (thumbnailAtPath != null)
			{
				ImageInventoryItem.sprite = thumbnailAtPath;
			}
		}
		ulong guid = _setting.DefaultCategory;
		if (cardByGUID.Category != 0L)
		{
			guid = cardByGUID.Category;
		}
		TogetherCardCategory categoryByGUID = _setting.GetCategoryByGUID(guid);
		ImageBackground.color = categoryByGUID.BackgroundColor;
		Label.Text.color = categoryByGUID.TextColor;
		bool active = false;
		float num4 = 0f;
		_hasSuccessChance = false;
		if (cardByGUID.HasSuccessChance)
		{
			_hasSuccessChance = true;
			List<ulong> list = _targets;
			if (_targets == null || _targets.Count == 0)
			{
				list = TogetherManager.Instance.GetCharactersThatCanBeTargettedForCard(socialGroupGUID, togetherCardGUID, characterGUID);
			}
			foreach (ulong item2 in list)
			{
				(bool, float, float, (float, string)[]) successChanceForSpecificTargetOnCard = TogetherManager.Instance.GetSuccessChanceForSpecificTargetOnCard(socialGroupGUID, togetherCardGUID, characterGUID, item2);
				if (successChanceForSpecificTargetOnCard.Item1)
				{
					active = true;
					if (num4 < successChanceForSpecificTargetOnCard.Item2)
					{
						num4 = successChanceForSpecificTargetOnCard.Item2;
					}
				}
			}
			num4 = Mathf.Min(100f, num4);
		}
		SuccessChanceContainer.SetActive(active);
		SuccessChanceLabel.text = $"{num4}%";
		CharacterThumbnails.UpdateCharacters(_charactersForced);
		BottomArrow.gameObject.SetActive(characterGUID != 0L && togetherCardIndex == 1);
		BottomArrow.color = categoryByGUID.BackgroundColor;
		bool firstTimeSetupVariants = false;
		if (_variants == null)
		{
			SetupVariants(_setting, socialGroupGUID, characterGUID);
			firstTimeSetupVariants = true;
		}
		UpdateFakeVariants(_setting, firstTimeSetupVariants);
		if (characterGUID == 0L)
		{
			ulong labelAffectedByCard = TogetherManager.Instance.GetLabelAffectedByCard(togetherCardGUID);
			RelationshipLabelContainer.SetActive(labelAffectedByCard != 0);
			if (labelAffectedByCard != 0L)
			{
				RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(labelAffectedByCard);
				if (labelByGUID != null)
				{
					RelationshipLabelText.text = TranslationManager.Get("RelationshipLabel_" + labelByGUID.DisplayName, 0uL) + " +1";
				}
			}
		}
		else
		{
			RelationshipLabelContainer.SetActive(value: false);
		}
	}

	private void UpdateFakeVariants(Together setting, bool firstTimeSetupVariants)
	{
		int num = 0;
		for (int num2 = _variants.Count - 1; num2 >= 0; num2--)
		{
			int num3 = (_variantIndex + num2) % _variants.Count;
			if (num3 != _variantIndex)
			{
				UITogetherCardFakeVariantCard orReplaceItemAtIndex = FakeVariantsList.GetOrReplaceItemAtIndex<UITogetherCardFakeVariantCard>(num);
				if (firstTimeSetupVariants)
				{
					orReplaceItemAtIndex.transform.localEulerAngles = new Vector3(0f, 0f, Random.Range(setting.RandomCardAngleRange.x, setting.RandomCardAngleRange.y));
				}
				ulong guid = setting.DefaultCategory;
				if (_variants[num3].Category != 0L)
				{
					guid = _variants[num3].Category;
				}
				TogetherCardCategory categoryByGUID = setting.GetCategoryByGUID(guid);
				orReplaceItemAtIndex.CardBackground.color = categoryByGUID.BackgroundColor;
				num++;
			}
		}
		FakeVariantsList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	private void SetupVariants(Together setting, ulong socialGroupGUID, ulong characterGUID)
	{
		_variantIndex = 0;
		_variants = new List<TogetherCard>();
		List<TogetherCard> variantsForCard = setting.GetVariantsForCard(CardGUID);
		if (variantsForCard.Count <= 1)
		{
			ChangeVariantButton.SetActive(value: false);
			return;
		}
		foreach (TogetherCard item in variantsForCard)
		{
			if (TogetherManager.Instance.CanVariantBeChosen(item, socialGroupGUID, characterGUID))
			{
				_variants.Add(item);
			}
		}
		RefreshVariantButton();
	}

	public void RefreshVariantButton()
	{
		ChangeVariantButton.SetActive(_variants.Count > 1);
	}

	public void SwitchVariant()
	{
		_variantIndex++;
		if (_variantIndex >= _variants.Count)
		{
			_variantIndex = 0;
		}
		UI.Get<UICharacters>(0).UnsetSuccessChanceHovering(CardGUID);
		_targets.Clear();
		Init(_variants[_variantIndex].GUID, _cardIndex, _characterGUID, _socialGroupGUID, _targets, _skinGUID, _requestGUID, isVariant: true);
		Settings.Get<Audio>().LiveMode.AudioTogetherCardsVariant.Play();
	}

	protected override void OnClick()
	{
		UI.Get<UICharacters>(0).OnTogetherCardClicked(this, CardGUID, _characterGUID, _socialGroupGUID, _charactersForced, _targets, _skinGUID, _requestGUID);
	}

	protected override void OnRightClick()
	{
		if (_setting.ShowAllAvailableCards)
		{
			OnDeactivateForPool();
			base.gameObject.SetActive(value: false);
		}
	}

	public override void OnDeactivateForPool()
	{
		base.OnDeactivateForPool();
		base.IsOn = false;
		_variants = null;
		UIContainer.Hide();
		CardGUID = 0uL;
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(CardGUID, "Together Card v2");
	}

	private void Update()
	{
		if (base.IsMouseHovered && _parent != null)
		{
			_parent.IsMouseHovered = false;
			_parent.OnHoverEnd();
		}
		if (_hasSuccessChance && base.IsMouseHovered)
		{
			List<ulong> charactersThatCanBeSelected = _targets;
			if (_targets == null || _targets.Count == 0)
			{
				charactersThatCanBeSelected = TogetherManager.Instance.GetCharactersThatCanBeTargettedForCard(_socialGroupGUID, CardGUID, _characterGUID);
			}
			UI.Get<UICharacters>(0).SetSuccessChanceHovering(isHovered: true, charactersThatCanBeSelected, _socialGroupGUID, CardGUID, _characterGUID);
		}
		else
		{
			UI.Get<UICharacters>(0).UnsetSuccessChanceHovering(CardGUID);
		}
	}
}
