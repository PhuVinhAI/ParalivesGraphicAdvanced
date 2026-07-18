using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGiftItem : UIListItemBase
{
	public delegate void UIGiftItemOpened(ulong giftGUID);

	public GameObject OpenGiftButton;

	public GameObject OpenedGiftImage;

	public Image ThumbnailImage;

	public TextMeshProUGUI LabelMoney;

	public TextMeshProUGUI LabelExperience;

	public GameObject RelationshipLabel;

	public TranslatedText RelationshipLabelText;

	private GoalRewardType _giftType;

	private int _money;

	private ulong _itemGUID;

	private int _experience;

	private ulong _relationshipLabel;

	private bool _letOtherScriptGiveReward;

	private ulong _giftGUID;

	public event UIGiftItemOpened OnUIGiftItemOpened;

	public void ClearDelegate()
	{
		this.OnUIGiftItemOpened = null;
	}

	private void RefreshButtons(bool isOpened)
	{
		ThumbnailImage.gameObject.SetActive(_giftType == GoalRewardType.Item);
		LabelExperience.gameObject.SetActive(_giftType == GoalRewardType.Experience);
		LabelMoney.gameObject.SetActive(_giftType == GoalRewardType.Money);
		RelationshipLabel.SetActive(_giftType == GoalRewardType.RelationshipLabelLevel);
		OpenGiftButton.SetActive(!isOpened);
		OpenedGiftImage.SetActive(isOpened);
	}

	public void InitMoney(int money, bool isOpened, ulong giftGUID = 0uL, bool letOtherScriptGiveReward = false)
	{
		_giftType = GoalRewardType.Money;
		_money = money;
		_giftGUID = giftGUID;
		_letOtherScriptGiveReward = letOtherScriptGiveReward;
		LabelMoney.text = TranslationManager.Get("UIGiftItem_MoneyBonus", money.ToString());
		RefreshButtons(isOpened);
	}

	public void InitItem(ulong item, bool isOpened, ulong giftGUID = 0uL, bool letOtherScriptGiveReward = false)
	{
		_giftType = GoalRewardType.Item;
		_itemGUID = item;
		_giftGUID = ((giftGUID == 0L) ? _itemGUID : giftGUID);
		_letOtherScriptGiveReward = letOtherScriptGiveReward;
		Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetItemThumbnailPath(item));
		if (thumbnailAtPath == null)
		{
			ItemThumbnailManager.Instance.CreateRequest(item, OnThumbnailCreated);
		}
		else
		{
			ThumbnailImage.sprite = thumbnailAtPath;
		}
		RefreshButtons(isOpened);
	}

	public void InitExperience(int experience, bool isOpened, ulong giftGUID = 0uL, bool letOtherScriptGiveReward = false)
	{
		_giftType = GoalRewardType.Experience;
		_experience = experience;
		_giftGUID = giftGUID;
		_letOtherScriptGiveReward = letOtherScriptGiveReward;
		LabelExperience.text = TranslationManager.Get("UIGiftItem_ExperienceBonus", experience.ToString());
		RefreshButtons(isOpened);
	}

	public void InitRelationshipLabel(ulong relationshipLabel, bool isOpened, ulong giftGUID = 0uL, bool letOtherScriptGiveReward = false)
	{
		_giftType = GoalRewardType.RelationshipLabelLevel;
		_relationshipLabel = relationshipLabel;
		_giftGUID = giftGUID;
		_letOtherScriptGiveReward = letOtherScriptGiveReward;
		RelationshipLabelText.Key = TranslationManager.Get("RelationshipLabel_" + Settings.Get<RelationshipLabels>().GetLabelByGUID(_relationshipLabel).DisplayName, 0uL);
		RefreshButtons(isOpened);
	}

	public void OnThumbnailCreated(ulong guid, Texture2D texture, Color[] colors)
	{
		ThumbnailImage.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
	}

	public void OnOpenGift()
	{
		OpenGiftButton.SetActive(value: false);
		OpenedGiftImage.SetActive(value: true);
		this.OnUIGiftItemOpened?.Invoke(_giftGUID);
		if (_letOtherScriptGiveReward)
		{
			return;
		}
		if (_giftType == GoalRewardType.Money)
		{
			MoneyManager.Instance.ChangeMoney(_money, 0, "OnOpenGift", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\UIGiftItem.cs", 110);
		}
		if (_giftType == GoalRewardType.Experience)
		{
			ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
			PersonalityManager.Instance.AddPersonalityExperience(characterByGUID, _experience);
		}
		if (_giftType == GoalRewardType.Item)
		{
			if (HouseholdManager.Instance.CurrentHousehold.Data.Characters.Count > 0)
			{
				NotificationManager.Instance.ShowNotification(new NotificationData
				{
					CharacterGUIDs = new ulong[1] { HouseholdManager.Instance.CurrentHousehold.Data.Characters[0] },
					NotificationGUID = Settings.Get<Items>().ItemAddedToInventoryNotification,
					CatalogueItemGUID = _itemGUID
				});
			}
			InventoryManager.Instance.AddToInventory(_itemGUID, 0uL);
		}
		_ = _giftType;
		_ = 3;
		Settings.Get<Audio>().LiveMode.AudioInventoryCollectGiftReward.Play();
	}

	public override void OnF12SearchReferences()
	{
		if (_giftType == GoalRewardType.Item)
		{
			SettingSearchManager.Instance.CreateRequest(_itemGUID, "Item");
		}
	}
}
