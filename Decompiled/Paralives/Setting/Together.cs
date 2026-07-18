using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Together : SettingBase
{
	[GenerateDuplicationAPI("")]
	public TogetherCard[] AllTogetherCards;

	[Header("Categories")]
	[IgnoreGenerateSettingAPI]
	public TogetherCardCategory[] AllCategories;

	[SettingItemReference(typeof(Together), "AllCategories", true)]
	[IgnoreGenerateSettingAPI]
	public ulong DefaultCategory;

	[Header("Referenced outcomes and requirements")]
	public TogetherCardReferencedRequirement[] AllReferencedRequirements;

	[GenerateDuplicationAPI("")]
	public TogetherCardReferencedOutcome[] AllReferencedOutcomes;

	[Tooltip("Global outcomes are processed once per card pick and not once per character")]
	[IgnoreGenerateSettingAPI]
	public TogetherCardReferencedOutcome[] AllGlobalOutcomes;

	[Header("Settings")]
	[Minutes(false)]
	[IgnoreGenerateSettingAPI]
	public float TimeToFillTheTogetherBar = 60f;

	[Tooltip("If the group contains a stranger, it'll take this time for the bar to fill instead")]
	[IgnoreGenerateSettingAPI]
	public ContextRequirement StrangerRequirement;

	[Minutes(false)]
	[IgnoreGenerateSettingAPI]
	public float TimeToFillTheTogetherBarWithStranger = 1f;

	[Minutes(false)]
	[IgnoreGenerateSettingAPI]
	public float CooldownBeforeCardCanBeUsedAgain = 180f;

	[Minutes(true)]
	[IgnoreGenerateSettingAPI]
	public float NPCInitiativesCooldown = 2880f;

	[IgnoreGenerateSettingAPI]
	public TogetherCardHandSize[] AllHandSizes;

	[IgnoreGenerateSettingAPI]
	public int DefaultHandSize = 1;

	[IgnoreGenerateSettingAPI]
	public int DefaultStorytellerHandSize = 2;

	[IgnoreGenerateSettingAPI]
	public TogetherCardWeights[] AllCardWeights;

	[IgnoreGenerateSettingAPI]
	public int DefaultCardWeight = 1;

	[IgnoreGenerateSettingAPI]
	public float DefaultNPCInitiativeOdds = 1f;

	[IgnoreGenerateSettingAPI]
	public int TopCardsToConsider = 5;

	[Header("Outcome Animation")]
	[IgnoreGenerateSettingAPI]
	public int CharactersForOutcomeLerpMin = 2;

	[IgnoreGenerateSettingAPI]
	public int CharactersForOutcomeLerpMax = 8;

	[IgnoreGenerateSettingAPI]
	public float DelayBetweenOutcomesAppearingMin = 0.15f;

	[IgnoreGenerateSettingAPI]
	public float DelayBetweenOutcomesAppearingMax = 0.2f;

	[IgnoreGenerateSettingAPI]
	public float HideTogetherCardsMenuAfterSecondsMin = 2f;

	[IgnoreGenerateSettingAPI]
	public float HideTogetherCardsMenuAfterSecondsMax = 5f;

	[Header("Conversations")]
	public ConversationTag[] ConversationTags;

	[SettingItemReference(typeof(Together), "ConversationTags", true)]
	public ulong DefaultConversationTag;

	public int ConversationTalkerAndListenerChangeDelayMin = 10;

	public int ConversationTalkerAndListenerChangeDelayMax = 20;

	[Header("Visual")]
	[IgnoreGenerateSettingAPI]
	public Vector2 RandomCardAngleRange;

	[Header("Debug")]
	[Tooltip("If a card is set here, it will always happen in all hands and be able to target anyone")]
	[SettingItemReference(typeof(Together), "AllTogetherCards", true)]
	[Dangerous(true, 0f)]
	public ulong ForcedDebugCard;

	[VisibilityBasedOnUndefinedUlongField("ForcedDebugCard", false)]
	public bool ForcedDebugCardAlwaysSucceeds;

	[VisibilityBasedOnUndefinedUlongField("ForcedDebugCard", false)]
	public bool ForcedDebugCardAlwaysFail;

	[Tooltip("If checked, all cards available for a character will be shown in their hands, you can right click on cards to hide them")]
	[Dangerous(true, 0f)]
	public bool ShowAllAvailableCards;

	[Tooltip("If checked, the together bar fills up instantly")]
	[Dangerous(true, 0f)]
	public bool TogetherCardsInstant;

	public override void Start()
	{
		SetCallbacksAndIndentation();
		RefreshReferences();
	}

	public override void UpdateWhenDirty()
	{
		SetCallbacksAndIndentation();
		RefreshReferences();
	}

	private void RefreshReferences()
	{
		if (AllTogetherCards != null)
		{
			TogetherCard[] allTogetherCards = AllTogetherCards;
			foreach (TogetherCard togetherCard in allTogetherCards)
			{
				if (togetherCard.OutcomesLogic != null)
				{
					SetupReferences(togetherCard.OutcomesLogic);
				}
			}
		}
		TogetherCardReferencedOutcome[] allReferencedOutcomes;
		if (AllReferencedOutcomes != null)
		{
			allReferencedOutcomes = AllReferencedOutcomes;
			foreach (TogetherCardReferencedOutcome togetherCardReferencedOutcome in allReferencedOutcomes)
			{
				if (togetherCardReferencedOutcome.OutcomesLogic != null)
				{
					SetupReferences(togetherCardReferencedOutcome.OutcomesLogic);
				}
			}
		}
		if (AllGlobalOutcomes == null)
		{
			return;
		}
		allReferencedOutcomes = AllGlobalOutcomes;
		foreach (TogetherCardReferencedOutcome togetherCardReferencedOutcome2 in allReferencedOutcomes)
		{
			if (togetherCardReferencedOutcome2.OutcomesLogic != null)
			{
				SetupReferences(togetherCardReferencedOutcome2.OutcomesLogic);
			}
		}
		static void SetupReferences(BrainLogicLine[] lines)
		{
			foreach (BrainLogicLine brainLogicLine in lines)
			{
				if (brainLogicLine.Outcome != null)
				{
					brainLogicLine.Outcome.Processor = OutcomeManager.Instance.GetProcessor(brainLogicLine.Outcome);
				}
				if (brainLogicLine.ContextRequirement != null)
				{
					ContextRequirement[] contextRequirement = brainLogicLine.ContextRequirement;
					foreach (ContextRequirement contextRequirement2 in contextRequirement)
					{
						contextRequirement2.Evaluator = ContextEvaluationManager.Instance.GetEvaluator(contextRequirement2);
					}
				}
			}
		}
	}

	private void SetCallbacksAndIndentation()
	{
		if (AllTogetherCards != null)
		{
			TogetherCard[] allTogetherCards = AllTogetherCards;
			foreach (TogetherCard card in allTogetherCards)
			{
				card.ActionDuplicate = delegate
				{
					TogetherCardDuplicator.Duplicate(card);
					UIInspector[] array = Object.FindObjectsOfType<UIInspector>();
					for (int j = 0; j < array.Length; j++)
					{
						array[j].SetLayoutDirty();
					}
				};
				BrainLogicManager.Instance.IndentLines(card.OutcomesLogic);
			}
		}
		if (AllReferencedOutcomes != null)
		{
			TogetherCardReferencedOutcome[] allReferencedOutcomes = AllReferencedOutcomes;
			foreach (TogetherCardReferencedOutcome referencedOutcome in allReferencedOutcomes)
			{
				referencedOutcome.ActionDuplicate = delegate
				{
					TogetherCard2ReferencedOutcomeDuplicator.Duplicate(referencedOutcome);
					UIInspector[] array = Object.FindObjectsOfType<UIInspector>();
					for (int j = 0; j < array.Length; j++)
					{
						array[j].SetLayoutDirty();
					}
				};
				BrainLogicManager.Instance.IndentLines(referencedOutcome.OutcomesLogic);
			}
		}
		if (AllGlobalOutcomes != null)
		{
			TogetherCardReferencedOutcome[] allReferencedOutcomes = AllGlobalOutcomes;
			foreach (TogetherCardReferencedOutcome togetherCardReferencedOutcome in allReferencedOutcomes)
			{
				BrainLogicManager.Instance.IndentLines(togetherCardReferencedOutcome.OutcomesLogic);
			}
		}
	}

	public TogetherCard GetCardByGUID(ulong guid)
	{
		TogetherCard[] allTogetherCards = AllTogetherCards;
		foreach (TogetherCard togetherCard in allTogetherCards)
		{
			if (togetherCard.GUID == guid)
			{
				return togetherCard;
			}
		}
		return null;
	}

	public TogetherCardCategory GetCategoryByGUID(ulong guid)
	{
		TogetherCardCategory[] allCategories = AllCategories;
		foreach (TogetherCardCategory togetherCardCategory in allCategories)
		{
			if (togetherCardCategory.GUID == guid)
			{
				return togetherCardCategory;
			}
		}
		allCategories = AllCategories;
		foreach (TogetherCardCategory togetherCardCategory2 in allCategories)
		{
			if (togetherCardCategory2.GUID == DefaultCategory)
			{
				return togetherCardCategory2;
			}
		}
		return null;
	}

	public float GetNPCInitiativeOddsByGUID(ulong guid)
	{
		TogetherCardWeights[] allCardWeights = AllCardWeights;
		foreach (TogetherCardWeights togetherCardWeights in allCardWeights)
		{
			if (togetherCardWeights.GUID == guid)
			{
				return togetherCardWeights.NPCInitiativeOdds;
			}
		}
		return DefaultNPCInitiativeOdds;
	}

	public float GetWeightByGUID(ulong guid)
	{
		TogetherCardWeights[] allCardWeights = AllCardWeights;
		foreach (TogetherCardWeights togetherCardWeights in allCardWeights)
		{
			if (togetherCardWeights.GUID == guid)
			{
				return togetherCardWeights.Weight;
			}
		}
		return DefaultCardWeight;
	}

	public TogetherCardReferencedOutcome GetReferencedOutcomeByGUID(ulong guid)
	{
		TogetherCardReferencedOutcome[] allReferencedOutcomes = AllReferencedOutcomes;
		foreach (TogetherCardReferencedOutcome togetherCardReferencedOutcome in allReferencedOutcomes)
		{
			if (togetherCardReferencedOutcome.GUID == guid)
			{
				return togetherCardReferencedOutcome;
			}
		}
		return null;
	}

	public TogetherCardReferencedRequirement GetReferencedRequirementByGUID(ulong guid)
	{
		TogetherCardReferencedRequirement[] allReferencedRequirements = AllReferencedRequirements;
		foreach (TogetherCardReferencedRequirement togetherCardReferencedRequirement in allReferencedRequirements)
		{
			if (togetherCardReferencedRequirement.GUID == guid)
			{
				return togetherCardReferencedRequirement;
			}
		}
		return null;
	}

	public List<TogetherCard> GetVariantsForCard(ulong cardGUID)
	{
		List<TogetherCard> list = new List<TogetherCard>();
		list.Add(GetCardByGUID(cardGUID));
		TogetherCard[] allTogetherCards = AllTogetherCards;
		foreach (TogetherCard togetherCard in allTogetherCards)
		{
			if (togetherCard.CardType == TogetherCardType.Variant && togetherCard.VariantOfCard == cardGUID)
			{
				list.Add(togetherCard);
			}
		}
		return list;
	}

	public ConversationTag GetConversationTagByGUID(ulong guid)
	{
		ConversationTag[] conversationTags = ConversationTags;
		foreach (ConversationTag conversationTag in conversationTags)
		{
			if (conversationTag.GUID == guid)
			{
				return conversationTag;
			}
		}
		return null;
	}
}
