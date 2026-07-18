using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Wants : SettingBase
{
	[Dangerous(false, 0f)]
	[IgnoreGenerateSettingAPI]
	public bool EnableWants;

	[GenerateDuplicationAPI("")]
	public Want[] AllWants;

	[IgnoreGenerateSettingAPI]
	public ChainQuestTag[] AllChainQuestTags;

	[Header("Want Completion Personality Experience Reward Tiers")]
	[IgnoreGenerateSettingAPI]
	public WantPersonalityExperienceTier[] AllWantPersonalityExperienceTiers;

	[SettingItemReference(typeof(Wants), "AllWantPersonalityExperienceTiers", true)]
	[Tooltip("Used if a want has no experience tier set")]
	[IgnoreGenerateSettingAPI]
	public ulong DefaultPersonalityExperienceTier;

	[Tooltip("Used if a want has no experience tier set AND the DefaultPersonalityExperienceTier is null")]
	[VisibilityBasedOnUndefinedUlongField("DefaultPersonalityExperienceTier", true)]
	[IgnoreGenerateSettingAPI]
	public int DefaultPersonalityExperience = 1;

	[Header("Character Settings")]
	[IgnoreGenerateSettingAPI]
	public int WantCapacity = 3;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	[IgnoreGenerateSettingAPI]
	public ulong WantCompletedNotification;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	[IgnoreGenerateSettingAPI]
	public ulong WantFailedNotification;

	[Header("Generic Emotions For Wants")]
	[Tooltip("Each requirement is looped, if one is true the matching emotion is returned, if all requirements are false the one outside the array is used")]
	[IgnoreGenerateSettingAPI]
	public ContextRequirement[] GenericEmotionRequirements;

	[Tooltip("Each requirement is looped, if one is true the matching emotion is returned, if all requirements are false the one outside the array is used")]
	[IgnoreGenerateSettingAPI]
	[SettingItemReference(typeof(Emotions), "AllEmotions", true)]
	public UlongAndGuid[] GenericEmotions;

	[Tooltip("Each requirement is looped, if one is true the matching emotion is returned, if all requirements are false the one outside the array is used")]
	[IgnoreGenerateSettingAPI]
	[SettingItemReference(typeof(Emotions), "AllEmotions", true)]
	public ulong GenericEmotion;

	[Header("Visuals")]
	[AssetInspector(AssetType.Texture)]
	public ulong DefaultWantIcon;

	public Color OfferedWantIconColor = new Color(0.2975554f, 0.46183f, 59f / 106f);

	public Color ActiveWantIconColor = new Color(0.812804f, 0.9134369f, 103f / 106f);

	public Vector2 RandomWantAngleRange = new Vector2(-4f, 4f);

	[Header("Debug")]
	[Tooltip("If checked, the notion of cooldown will not be taken into account and PICK commands will return all items")]
	[Dangerous(true, 0f)]
	public bool AlwaysShowAllAvailableWants;

	private Dictionary<ulong, Want> _wantDictionnary = new Dictionary<ulong, Want>();

	public Dictionary<ulong, List<ulong>> WantsInChainQuests { get; set; } = new Dictionary<ulong, List<ulong>>();

	public override void Start()
	{
		RefreshDictionary();
		SetActions();
		WantsManager.Instance.AlwaysShowAllAvailableWants = AlwaysShowAllAvailableWants;
	}

	public override void UpdateWhenDirty()
	{
		RefreshDictionary();
		SetActions();
		WantsManager.Instance.AlwaysShowAllAvailableWants = AlwaysShowAllAvailableWants;
	}

	private void SetActions()
	{
		if (AllWants == null)
		{
			return;
		}
		Want[] allWants = AllWants;
		foreach (Want want in allWants)
		{
			want.ActionDuplicate = delegate
			{
				WantDuplicator.Duplicate(want);
				UIInspector[] array = Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
			};
			want.ActionInjectToSelectedCharacter = delegate
			{
				ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
				if (selectedCharacterGUID != 0L)
				{
					AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
					List<ulong> list = new List<ulong>();
					if (TranslationManager.Get("Want_" + want.DisplayName).Contains("{6}"))
					{
						foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
						{
							if (character2 != character && !character2.Data.IsDeadOrTakenAway && !character2.IsDummy && !character2.DoNotLoadVisual)
							{
								list.Add(character2.GUID);
							}
						}
					}
					WantsManager.Instance.AddWant(character, want.GUID, 0uL, (list.Count == 0) ? 0 : list[Random.Range(0, list.Count)], 0uL, 0uL, 0uL);
				}
			};
		}
	}

	private void RefreshDictionary()
	{
		if (AllWants == null)
		{
			return;
		}
		_wantDictionnary.Clear();
		Want[] allWants = AllWants;
		foreach (Want want in allWants)
		{
			if (!_wantDictionnary.ContainsKey(want.GUID))
			{
				_wantDictionnary.Add(want.GUID, want);
			}
		}
		if (AllChainQuestTags == null)
		{
			return;
		}
		WantsInChainQuests.Clear();
		ChainQuestTag[] allChainQuestTags = AllChainQuestTags;
		foreach (ChainQuestTag chainQuestTag in allChainQuestTags)
		{
			WantsInChainQuests.Add(chainQuestTag.GUID, new List<ulong>());
			allWants = AllWants;
			foreach (Want want2 in allWants)
			{
				if (want2.ChainQuestTag == chainQuestTag.GUID)
				{
					WantsInChainQuests[chainQuestTag.GUID].Add(want2.GUID);
				}
			}
		}
	}

	public Want GetWantByGUID(ulong guid)
	{
		if (!_wantDictionnary.ContainsKey(guid))
		{
			return null;
		}
		return _wantDictionnary[guid];
	}

	public ChainQuestTag GetChainQuestTagByGUID(ulong guid)
	{
		ChainQuestTag[] allChainQuestTags = AllChainQuestTags;
		foreach (ChainQuestTag chainQuestTag in allChainQuestTags)
		{
			if (chainQuestTag.GUID == guid)
			{
				return chainQuestTag;
			}
		}
		return null;
	}

	public int GetPersonalityExperienceForWant(ulong wantGUID)
	{
		Want wantByGUID = GetWantByGUID(wantGUID);
		if (wantByGUID == null)
		{
			return 0;
		}
		return GetPersonalityExperienceForWant(wantByGUID);
	}

	public int GetWantPersonalityTierByGUID(ulong personalityTierGUID)
	{
		WantPersonalityExperienceTier[] allWantPersonalityExperienceTiers = AllWantPersonalityExperienceTiers;
		foreach (WantPersonalityExperienceTier wantPersonalityExperienceTier in allWantPersonalityExperienceTiers)
		{
			if (wantPersonalityExperienceTier.GUID == personalityTierGUID)
			{
				return wantPersonalityExperienceTier.Experience;
			}
		}
		return 0;
	}

	public int GetPersonalityExperienceForWant(Want want)
	{
		ulong num = want.PersonalityExperienceTier;
		if (num == 0L)
		{
			num = DefaultPersonalityExperienceTier;
		}
		WantPersonalityExperienceTier[] allWantPersonalityExperienceTiers = AllWantPersonalityExperienceTiers;
		foreach (WantPersonalityExperienceTier wantPersonalityExperienceTier in allWantPersonalityExperienceTiers)
		{
			if (wantPersonalityExperienceTier.GUID == num)
			{
				return wantPersonalityExperienceTier.Experience;
			}
		}
		return DefaultPersonalityExperience;
	}
}
