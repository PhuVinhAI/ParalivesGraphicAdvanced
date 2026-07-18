using System;
using System.Collections;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public sealed class StoryCardManager
{
	private static readonly Lazy<StoryCardManager> lazy = new Lazy<StoryCardManager>(() => new StoryCardManager());

	public static StoryCardManager Instance => lazy.Value;

	private StoryCardManager()
	{
	}

	public void GiveStoryCard()
	{
		if (Settings.Get<StoryCards>().EnableStoryCards && HouseholdManager.Instance.HasCurrentHousehold && HouseholdManager.Instance.CurrentHousehold.Data.Characters.Count != 0)
		{
			if (HouseholdManager.Instance.CurrentHousehold.Data.StoryCards.Count == 0)
			{
				GenerateStoryCards();
			}
			HouseholdManager.Instance.CurrentHousehold.Data.StoryCardsReady = true;
			HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
			StorytellerManager.Instance.CurrentStoryteller.AudioWhenStoryCardReady.Play();
		}
	}

	private void GenerateCardsFromHand(StoryCardHand hand, List<AssetSavedGameStoryCardHandData> generatedHands, StoryCards storycardSettings)
	{
		StorytellerManager instance = StorytellerManager.Instance;
		List<(StoryCardHandPackOffering, int, int, int, int, List<(StoryCard, List<ulong>)>)> list = new List<(StoryCardHandPackOffering, int, int, int, int, List<(StoryCard, List<ulong>)>)>();
		StoryCardHandPackOffering[] packs = hand.Packs;
		foreach (StoryCardHandPackOffering storyCardHandPackOffering in packs)
		{
			if (storycardSettings.GetStoryCardPackByGUID(storyCardHandPackOffering.Pack) != null && !instance.IsPackBannedByTheCurrentStoryteller(storyCardHandPackOffering.Pack))
			{
				list.Add((storyCardHandPackOffering, (storyCardHandPackOffering.MaxPackInstanceCountInOneHand > 0) ? storyCardHandPackOffering.WeightToOfferPack : 0, (storyCardHandPackOffering.MaxCardCountFromThatPackInOneHand > 0) ? storyCardHandPackOffering.WeightToOfferDirectlyACardInsideThePack : 0, 0, 0, null));
			}
		}
		List<AssetSavedGameStoryCardHandDataElement> list2 = new List<AssetSavedGameStoryCardHandDataElement>();
		if (storycardSettings.ForceStoryCard != 0L)
		{
			StoryCard storyCardByGUID = storycardSettings.GetStoryCardByGUID(storycardSettings.ForceStoryCard);
			if (storyCardByGUID != null)
			{
				Logger<StoryCardManager>.GetLogger()?.LogMsg(storyCardByGUID.DisplayName + " is forced, adding", "GenerateCardsFromHand", 59, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\StoryCardManager.cs");
				List<ulong> list3 = new List<ulong>();
				foreach (ulong item2 in HouseholdManager.Instance.GetCharactersInCurrentHousehold())
				{
					if (MeetsGlobalRequirements(storyCardByGUID, item2, storycardSettings.GlobalRequirements))
					{
						list3.AddUnique(item2);
					}
				}
				list2.Add(new AssetSavedGameStoryCardHandDataElement
				{
					StoryCardGUID = storycardSettings.ForceStoryCard,
					CharactersAffected = list3
				});
			}
		}
		int num = 0;
		while (list2.Count < hand.NumberOfCardsOrPackOffered && num < 100)
		{
			int num2 = 0;
			foreach (var item3 in list)
			{
				num2 += item3.Item2 + item3.Item3;
			}
			if (num2 == 0)
			{
				break;
			}
			int num3 = UnityEngine.Random.Range(0, int.MaxValue) % num2;
			int num4 = 0;
			for (int j = 0; j < list.Count; j++)
			{
				(StoryCardHandPackOffering, int, int, int, int, List<(StoryCard, List<ulong>)>) value = list[j];
				if (value.Item2 > 0 && num3 >= num4 && num3 < num4 + value.Item2)
				{
					StoryCardPack storyCardPackByGUID = storycardSettings.GetStoryCardPackByGUID(value.Item1.Pack);
					if (storyCardPackByGUID != null)
					{
						List<(StoryCard, List<ulong>)> list4 = (List<(StoryCard, List<ulong>)>)((value.Item6 == null) ? ((IList)GetListOfCardsToBeOfferedInAPackOrderedByOrderRandomlyPickedByWeights(storyCardPackByGUID)) : ((IList)value.Item6));
						if (list4.Count > 0)
						{
							AssetSavedGameStoryCardHandDataElement assetSavedGameStoryCardHandDataElement = new AssetSavedGameStoryCardHandDataElement();
							assetSavedGameStoryCardHandDataElement.PackGUID = storyCardPackByGUID.GUID;
							list2.Add(assetSavedGameStoryCardHandDataElement);
							int num5 = Mathf.Min(storyCardPackByGUID.NumberOfCardsInPack, list4.Count);
							for (int k = 0; k < num5; k++)
							{
								(StoryCard, List<ulong>) tuple = list4[0];
								AssetSavedGameStoryCardHandDataElement assetSavedGameStoryCardHandDataElement2 = new AssetSavedGameStoryCardHandDataElement();
								assetSavedGameStoryCardHandDataElement2.StoryCardGUID = tuple.Item1.GUID;
								assetSavedGameStoryCardHandDataElement2.CharactersAffected = tuple.Item2;
								assetSavedGameStoryCardHandDataElement2.InPackGUID = assetSavedGameStoryCardHandDataElement.PackGUID;
								list2.Add(assetSavedGameStoryCardHandDataElement2);
								list4.RemoveAt(0);
							}
							value.Item4++;
							if (value.Item4 >= value.Item1.MaxPackInstanceCountInOneHand)
							{
								value.Item2 = 0;
							}
						}
						else
						{
							value.Item2 = 0;
						}
						value.Item6 = list4;
						list[j] = value;
						break;
					}
				}
				num4 += value.Item2;
				if (value.Item3 > 0 && num3 >= num4 && num3 < num4 + value.Item3)
				{
					StoryCardPack storyCardPackByGUID2 = storycardSettings.GetStoryCardPackByGUID(value.Item1.Pack);
					if (storyCardPackByGUID2 != null)
					{
						List<(StoryCard, List<ulong>)> list5 = (List<(StoryCard, List<ulong>)>)((value.Item6 == null) ? ((IList)GetListOfCardsToBeOfferedInAPackOrderedByOrderRandomlyPickedByWeights(storyCardPackByGUID2)) : ((IList)value.Item6));
						if (list5.Count > 0)
						{
							(StoryCard, List<ulong>) tuple2 = list5[0];
							AssetSavedGameStoryCardHandDataElement assetSavedGameStoryCardHandDataElement3 = new AssetSavedGameStoryCardHandDataElement();
							assetSavedGameStoryCardHandDataElement3.StoryCardGUID = tuple2.Item1.GUID;
							assetSavedGameStoryCardHandDataElement3.CharactersAffected = tuple2.Item2;
							list2.Add(assetSavedGameStoryCardHandDataElement3);
							list5.RemoveAt(0);
							value.Item5++;
							if (value.Item5 >= value.Item1.MaxCardCountFromThatPackInOneHand)
							{
								value.Item3 = 0;
							}
						}
						else
						{
							value.Item3 = 0;
						}
						value.Item6 = list5;
						list[j] = value;
						break;
					}
				}
				num4 += value.Item3;
			}
			num++;
		}
		if (list2.Count >= hand.NumberOfCardsOrPackOffered)
		{
			AssetSavedGameStoryCardHandData item = new AssetSavedGameStoryCardHandData
			{
				HandGUID = hand.GUID,
				ElementsInHand = list2.ToArray()
			};
			generatedHands.Add(item);
		}
	}

	private void GenerateStoryCards()
	{
		StoryCards storyCards = Settings.Get<StoryCards>();
		Storyteller currentStoryteller = StorytellerManager.Instance.CurrentStoryteller;
		List<AssetSavedGameStoryCardHandData> list = new List<AssetSavedGameStoryCardHandData>();
		HouseholdManager.Instance.CurrentHousehold.Data.StoryCards = list;
		if (SavedGameManager.Instance.CurrentSavedGame.Data.DayOfLastStoryCardGiven <= 0)
		{
			GenerateTutorialHand(storyCards, list);
			return;
		}
		UlongAndGuid[] storyCardHands = currentStoryteller.StoryCardHands;
		foreach (UlongAndGuid ulongAndGuid in storyCardHands)
		{
			StoryCardHand storyCardHandByGUID = storyCards.GetStoryCardHandByGUID(ulongAndGuid);
			if (storyCardHandByGUID.NumberOfCardsOrPackOffered > 0)
			{
				GenerateCardsFromHand(storyCardHandByGUID, list, storyCards);
			}
		}
		HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
	}

	private void GenerateTutorialHand(StoryCards storycardSettings, List<AssetSavedGameStoryCardHandData> generatedHands)
	{
		GenerateCardsFromHand(storycardSettings.GetStoryCardHandByGUID(storycardSettings.ForcedFirstStorycardHand), generatedHands, storycardSettings);
		if (generatedHands.Count == 0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < generatedHands[0].ElementsInHand.Length; i++)
		{
			if (generatedHands[0].ElementsInHand[i].IsAPack)
			{
				num = i;
			}
		}
		if (num != -1 && num != 1)
		{
			AssetSavedGameStoryCardHandDataElement assetSavedGameStoryCardHandDataElement = generatedHands[0].ElementsInHand[1];
			generatedHands[0].ElementsInHand[1] = generatedHands[0].ElementsInHand[num];
			generatedHands[0].ElementsInHand[num] = assetSavedGameStoryCardHandDataElement;
		}
	}

	private bool MeetsGlobalRequirements(StoryCard card, ulong character, ulong globalRequirement)
	{
		if (!card.IgnoreGlobalRequirements && globalRequirement != 0L)
		{
			return CharacterManager.Instance.CharacterHasCharacterRequirement(character, globalRequirement);
		}
		return true;
	}

	private List<ulong> GetPotentialCharactersFromRequirements(StoryCard card, List<ulong> householdCharacters, ContextData contextData, ulong globalRequirement)
	{
		List<ulong> list = new List<ulong>();
		if (card.Requirements == null || card.Requirements.Length == 0)
		{
			Logger<StoryCardManager>.GetLogger()?.LogMsg(card.DisplayName + " has no requirements, checking global requirements", "GetPotentialCharactersFromRequirements", 249, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\StoryCardManager.cs");
			foreach (ulong householdCharacter in householdCharacters)
			{
				if (MeetsGlobalRequirements(card, householdCharacter, globalRequirement))
				{
					Logger<StoryCardManager>.GetLogger()?.LogMsg(CharacterManager.Instance.GetCharacterByGUID(householdCharacter).Data.FullName + " meets global requirements", "GetPotentialCharactersFromRequirements", 254, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\StoryCardManager.cs");
					list.AddUnique(householdCharacter);
				}
			}
		}
		else
		{
			foreach (ulong householdCharacter2 in householdCharacters)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(householdCharacter2);
				if (!MeetsGlobalRequirements(card, householdCharacter2, globalRequirement))
				{
					Logger<StoryCardManager>.GetLogger()?.LogMsg(characterByGUID.Data.FullName + " does not meet global requirements", "GetPotentialCharactersFromRequirements", 266, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\StoryCardManager.cs");
					continue;
				}
				contextData.CharacterGUID = householdCharacter2;
				int num = 0;
				ContextRequirement[] requirements = card.Requirements;
				foreach (ContextRequirement contextRequirement in requirements)
				{
					(bool, List<ulong>, bool) tuple = ContextEvaluationManager.Instance.EvaluateCharacters(contextRequirement, contextData);
					if (tuple.Item1)
					{
						if (tuple.Item2.Count > 0)
						{
							list.AddRangeUnique(tuple.Item2);
						}
						else
						{
							list.AddUnique(householdCharacter2);
						}
						num++;
						continue;
					}
					Logger<StoryCardManager>.GetLogger()?.LogMsg(characterByGUID.Data.FullName + " does not meet requirement #" + num + ":" + contextRequirement.Type, "GetPotentialCharactersFromRequirements", 284, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\StoryCardManager.cs");
					if (tuple.Item2.Count > 0)
					{
						foreach (ulong item in tuple.Item2)
						{
							list.Remove(item);
						}
					}
					else
					{
						list.Remove(householdCharacter2);
					}
					break;
				}
			}
		}
		return list;
	}

	public List<(StoryCard card, List<ulong> characters)> GetListOfCardsToBeOfferedInAPackOrderedByOrderRandomlyPickedByWeights(StoryCardPack pack)
	{
		StoryCards storyCards = Settings.Get<StoryCards>();
		List<(StoryCard, List<ulong>)> list = new List<(StoryCard, List<ulong>)>();
		List<ulong> charactersInCurrentHousehold = HouseholdManager.Instance.GetCharactersInCurrentHousehold();
		ContextData contextData = default(ContextData);
		List<(StoryCard, List<ulong>)> list2 = new List<(StoryCard, List<ulong>)>();
		StoryCard[] allStoryCards = storyCards.AllStoryCards;
		foreach (StoryCard storyCard in allStoryCards)
		{
			Logger<StoryCardManager>.GetLogger()?.LogMsg("Checking " + storyCard.DisplayName, "GetListOfCardsToBeOfferedInAPackOrderedByOrderRandomlyPickedByWeights", 313, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\StoryCardManager.cs");
			if (storyCard.Pack != pack.GUID)
			{
				Logger<StoryCardManager>.GetLogger()?.LogMsg("Wrong pack, skipping", "GetListOfCardsToBeOfferedInAPackOrderedByOrderRandomlyPickedByWeights", 316, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\StoryCardManager.cs");
				continue;
			}
			StoryCardRarity storyCardRarityByGUID = storyCards.GetStoryCardRarityByGUID(storyCard.Rarity);
			if (storyCardRarityByGUID == null || (storyCard.CardType == StoryCardTargetType.AllHouseholdCharacters && charactersInCurrentHousehold.Count <= 1))
			{
				continue;
			}
			List<ulong> list3 = new List<ulong>();
			if (storyCard.CardType == StoryCardTargetType.RandomHouseholdCharacterThatMeetsRequirements || storyCard.CardType == StoryCardTargetType.AllHouseholdCharactersThatMeetRequirements)
			{
				List<ulong> potentialCharactersFromRequirements = GetPotentialCharactersFromRequirements(storyCard, charactersInCurrentHousehold, contextData, storyCards.GlobalRequirements);
				if (potentialCharactersFromRequirements.Count == 0)
				{
					continue;
				}
				if (storyCard.CardType == StoryCardTargetType.RandomHouseholdCharacterThatMeetsRequirements)
				{
					list3.Add(potentialCharactersFromRequirements[UnityEngine.Random.Range(0, potentialCharactersFromRequirements.Count)]);
				}
				else
				{
					list3.AddRange(potentialCharactersFromRequirements);
				}
			}
			else if (storyCard.CardType == StoryCardTargetType.AllHouseholdCharacters)
			{
				foreach (ulong item in charactersInCurrentHousehold)
				{
					if (MeetsGlobalRequirements(storyCard, item, storyCards.GlobalRequirements))
					{
						list3.AddUnique(item);
					}
				}
			}
			else if (storyCard.CardType == StoryCardTargetType.RandomHouseholdCharacterThatMeetsRequirementsAndRelationThatMeetsRequirement)
			{
				List<ulong> potentialCharactersFromRequirements2 = GetPotentialCharactersFromRequirements(storyCard, charactersInCurrentHousehold, contextData, storyCards.GlobalRequirements);
				if (potentialCharactersFromRequirements2.Count == 0)
				{
					continue;
				}
				List<(ulong, ulong)> list4 = new List<(ulong, ulong)>();
				foreach (ulong item2 in potentialCharactersFromRequirements2)
				{
					AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item2);
					Logger<StoryCardManager>.GetLogger()?.LogMsg("Checking " + storyCard.DisplayName + " for " + characterByGUID.Data.FullName, "GetListOfCardsToBeOfferedInAPackOrderedByOrderRandomlyPickedByWeights", 355, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\StoryCardManager.cs");
					contextData.CharacterGUID = item2;
					foreach (AssetCharacterRelationshipData relationship in characterByGUID.Data.Relationships)
					{
						ulong with = relationship.With;
						AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(with);
						if (characterByGUID2 == null)
						{
							continue;
						}
						contextData.OtherCharacterGUID = with;
						if (!MeetsGlobalRequirements(storyCard, with, storyCards.GlobalRequirements))
						{
							Logger<StoryCardManager>.GetLogger()?.LogMsg("Relation " + characterByGUID2.Data.FullName + " does not meet global requirements", "GetListOfCardsToBeOfferedInAPackOrderedByOrderRandomlyPickedByWeights", 369, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\StoryCardManager.cs");
							continue;
						}
						bool flag = true;
						if (storyCard.RelationRequirements != null && storyCard.RelationRequirements.Length != 0)
						{
							int num = 0;
							ContextRequirement[] relationRequirements = storyCard.RelationRequirements;
							foreach (ContextRequirement contextRequirement in relationRequirements)
							{
								if (!ContextEvaluationManager.Instance.Evaluate(contextRequirement, contextData))
								{
									Logger<StoryCardManager>.GetLogger()?.LogMsg("Relation " + characterByGUID2.Data.FullName + " does not meet requirement #" + num + ":" + contextRequirement.Type, "GetListOfCardsToBeOfferedInAPackOrderedByOrderRandomlyPickedByWeights", 381, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\StoryCardManager.cs");
									flag = false;
									break;
								}
								num++;
							}
						}
						if (flag)
						{
							list4.Add((item2, with));
						}
					}
				}
				if (list4.Count == 0)
				{
					continue;
				}
				(ulong, ulong) tuple = list4[UnityEngine.Random.Range(0, list4.Count)];
				list3.Add(tuple.Item1);
				list3.Add(tuple.Item2);
			}
			else
			{
				bool flag2 = true;
				if (storyCard.Requirements != null && storyCard.Requirements.Length != 0)
				{
					ContextRequirement[] relationRequirements = storyCard.Requirements;
					foreach (ContextRequirement requirement in relationRequirements)
					{
						if (!ContextEvaluationManager.Instance.Evaluate(requirement, contextData))
						{
							flag2 = false;
							break;
						}
					}
				}
				if (!flag2)
				{
					continue;
				}
			}
			for (int k = 0; k < storyCardRarityByGUID.Weight; k++)
			{
				list2.Add((storyCard, list3));
			}
		}
		while (list2.Count > 0)
		{
			(StoryCard card, List<ulong> characters) randomCard = list2[UnityEngine.Random.Range(0, list2.Count)];
			list.Add(randomCard);
			list2.RemoveAll(delegate((StoryCard card, List<ulong> characters) listItem)
			{
				var (storyCard2, list5) = listItem;
				var (storyCard3, list6) = randomCard;
				return storyCard2 == storyCard3 && list5 == list6;
			});
		}
		return list;
	}

	public OutcomeResults ProcessCardOutcomes(AssetSavedGameStoryCardHandDataElement cardSaveData)
	{
		OutcomeResults outcomeResults = new OutcomeResults();
		StoryCard storyCardByGUID = Settings.Get<StoryCards>().GetStoryCardByGUID(cardSaveData.StoryCardGUID);
		if (storyCardByGUID == null || storyCardByGUID.Outcomes == null)
		{
			return outcomeResults;
		}
		OutcomeData data = new OutcomeData
		{
			StoryCardGUID = cardSaveData.StoryCardGUID
		};
		Outcome[] outcomes = storyCardByGUID.Outcomes;
		foreach (Outcome outcome in outcomes)
		{
			if (storyCardByGUID.CardType == StoryCardTargetType.NoSpecificCharacter)
			{
				OutcomeResult item = OutcomeManager.Instance.ProcessOutcome(outcome, data, returnResults: true);
				outcomeResults.Outcomes.Add(item);
				continue;
			}
			if (storyCardByGUID.CardType == StoryCardTargetType.RandomHouseholdCharacterThatMeetsRequirementsAndRelationThatMeetsRequirement)
			{
				OutcomeResult item2 = OutcomeManager.Instance.ProcessOutcome(outcome, new OutcomeData
				{
					CharacterGUID = cardSaveData.CharactersAffected[0],
					OtherCharacterGUID = cardSaveData.CharactersAffected[1],
					StoryCardGUID = cardSaveData.StoryCardGUID
				}, returnResults: true);
				outcomeResults.Outcomes.Add(item2);
				continue;
			}
			foreach (ulong item4 in cardSaveData.CharactersAffected)
			{
				OutcomeResult item3 = OutcomeManager.Instance.ProcessOutcome(outcome, new OutcomeData
				{
					CharacterGUID = item4,
					StoryCardGUID = cardSaveData.StoryCardGUID
				}, returnResults: true);
				outcomeResults.Outcomes.Add(item3);
			}
		}
		return outcomeResults;
	}

	public List<AssetSavedGameStoryCardHandDataElement> GetCardsInPack(AssetSavedGameStoryCardHandDataElement[] currentHand, ulong packGUID)
	{
		List<AssetSavedGameStoryCardHandDataElement> list = new List<AssetSavedGameStoryCardHandDataElement>();
		foreach (AssetSavedGameStoryCardHandDataElement assetSavedGameStoryCardHandDataElement in currentHand)
		{
			if (assetSavedGameStoryCardHandDataElement.InPackGUID == packGUID)
			{
				list.Add(assetSavedGameStoryCardHandDataElement);
			}
		}
		return list;
	}
}
