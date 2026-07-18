using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public sealed class TogetherManager
{
	private static readonly Lazy<TogetherManager> _lazy = new Lazy<TogetherManager>(() => new TogetherManager());

	public int TogetherCardSeed;

	public static TogetherManager Instance => _lazy.Value;

	private TogetherManager()
	{
	}

	public (bool, ulong, TogetherCardChoice) PickNPCInitiative(SocialGroup group)
	{
		Together together = Settings.Get<Together>();
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		List<(ulong, TogetherCardChoice)> list = new List<(ulong, TogetherCardChoice)>();
		if (ParaTime.TotalMinutes <= SavedGameManager.Instance.CurrentSavedGame.Data.NPCInitiativeCooldown)
		{
			return (false, 0uL, default(TogetherCardChoice));
		}
		foreach (ulong item in group.CharactersInGroup)
		{
			if (characters.Contains(item))
			{
				continue;
			}
			AssetManager.Instance.GetCharacter(item);
			ContextData data = new ContextData
			{
				CharacterGUID = item,
				SocialGroupGUID = group.GUID
			};
			TogetherCard[] allTogetherCards = together.AllTogetherCards;
			foreach (TogetherCard togetherCard in allTogetherCards)
			{
				if (togetherCard.CardType != TogetherCardType.NPCInitiative || togetherCard.DisplayName.Contains("******"))
				{
					continue;
				}
				bool flag = true;
				List<ulong> list2 = new List<ulong>();
				if (togetherCard.ReferencedRequirements != null)
				{
					UlongAndGuid[] referencedRequirements = togetherCard.ReferencedRequirements;
					foreach (UlongAndGuid ulongAndGuid in referencedRequirements)
					{
						TogetherCardReferencedRequirement referencedRequirementByGUID = together.GetReferencedRequirementByGUID(ulongAndGuid);
						if (referencedRequirementByGUID.Requirements == null || referencedRequirementByGUID.Requirements.Length == 0)
						{
							continue;
						}
						ContextRequirement[] requirements = referencedRequirementByGUID.Requirements;
						foreach (ContextRequirement requirement in requirements)
						{
							(bool, List<ulong>, bool) tuple = ContextEvaluationManager.Instance.EvaluateCharacters(requirement, data);
							if (!tuple.Item1)
							{
								flag = false;
								break;
							}
							list2.AddRange(tuple.Item2);
						}
						if (!flag)
						{
							break;
						}
					}
				}
				if (flag && togetherCard.RequirementsForPickingThisCard != null)
				{
					bool flag2 = list2.Count > 0;
					ContextRequirement[] requirements = togetherCard.RequirementsForPickingThisCard;
					foreach (ContextRequirement requirement2 in requirements)
					{
						(bool, List<ulong>, bool) tuple2 = ContextEvaluationManager.Instance.EvaluateCharacters(requirement2, data);
						if (!tuple2.Item1)
						{
							flag = false;
							break;
						}
						if (flag2)
						{
							for (int num = list2.Count - 1; num >= 0; num--)
							{
								if (!tuple2.Item2.Contains(list2[num]))
								{
									list2.RemoveAt(num);
								}
							}
						}
						else
						{
							list2.AddRange(tuple2.Item2);
						}
					}
				}
				if (!flag)
				{
					continue;
				}
				float nPCInitiativeOddsByGUID = together.GetNPCInitiativeOddsByGUID(togetherCard.CardWeight);
				if (!((float)UnityEngine.Random.Range(0, 100) < nPCInitiativeOddsByGUID) && !togetherCard.ForceAppearing)
				{
					continue;
				}
				ulong requestGUID = 0uL;
				if (togetherCard.InjectRequestIntoCard)
				{
					requestGUID = GoalsManager.Instance.GetRequestFromCharacter(item);
				}
				if (togetherCard.TargetsAnotherCharacter)
				{
					for (int l = 0; l < list2.Count; l++)
					{
						list.Add((item, new TogetherCardChoice
						{
							CardGUID = togetherCard.GUID,
							Characters = new List<ulong> { list2[l] },
							RequestGUID = requestGUID
						}));
					}
				}
				else
				{
					list.Add((item, new TogetherCardChoice
					{
						CardGUID = togetherCard.GUID,
						Characters = group.CharactersInGroup,
						RequestGUID = requestGUID
					}));
				}
			}
		}
		if (list.Count > 0)
		{
			(ulong, TogetherCardChoice) tuple3 = list[UnityEngine.Random.Range(0, list.Count)];
			return (true, tuple3.Item1, tuple3.Item2);
		}
		return (false, 0uL, default(TogetherCardChoice));
	}

	public Dictionary<ulong, List<TogetherCardChoice>> PickNPCInitiativeReplies(SocialGroup group)
	{
		Together together = Settings.Get<Together>();
		Dictionary<ulong, List<TogetherCardChoice>> dictionary = new Dictionary<ulong, List<TogetherCardChoice>>();
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		TogetherCard cardByGUID = together.GetCardByGUID(group.NPCInitiative.initiative.CardGUID);
		List<ulong> characters2 = group.NPCInitiative.initiative.Characters;
		foreach (ulong item in group.CharactersInGroup)
		{
			if (!characters.Contains(item))
			{
				continue;
			}
			dictionary.Add(item, new List<TogetherCardChoice>());
			if (characters2.Count > 0 && !characters2.Contains(item))
			{
				continue;
			}
			AssetManager.Instance.GetCharacter(item);
			ContextData data = new ContextData
			{
				CharacterGUID = item,
				SocialGroupGUID = group.GUID
			};
			UlongAndGuid[] replies = cardByGUID.Replies;
			foreach (UlongAndGuid ulongAndGuid in replies)
			{
				TogetherCard cardByGUID2 = together.GetCardByGUID(ulongAndGuid);
				if (cardByGUID2.CardType != TogetherCardType.NPCInitiativeReply)
				{
					continue;
				}
				bool flag = true;
				if (cardByGUID2.ReferencedRequirements != null)
				{
					UlongAndGuid[] referencedRequirements = cardByGUID2.ReferencedRequirements;
					foreach (UlongAndGuid ulongAndGuid2 in referencedRequirements)
					{
						TogetherCardReferencedRequirement referencedRequirementByGUID = together.GetReferencedRequirementByGUID(ulongAndGuid2);
						if (referencedRequirementByGUID.Requirements == null || referencedRequirementByGUID.Requirements.Length == 0)
						{
							continue;
						}
						ContextRequirement[] requirements = referencedRequirementByGUID.Requirements;
						foreach (ContextRequirement requirement in requirements)
						{
							if (!ContextEvaluationManager.Instance.EvaluateCharacters(requirement, data).evaluatesTrue)
							{
								flag = false;
								break;
							}
						}
						if (!flag)
						{
							break;
						}
					}
				}
				if (flag && cardByGUID2.RequirementsForPickingThisCard != null)
				{
					ContextRequirement[] requirements = cardByGUID2.RequirementsForPickingThisCard;
					foreach (ContextRequirement requirement2 in requirements)
					{
						if (!ContextEvaluationManager.Instance.EvaluateCharacters(requirement2, data).evaluatesTrue)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					dictionary[item].Add(new TogetherCardChoice
					{
						CardGUID = cardByGUID2.GUID
					});
				}
			}
		}
		return dictionary;
	}

	public Dictionary<ulong, List<TogetherCardChoice>> PickCharacterCards(SocialGroup group)
	{
		Together setting = Settings.Get<Together>();
		Dictionary<ulong, List<TogetherCardChoice>> dictionary = new Dictionary<ulong, List<TogetherCardChoice>>();
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		if (group.NPCInitiative.hasInitiative)
		{
			return PickNPCInitiativeReplies(group);
		}
		int num = 0;
		foreach (ulong item3 in group.CharactersInGroup)
		{
			if (characters.Contains(item3))
			{
				num++;
			}
		}
		float cooldownBeforeCardCanBeUsedAgain = setting.CooldownBeforeCardCanBeUsedAgain;
		int handSizeByNumberOfCharacters = GetHandSizeByNumberOfCharacters(num);
		Dictionary<ulong, List<(ulong, float, List<ulong>, ulong, ulong)>> dictionary2 = new Dictionary<ulong, List<(ulong, float, List<ulong>, ulong, ulong)>>();
		List<ulong> list = new List<ulong>();
		foreach (ulong item4 in group.CharactersInGroup)
		{
			if (!characters.Contains(item4))
			{
				continue;
			}
			AssetCharacter character = AssetManager.Instance.GetCharacter(item4);
			for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
				if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && !assetCharacterMemoryLogSaveData.WasCancelled)
				{
					TogetherCard cardByGUID = setting.GetCardByGUID(assetCharacterMemoryLogSaveData.Data.TogetherCardGUID);
					if (cardByGUID != null)
					{
						float num3 = cooldownBeforeCardCanBeUsedAgain;
						if (cardByGUID.OverridesCooldown)
						{
							num3 = cardByGUID.OverridenCooldown;
						}
						if (assetCharacterMemoryLogSaveData.StartTime >= ParaTime.TotalMinutes - num3)
						{
							list.Add(assetCharacterMemoryLogSaveData.Data.TogetherCardGUID);
						}
					}
				}
			}
		}
		foreach (ulong item5 in group.CharactersInGroup)
		{
			if (!characters.Contains(item5))
			{
				continue;
			}
			Logger<TogetherManager>.GetLogger()?.LogCharacter(item5, "Picking together cards", "PickCharacterCards", 242, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\TogetherManager.cs");
			dictionary2.Add(item5, new List<(ulong, float, List<ulong>, ulong, ulong)>());
			dictionary.Add(item5, new List<TogetherCardChoice>());
			if (setting.ForcedDebugCard != 0L && setting.GetCardByGUID(setting.ForcedDebugCard).CardType == TogetherCardType.Character)
			{
				dictionary[item5].Add(new TogetherCardChoice
				{
					CardGUID = setting.ForcedDebugCard
				});
			}
			AssetCharacter character2 = AssetManager.Instance.GetCharacter(item5);
			ContextData data = new ContextData
			{
				CharacterGUID = item5,
				SocialGroupGUID = group.GUID
			};
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character2);
			TogetherCard[] allTogetherCards = setting.AllTogetherCards;
			foreach (TogetherCard togetherCard in allTogetherCards)
			{
				Logger<TogetherManager>.GetLogger()?.LogCharacter(item5, "Checking card " + togetherCard.DisplayName, "PickCharacterCards", 254, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\TogetherManager.cs");
				if (togetherCard.CardType != TogetherCardType.Character || list.Contains(togetherCard.GUID) || togetherCard.DisplayName.Contains("******"))
				{
					Logger<TogetherManager>.GetLogger()?.LogCharacter(item5, togetherCard.DisplayName + " used recently or is not valid", "PickCharacterCards", 257, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\TogetherManager.cs");
					continue;
				}
				if (currentLifeStageOfCharacter.CanOnlyUseCardsReferencingThisLifestage && togetherCard.CanBeUsedByLifestage != currentLifeStageOfCharacter.GUID)
				{
					Logger<TogetherManager>.GetLogger()?.LogCharacter(item5, togetherCard.DisplayName + " cannot be used by lifestage", "PickCharacterCards", 263, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\TogetherManager.cs");
					continue;
				}
				if (!currentLifeStageOfCharacter.CanOnlyUseCardsReferencingThisLifestage && togetherCard.CanBeUsedByLifestage != currentLifeStageOfCharacter.GUID && togetherCard.CanBeUsedByLifestage != 0L)
				{
					Logger<TogetherManager>.GetLogger()?.LogCharacter(item5, togetherCard.DisplayName + " cannot be used by lifestage", "PickCharacterCards", 269, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\TogetherManager.cs");
					continue;
				}
				bool flag = true;
				List<ulong> list2 = new List<ulong>();
				ulong num4 = 0uL;
				ulong num5 = 0uL;
				if (togetherCard.ReferencedRequirements != null)
				{
					UlongAndGuid[] referencedRequirements = togetherCard.ReferencedRequirements;
					foreach (UlongAndGuid ulongAndGuid in referencedRequirements)
					{
						TogetherCardReferencedRequirement referencedRequirementByGUID = setting.GetReferencedRequirementByGUID(ulongAndGuid);
						if (referencedRequirementByGUID.Requirements == null || referencedRequirementByGUID.Requirements.Length == 0)
						{
							continue;
						}
						Logger<TogetherManager>.GetLogger()?.LogCharacter(item5, "Checking referenced requirement " + referencedRequirementByGUID.DisplayName, "PickCharacterCards", 285, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\TogetherManager.cs");
						ContextRequirement[] requirements = referencedRequirementByGUID.Requirements;
						foreach (ContextRequirement contextRequirement in requirements)
						{
							(bool, List<ulong>, bool) tuple = ContextEvaluationManager.Instance.EvaluateCharacters(contextRequirement, data);
							if (!tuple.Item1)
							{
								flag = false;
								break;
							}
							if (!contextRequirement.DoNotUseForTargetting)
							{
								list2.AddRange(tuple.Item2);
							}
						}
						if (!flag)
						{
							Logger<TogetherManager>.GetLogger()?.LogCharacter(item5, referencedRequirementByGUID.DisplayName + " does not meet all requirements", "PickCharacterCards", 301, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\TogetherManager.cs");
							break;
						}
					}
					Logger<TogetherManager>.GetLogger()?.LogCharacter(item5, togetherCard.DisplayName + " done with referenced requirements, " + list2.Count + " characters considered for targetting", "PickCharacterCards", 305, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\TogetherManager.cs");
				}
				if (flag && togetherCard.RequirementsForPickingThisCard != null)
				{
					if (togetherCard.InjectSkinIntoCard)
					{
						ContextRequirement[] requirements = togetherCard.RequirementsForPickingThisCard;
						foreach (ContextRequirement requirement in requirements)
						{
							(bool, ulong) tuple2 = ContextEvaluationManager.Instance.EvaluateSkin(requirement, data);
							if (!tuple2.Item1)
							{
								flag = false;
								break;
							}
							if (num4 == 0L && tuple2.Item2 != 0L)
							{
								num4 = tuple2.Item2;
							}
						}
					}
					else
					{
						bool flag2 = list2.Count > 0;
						ContextRequirement[] requirements = togetherCard.RequirementsForPickingThisCard;
						foreach (ContextRequirement contextRequirement2 in requirements)
						{
							(bool, List<ulong>, bool) tuple3 = ContextEvaluationManager.Instance.EvaluateCharacters(contextRequirement2, data);
							if (!tuple3.Item1)
							{
								Logger<TogetherManager>.GetLogger()?.LogCharacter(item5, togetherCard.DisplayName + " has a requirement of type " + contextRequirement2.Type.ToString() + " that does not pass.", "PickCharacterCards", 332, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\TogetherManager.cs");
								flag = false;
								break;
							}
							if (contextRequirement2.DoNotUseForTargetting || !tuple3.Item3)
							{
								continue;
							}
							if (flag2)
							{
								for (int num6 = list2.Count - 1; num6 >= 0; num6--)
								{
									if (!tuple3.Item2.Contains(list2[num6]))
									{
										list2.RemoveAt(num6);
									}
								}
							}
							else
							{
								list2.AddRange(tuple3.Item2);
							}
						}
						if (togetherCard.InjectRequestIntoCard && list2.Count > 0)
						{
							num5 = GoalsManager.Instance.GetFirstCompletableRequestGivenToCharacterByCharacter(character2, list2[0]);
						}
					}
				}
				if (!flag)
				{
					continue;
				}
				Logger<TogetherManager>.GetLogger()?.LogCharacter(item5, togetherCard.DisplayName + " done with all requirements, " + list2.Count + " characters considered for targetting", "PickCharacterCards", 363, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\TogetherManager.cs");
				if (!togetherCard.TargetsAnotherCharacter || list2.Count != 0)
				{
					if (togetherCard.ForceAppearing)
					{
						dictionary[item5].Add(new TogetherCardChoice
						{
							CardGUID = togetherCard.GUID,
							RequestGUID = num5,
							Characters = list2
						});
					}
					else
					{
						float weightByGUID = setting.GetWeightByGUID(togetherCard.CardWeight);
						dictionary2[item5].Add((togetherCard.GUID, weightByGUID, list2, num4, num5));
					}
				}
			}
		}
		foreach (KeyValuePair<ulong, List<(ulong, float, List<ulong>, ulong, ulong)>> item6 in dictionary2)
		{
			_ = item6.Key;
			item6.Value.Sort(((ulong cardGUID, float score, List<ulong> characters, ulong skin, ulong requestGUID) a, (ulong cardGUID, float score, List<ulong> characters, ulong skin, ulong requestGUID) b) => b.score.CompareTo(a.score));
		}
		Dictionary<ulong, Dictionary<ulong, int>> chosenCharacterCardsByCategory = new Dictionary<ulong, Dictionary<ulong, int>>();
		List<ulong> list3 = new List<ulong>();
		bool flag3 = false;
		while (!flag3)
		{
			flag3 = true;
			foreach (KeyValuePair<ulong, List<(ulong, float, List<ulong>, ulong, ulong)>> item7 in dictionary2)
			{
				ulong key = item7.Key;
				List<(ulong, float, List<ulong>, ulong, ulong)> value = item7.Value;
				if (GetCardsChosenCountByCharacter(key) >= handSizeByNumberOfCharacters)
				{
					continue;
				}
				int num7 = Mathf.Min(value.Count, setting.TopCardsToConsider);
				if (num7 == 0)
				{
					continue;
				}
				flag3 = false;
				int index = UnityEngine.Random.Range(0, num7);
				TogetherCard cardByGUID2 = setting.GetCardByGUID(value[index].Item1);
				List<ulong> item = value[index].Item3;
				ulong item2 = value[index].Item4;
				value.RemoveAt(index);
				if (!cardByGUID2.CanBeOfferedToManyCharactersAtATime && !setting.ShowAllAvailableCards && list3.Contains(cardByGUID2.GUID))
				{
					continue;
				}
				TogetherCardCategory categoryByGUID = setting.GetCategoryByGUID(cardByGUID2.Category);
				if (categoryByGUID.LimitPerCharacter != TogetherCardLimitPerCharacter.None && !setting.ShowAllAvailableCards)
				{
					int num8 = GetCardsChosenCountByCharacterAndCategory(key, cardByGUID2.Category);
					if (categoryByGUID.LimitPerCharacter == TogetherCardLimitPerCharacter.MaximumNumber && num8 >= categoryByGUID.LimitValue)
					{
						RemoveCardsFromCategory(cardByGUID2.Category, value);
						continue;
					}
					if (categoryByGUID.LimitPerCharacter == TogetherCardLimitPerCharacter.AtLeastXOtherCardsUnlessOfferedCardCountLessThanX && handSizeByNumberOfCharacters - num8 <= categoryByGUID.LimitValue && handSizeByNumberOfCharacters > categoryByGUID.LimitValue)
					{
						RemoveCardsFromCategory(cardByGUID2.Category, value);
						continue;
					}
				}
				if (categoryByGUID.MaximumPerGroup != -1 && !setting.ShowAllAvailableCards && GetCardsChosenCountByCategory(cardByGUID2.Category) >= categoryByGUID.MaximumPerGroup)
				{
					RemoveCardsFromCategory(cardByGUID2.Category, value);
					continue;
				}
				AddCardChosenByCharacterAndCategory(key, cardByGUID2.Category);
				list3.Add(cardByGUID2.GUID);
				dictionary[key].Add(new TogetherCardChoice
				{
					CardGUID = cardByGUID2.GUID,
					Characters = item,
					SkinGUID = item2
				});
			}
		}
		return dictionary;
		void AddCardChosenByCharacterAndCategory(ulong key2, ulong categoryGUID)
		{
			if (!chosenCharacterCardsByCategory.ContainsKey(key2))
			{
				chosenCharacterCardsByCategory.Add(key2, new Dictionary<ulong, int>());
			}
			if (!chosenCharacterCardsByCategory[key2].ContainsKey(categoryGUID))
			{
				chosenCharacterCardsByCategory[key2].Add(categoryGUID, 0);
			}
			chosenCharacterCardsByCategory[key2][categoryGUID]++;
		}
		int GetCardsChosenCountByCategory(ulong categoryGUID)
		{
			int num9 = 0;
			foreach (KeyValuePair<ulong, Dictionary<ulong, int>> item8 in chosenCharacterCardsByCategory)
			{
				if (item8.Value.ContainsKey(categoryGUID))
				{
					num9 += item8.Value[categoryGUID];
				}
			}
			return num9;
		}
		int GetCardsChosenCountByCharacter(ulong key2)
		{
			if (!chosenCharacterCardsByCategory.ContainsKey(key2))
			{
				return 0;
			}
			int num9 = 0;
			foreach (KeyValuePair<ulong, int> item9 in chosenCharacterCardsByCategory[key2])
			{
				num9 += item9.Value;
			}
			return num9;
		}
		int GetCardsChosenCountByCharacterAndCategory(ulong key2, ulong categoryGUID)
		{
			if (!chosenCharacterCardsByCategory.ContainsKey(key2))
			{
				return 0;
			}
			if (!chosenCharacterCardsByCategory[key2].ContainsKey(categoryGUID))
			{
				return 0;
			}
			return chosenCharacterCardsByCategory[key2][categoryGUID];
		}
		void RemoveCardsFromCategory(ulong categoryGUID, List<(ulong, float, List<ulong>, ulong, ulong)> list4)
		{
			for (int num9 = list4.Count - 1; num9 >= 0; num9--)
			{
				if (setting.GetCardByGUID(list4[num9].Item1).Category == categoryGUID)
				{
					list4.RemoveAt(num9);
				}
			}
		}
	}

	public List<TogetherCardChoice> PickStorytellerCards(SocialGroup socialGroup)
	{
		Together together = Settings.Get<Together>();
		List<TogetherCardChoice> list = new List<TogetherCardChoice>();
		if (socialGroup.NPCInitiative.hasInitiative)
		{
			return list;
		}
		if (together.ForcedDebugCard != 0L && together.GetCardByGUID(together.ForcedDebugCard).CardType == TogetherCardType.Storyteller)
		{
			list.Add(new TogetherCardChoice
			{
				CardGUID = together.ForcedDebugCard
			});
		}
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		float cooldownBeforeCardCanBeUsedAgain = together.CooldownBeforeCardCanBeUsedAgain;
		int defaultStorytellerHandSize = together.DefaultStorytellerHandSize;
		List<ulong> list2 = new List<ulong>();
		foreach (ulong item in socialGroup.CharactersInGroup)
		{
			if (!characters.Contains(item))
			{
				continue;
			}
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
				if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.StartTime >= ParaTime.TotalMinutes - cooldownBeforeCardCanBeUsedAgain)
				{
					list2.Add(assetCharacterMemoryLogSaveData.Data.TogetherCardGUID);
				}
			}
		}
		List<(ulong, float, List<ulong>)> list3 = new List<(ulong, float, List<ulong>)>();
		ContextData data = new ContextData
		{
			SocialGroupGUID = socialGroup.GUID
		};
		TogetherCard[] allTogetherCards = together.AllTogetherCards;
		foreach (TogetherCard togetherCard in allTogetherCards)
		{
			if (togetherCard.CardType != TogetherCardType.Storyteller || list2.Contains(togetherCard.GUID) || togetherCard.DisplayName.Contains("******"))
			{
				continue;
			}
			bool flag = true;
			if (togetherCard.ReferencedRequirements != null)
			{
				UlongAndGuid[] referencedRequirements = togetherCard.ReferencedRequirements;
				foreach (UlongAndGuid ulongAndGuid in referencedRequirements)
				{
					TogetherCardReferencedRequirement referencedRequirementByGUID = together.GetReferencedRequirementByGUID(ulongAndGuid);
					if (referencedRequirementByGUID.Requirements == null || referencedRequirementByGUID.Requirements.Length == 0)
					{
						continue;
					}
					ContextRequirement[] requirements = referencedRequirementByGUID.Requirements;
					foreach (ContextRequirement requirement in requirements)
					{
						if (!ContextEvaluationManager.Instance.Evaluate(requirement, data))
						{
							flag = false;
							break;
						}
					}
					if (!flag)
					{
						break;
					}
				}
			}
			List<(ulong, ulong)> list4 = new List<(ulong, ulong)>();
			if (flag && togetherCard.RequirementsForPickingThisCard != null)
			{
				ContextRequirement[] requirements = togetherCard.RequirementsForPickingThisCard;
				foreach (ContextRequirement contextRequirement in requirements)
				{
					if (togetherCard.TargetsRandomPairOfCharactersMeetingRequirements && contextRequirement.Type == ContextRequirementType.RequirementsMustBeTrueForAtLeastOneGroupPair)
					{
						for (int l = 0; l < socialGroup.CharactersInGroup.Count; l++)
						{
							for (int m = 0; m < socialGroup.CharactersInGroup.Count; m++)
							{
								if (l == m || list4.Contains((socialGroup.CharactersInGroup[l], socialGroup.CharactersInGroup[m])))
								{
									continue;
								}
								bool flag2 = true;
								bool flag3 = false;
								ContextRequirement[] multipleRequirements = contextRequirement.MultipleRequirements;
								foreach (ContextRequirement requirement2 in multipleRequirements)
								{
									data.CharacterGUID = socialGroup.CharactersInGroup[l];
									data.OtherCharacterGUID = socialGroup.CharactersInGroup[m];
									if (!ContextEvaluationManager.Instance.Evaluate(requirement2, data))
									{
										if (contextRequirement.MultipleRequirementConditionType == ConditionEvaluation.All)
										{
											flag2 = false;
											break;
										}
									}
									else if (contextRequirement.MultipleRequirementConditionType == ConditionEvaluation.Any)
									{
										flag3 = true;
										break;
									}
								}
								if ((contextRequirement.MultipleRequirementConditionType == ConditionEvaluation.All && flag2) || (contextRequirement.MultipleRequirementConditionType == ConditionEvaluation.Any && flag3))
								{
									list4.Add((socialGroup.CharactersInGroup[l], socialGroup.CharactersInGroup[m]));
								}
							}
						}
					}
					else if (!ContextEvaluationManager.Instance.Evaluate(contextRequirement, data))
					{
						flag = false;
						break;
					}
				}
			}
			List<ulong> list5 = new List<ulong>();
			if (togetherCard.TargetsRandomPairOfCharactersMeetingRequirements)
			{
				if (list4.Count == 0)
				{
					continue;
				}
				(ulong, ulong) tuple = list4[UnityEngine.Random.Range(0, list4.Count)];
				list5.Add(tuple.Item1);
				list5.Add(tuple.Item2);
			}
			if (flag)
			{
				float weightByGUID = together.GetWeightByGUID(togetherCard.CardWeight);
				list3.Add((togetherCard.GUID, weightByGUID, list5));
			}
		}
		list3.Sort(((ulong, float, List<ulong>) a, (ulong, float, List<ulong>) b) => b.Item2.CompareTo(a.Item2));
		list3 = list3.GetRange(0, Mathf.Min(list3.Count, together.TopCardsToConsider));
		for (int num2 = Mathf.Min(defaultStorytellerHandSize, list3.Count); num2 > 0; num2--)
		{
			int index = UnityEngine.Random.Range(0, list3.Count);
			list.Add(new TogetherCardChoice
			{
				CardGUID = list3[index].Item1,
				Characters = list3[index].Item3
			});
			list3.RemoveAt(index);
		}
		return list;
	}

	private int GetHandSizeByNumberOfCharacters(int numberOfCharacters)
	{
		Together together = Settings.Get<Together>();
		if (together.ShowAllAvailableCards)
		{
			return together.AllTogetherCards.Length;
		}
		TogetherCardHandSize[] allHandSizes = together.AllHandSizes;
		foreach (TogetherCardHandSize togetherCardHandSize in allHandSizes)
		{
			if (ComparaisonService.Compare(togetherCardHandSize.Rule, numberOfCharacters, togetherCardHandSize.Value))
			{
				return togetherCardHandSize.HandSize;
			}
		}
		return together.DefaultHandSize;
	}

	private List<List<BrainLogicLine>> GetLineBlocks(TogetherCard card)
	{
		Together together = Settings.Get<Together>();
		List<List<BrainLogicLine>> list = new List<List<BrainLogicLine>>();
		if (card.OutcomesLogic != null)
		{
			List<BrainLogicLine> list2 = new List<BrainLogicLine>();
			list2.AddRange(card.OutcomesLogic);
			list.Add(list2);
		}
		if (card.ReferencedOutcomes != null)
		{
			UlongAndGuid[] referencedOutcomes = card.ReferencedOutcomes;
			foreach (UlongAndGuid ulongAndGuid in referencedOutcomes)
			{
				TogetherCardReferencedOutcome referencedOutcomeByGUID = together.GetReferencedOutcomeByGUID(ulongAndGuid);
				if (referencedOutcomeByGUID != null)
				{
					List<BrainLogicLine> list3 = new List<BrainLogicLine>();
					list3.AddRange(referencedOutcomeByGUID.OutcomesLogic);
					list.Add(list3);
				}
			}
		}
		return list;
	}

	public (bool hasSuccessCHance, bool isSuccess, float target, float value) IsTogetherCardSuccess(ulong cardGUID, ulong characterUsingCardGUID, SocialGroup socialGroup, ulong targetGUID, List<ulong> charactersFromCard, ulong skinGUID, ulong initiativeReplyGUID = 0uL, ulong requestGUID = 0uL)
	{
		Together together = Settings.Get<Together>();
		TogetherCard cardByGUID = together.GetCardByGUID(cardGUID);
		if (cardByGUID.HasSuccessChance && cardByGUID.TargetsAnotherCharacter)
		{
			List<ulong> list = new List<ulong>();
			if (cardByGUID.SuccessChanceModifiers != null)
			{
				list.AddRange(cardByGUID.SuccessChanceModifiers.GetEnumerable());
			}
			float successRateBaseLevel = 0f;
			SuccessRateBases successRateByGUID = Settings.Get<SuccessRates>().GetSuccessRateByGUID(cardByGUID.SuccessChance);
			if (successRateByGUID != null)
			{
				successRateBaseLevel = successRateByGUID.SuccessRate;
				if (successRateByGUID.SuccessModifierGroups != null)
				{
					list.AddRange(successRateByGUID.SuccessModifierGroups.GetEnumerable());
				}
			}
			if (together.ForcedDebugCard == cardGUID && together.ForcedDebugCardAlwaysSucceeds)
			{
				successRateBaseLevel = 1000f;
			}
			if (together.ForcedDebugCard == cardGUID && together.ForcedDebugCardAlwaysFail)
			{
				successRateBaseLevel = -1000f;
			}
			var (item, item2, item3) = SuccessRateManager.Instance.GetIsSuccessAndValues(successRateBaseLevel, list.ToArray(), new SuccessRateData
			{
				CharacterGUID = targetGUID,
				OtherCharacterGUID = characterUsingCardGUID,
				SocialGroupGUID = socialGroup.GUID
			});
			return (hasSuccessCHance: true, isSuccess: item, target: item3, value: item2);
		}
		return (hasSuccessCHance: false, isSuccess: false, target: 0f, value: 0f);
	}

	public TogetherCardOutcomeData ProcessOutcomes(bool isSuccess, ulong cardGUID, ulong characterUsingCardGUID, SocialGroup socialGroup, ulong targetGUID, List<ulong> charactersFromCard, ulong skinGUID, ulong initiativeReplyGUID = 0uL, ulong requestGUID = 0uL)
	{
		socialGroup.TogetherCardsUsed++;
		TogetherCardSeed = UnityEngine.Random.Range(0, int.MaxValue);
		Dictionary<ulong, List<OutcomeResultData>> perCharacterOutcomes = new Dictionary<ulong, List<OutcomeResultData>>();
		Together together = Settings.Get<Together>();
		OutcomeManager outcomeManager = OutcomeManager.Instance;
		TogetherCard cardData = together.GetCardByGUID(cardGUID);
		TogetherCardCategory categoryByGUID = together.GetCategoryByGUID(cardData.Category);
		if (cardData.CardType == TogetherCardType.NPCInitiative)
		{
			float num = together.NPCInitiativesCooldown;
			if (cardData.OverridesCooldown)
			{
				num = cardData.OverridenCooldown;
			}
			SavedGameManager.Instance.CurrentSavedGame.Data.NPCInitiativeCooldown = ParaTime.TotalMinutes + num;
		}
		List<List<BrainLogicLine>> lineBlocks = GetLineBlocks(cardData);
		foreach (ulong item in socialGroup.CharactersInGroup)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			if (cardData.CardType == TogetherCardType.Variant)
			{
				MemoryData memoryData = new MemoryData
				{
					TogetherCardGUID = cardData.VariantOfCard,
					SocialGroupGUID = socialGroup.GUID,
					TogetherCardUserGUID = characterUsingCardGUID,
					TogetherCardTargetGUID = targetGUID,
					TogetherCardIsSuccess = isSuccess
				};
				MemoryManager.Instance.WriteMemory(character, MemoryLogType.TogetherCardChosen, memoryData, forceEvenPaused: true);
				MemoryManager.Instance.SetMemoryAsCancelled(character, MemoryLogType.TogetherCardChosen, memoryData);
			}
			MemoryManager.Instance.WriteMemory(character, MemoryLogType.TogetherCardChosen, new MemoryData
			{
				TogetherCardGUID = cardGUID,
				SocialGroupGUID = socialGroup.GUID,
				TogetherCardUserGUID = characterUsingCardGUID,
				TogetherCardTargetGUID = targetGUID,
				TogetherCardIsSuccess = isSuccess
			}, forceEvenPaused: true);
		}
		if (cardData.CardType != TogetherCardType.Storyteller)
		{
			OutcomeResultTypes cardSuccess = OutcomeResultTypes.Normal;
			if (cardData.HasSuccessChance && !cardData.TargetsAnotherCharacter)
			{
				List<ulong> list = new List<ulong>();
				if (cardData.SuccessChanceModifiers != null)
				{
					list.AddRange(cardData.SuccessChanceModifiers.GetEnumerable());
				}
				float successRateBaseLevel = 0f;
				SuccessRateBases successRateByGUID = Settings.Get<SuccessRates>().GetSuccessRateByGUID(cardData.SuccessChance);
				if (successRateByGUID != null)
				{
					successRateBaseLevel = successRateByGUID.SuccessRate;
					if (successRateByGUID.SuccessModifierGroups != null)
					{
						list.AddRange(successRateByGUID.SuccessModifierGroups.GetEnumerable());
					}
				}
				if (together.ForcedDebugCard == cardGUID && together.ForcedDebugCardAlwaysSucceeds)
				{
					successRateBaseLevel = 1000f;
				}
				if (together.ForcedDebugCard == cardGUID && together.ForcedDebugCardAlwaysFail)
				{
					successRateBaseLevel = -1000f;
				}
				isSuccess = SuccessRateManager.Instance.IsSuccess(successRateBaseLevel, list.ToArray(), new SuccessRateData
				{
					CharacterGUID = characterUsingCardGUID,
					OtherCharacterGUID = characterUsingCardGUID,
					SocialGroupGUID = socialGroup.GUID
				});
				cardSuccess = (isSuccess ? OutcomeResultTypes.Success : OutcomeResultTypes.Failure);
			}
			SocialGroupManager.SetConversationTalkerListener(socialGroup, characterUsingCardGUID, targetGUID);
			ulong nextConversationTag = GetNextConversationTag(cardData, categoryByGUID, cardSuccess);
			if (nextConversationTag != 0L)
			{
				socialGroup.SetCurrentConversationTag(nextConversationTag);
			}
			ulong[] array = socialGroup.CharactersInGroup.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				ProcessOutcomes(array[i]);
			}
		}
		else if (cardData.TargetsRandomPairOfCharactersMeetingRequirements)
		{
			characterUsingCardGUID = charactersFromCard[0];
			ProcessOutcomes(charactersFromCard[1]);
		}
		else if (cardData.TargetsAnotherCharacter)
		{
			ProcessOutcomes(targetGUID);
		}
		else
		{
			ProcessOutcomes(0uL);
		}
		if (!cardData.IgnoreGlobalOutcomes)
		{
			lineBlocks.Clear();
			ContextData contextData = new ContextData
			{
				CharacterGUID = 0uL,
				OtherCharacterGUID = characterUsingCardGUID,
				SocialGroupGUID = socialGroup.GUID,
				TogetherCardTargetGUID = targetGUID,
				TogetherCardSuccess = (isSuccess ? OutcomeResultTypes.Success : OutcomeResultTypes.Failure),
				TogetherCardGUID = cardGUID
			};
			OutcomeData data = new OutcomeData
			{
				CharacterGUID = 0uL,
				OtherCharacterGUID = characterUsingCardGUID,
				SocialGroupGUID = socialGroup.GUID,
				TogetherCardGUID = cardGUID,
				TogetherCardTargetGUID = targetGUID
			};
			TogetherCardReferencedOutcome[] allGlobalOutcomes = together.AllGlobalOutcomes;
			foreach (TogetherCardReferencedOutcome togetherCardReferencedOutcome in allGlobalOutcomes)
			{
				List<BrainLogicLine> list2 = new List<BrainLogicLine>();
				list2.AddRange(togetherCardReferencedOutcome.OutcomesLogic);
				lineBlocks.Add(list2);
			}
			foreach (List<BrainLogicLine> item2 in lineBlocks)
			{
				foreach (Outcome processedOutcome in BrainLogicManager.Instance.GetProcessedOutcomes(item2, contextData))
				{
					List<OutcomeResultData> resultData = outcomeManager.ProcessOutcome(processedOutcome, data, returnResults: true).GetResultData();
					if (resultData == null)
					{
						continue;
					}
					foreach (OutcomeResultData item3 in resultData)
					{
						AddDataToReturn(item3);
					}
				}
			}
		}
		return new TogetherCardOutcomeData
		{
			PerCharacterOutcomes = perCharacterOutcomes
		};
		void AddDataToReturn(OutcomeResultData outcomeResultData)
		{
			if (!perCharacterOutcomes.ContainsKey(outcomeResultData.CharacterGUID))
			{
				perCharacterOutcomes.Add(outcomeResultData.CharacterGUID, new List<OutcomeResultData>());
			}
			foreach (OutcomeResultData item4 in perCharacterOutcomes[outcomeResultData.CharacterGUID])
			{
				if (item4.ResultType == outcomeResultData.ResultType)
				{
					if (item4.ResultType == OutcomeResultDataTypes.Emotion && item4.EmotionGUID == outcomeResultData.EmotionGUID)
					{
						item4.EmotionValue += outcomeResultData.EmotionValue;
						return;
					}
					if (item4.ResultType == OutcomeResultDataTypes.RelationshipLabel && item4.RelationshipLabelGUID == outcomeResultData.RelationshipLabelGUID)
					{
						return;
					}
				}
			}
			perCharacterOutcomes[outcomeResultData.CharacterGUID].Add(outcomeResultData);
		}
		void ProcessOutcomes(ulong characterGUID)
		{
			if (characterGUID != 0L)
			{
				AssetCharacter character2 = AssetManager.Instance.GetCharacter(characterGUID);
				LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character2);
				if (currentLifeStageOfCharacter.IgnoresTogetherCardOutcomes && cardData.CanAffectLifestage != currentLifeStageOfCharacter.GUID)
				{
					return;
				}
			}
			ContextData contextData2 = new ContextData
			{
				CharacterGUID = characterGUID,
				OtherCharacterGUID = characterUsingCardGUID,
				SocialGroupGUID = socialGroup.GUID,
				TogetherCardTargetGUID = targetGUID,
				TogetherCardSuccess = (isSuccess ? OutcomeResultTypes.Success : OutcomeResultTypes.Failure),
				SkinGUID = skinGUID,
				TogetherCardGUID = initiativeReplyGUID
			};
			OutcomeData data2 = new OutcomeData
			{
				CharacterGUID = characterGUID,
				OtherCharacterGUID = characterUsingCardGUID,
				SocialGroupGUID = socialGroup.GUID,
				TogetherCardGUID = cardGUID,
				TogetherCardTargetGUID = targetGUID,
				SkinGUID = skinGUID,
				RequestGUID = requestGUID
			};
			foreach (List<BrainLogicLine> item5 in lineBlocks)
			{
				foreach (Outcome processedOutcome2 in BrainLogicManager.Instance.GetProcessedOutcomes(item5, contextData2))
				{
					List<OutcomeResultData> resultData2 = outcomeManager.ProcessOutcome(processedOutcome2, data2, returnResults: true).GetResultData();
					if (resultData2 != null)
					{
						foreach (OutcomeResultData item6 in resultData2)
						{
							AddDataToReturn(item6);
						}
					}
				}
			}
			if (cardData.HasSuccessChance && characterGUID == characterUsingCardGUID)
			{
				if (!perCharacterOutcomes.ContainsKey(characterGUID))
				{
					perCharacterOutcomes.Add(characterGUID, new List<OutcomeResultData>());
				}
				perCharacterOutcomes[characterGUID].Insert(0, new OutcomeResultData
				{
					ResultType = OutcomeResultDataTypes.SuccessChance,
					IsSuccess = isSuccess
				});
			}
		}
	}

	private static ulong GetNextConversationTag(TogetherCard cardData, TogetherCardCategory cardCategory, OutcomeResultTypes cardSuccess)
	{
		return cardSuccess switch
		{
			OutcomeResultTypes.Normal => (cardData.OverrideConversationTag != 0L) ? cardData.OverrideConversationTag : cardCategory.ConversationTag, 
			OutcomeResultTypes.Success => (cardData.OverrideConversationTag != 0L) ? cardData.OverrideConversationTag : cardCategory.ConversationTag, 
			OutcomeResultTypes.Failure => (cardData.OverrideConversationTagIfFailed != 0L) ? cardData.OverrideConversationTagIfFailed : cardCategory.ConversationTagIfFailed, 
			_ => 0uL, 
		};
	}

	public List<ContextRequirement> GetAllCardRequirements(TogetherCard card, bool onlyGetMultipleRequirements)
	{
		List<ContextRequirement> list = new List<ContextRequirement>();
		Together together = Settings.Get<Together>();
		if (card.ReferencedRequirements != null)
		{
			UlongAndGuid[] referencedRequirements = card.ReferencedRequirements;
			foreach (UlongAndGuid ulongAndGuid in referencedRequirements)
			{
				TogetherCardReferencedRequirement referencedRequirementByGUID = together.GetReferencedRequirementByGUID(ulongAndGuid);
				if (referencedRequirementByGUID.Requirements != null)
				{
					ContextRequirement[] requirements = referencedRequirementByGUID.Requirements;
					foreach (ContextRequirement requirement in requirements)
					{
						list.AddRange(RecursivelyGetRequirements(requirement, 0));
					}
				}
			}
		}
		if (card.RequirementsForPickingThisCard != null)
		{
			ContextRequirement[] requirements = card.RequirementsForPickingThisCard;
			foreach (ContextRequirement requirement2 in requirements)
			{
				list.AddRange(RecursivelyGetRequirements(requirement2, 0));
			}
		}
		return list;
		List<ContextRequirement> RecursivelyGetRequirements(ContextRequirement contextRequirement, int level)
		{
			if (contextRequirement.MultipleRequirements != null && contextRequirement.MultipleRequirements.Length != 0 && contextRequirement.Type != ContextRequirementType.RequirementsAllMustBeTrue && contextRequirement.Type != ContextRequirementType.RequirementsOneMustBeTrue)
			{
				List<ContextRequirement> list2 = new List<ContextRequirement>();
				ContextRequirement[] multipleRequirements = contextRequirement.MultipleRequirements;
				foreach (ContextRequirement requirement3 in multipleRequirements)
				{
					list2.AddRange(RecursivelyGetRequirements(requirement3, level + 1));
				}
				return list2;
			}
			if (level == 0 && onlyGetMultipleRequirements)
			{
				return new List<ContextRequirement>();
			}
			return new List<ContextRequirement> { contextRequirement };
		}
	}

	public List<ulong> GetCharactersThatCanBeTargettedForCard(ulong socialGroupGUID, ulong togetherCardGUID, ulong characterUsingCardGUID)
	{
		List<ulong> list = new List<ulong>();
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(socialGroupGUID);
		if (socialGroupByGUID == null)
		{
			return list;
		}
		Together together = Settings.Get<Together>();
		TogetherCard cardByGUID = together.GetCardByGUID(togetherCardGUID);
		if (cardByGUID == null)
		{
			return list;
		}
		if (together.ForcedDebugCard == togetherCardGUID)
		{
			list = socialGroupByGUID.CharactersInGroup.Copy();
			list.Remove(characterUsingCardGUID);
			return list;
		}
		List<ContextRequirement> allCardRequirements = GetAllCardRequirements(cardByGUID, onlyGetMultipleRequirements: true);
		ContextData data = new ContextData
		{
			SocialGroupGUID = socialGroupGUID,
			OtherCharacterGUID = characterUsingCardGUID,
			TogetherCardSuccess = OutcomeResultTypes.Error
		};
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			if (item == characterUsingCardGUID)
			{
				continue;
			}
			data.CharacterGUID = item;
			bool flag = true;
			foreach (ContextRequirement item2 in allCardRequirements)
			{
				if (!ContextEvaluationManager.Instance.Evaluate(item2, data))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public (bool hasIt, float value, float baseChance, (float, string)[] effectsAndReasons) GetSuccessChanceForSpecificTargetOnCard(ulong socialGroupGUID, ulong togetherCardGUID, ulong characterUsingCardGUID, ulong characterTargettedByCardGUID)
	{
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(togetherCardGUID);
		if (cardByGUID.HasSuccessChance)
		{
			List<ulong> list = new List<ulong>();
			if (cardByGUID.SuccessChanceModifiers != null)
			{
				list.AddRange(cardByGUID.SuccessChanceModifiers.GetEnumerable());
			}
			float num = 0f;
			float item = 0f;
			SuccessRateBases successRateByGUID = Settings.Get<SuccessRates>().GetSuccessRateByGUID(cardByGUID.SuccessChance);
			if (successRateByGUID != null)
			{
				item = successRateByGUID.SuccessRate;
				num = successRateByGUID.SuccessRate;
				if (successRateByGUID.SuccessModifierGroups != null)
				{
					list.AddRange(successRateByGUID.SuccessModifierGroups.GetEnumerable());
				}
			}
			(float, string)[] effectsAndReasons = SuccessRateManager.Instance.GetEffectsAndReasons(list.ToArray(), new SuccessRateData
			{
				CharacterGUID = characterTargettedByCardGUID,
				OtherCharacterGUID = characterUsingCardGUID,
				SocialGroupGUID = socialGroupGUID
			});
			(float, string)[] array = effectsAndReasons;
			for (int i = 0; i < array.Length; i++)
			{
				(float, string) tuple = array[i];
				num += tuple.Item1;
			}
			num = Mathf.Clamp(num, 0f, 100f);
			return (hasIt: true, value: num, baseChance: item, effectsAndReasons: effectsAndReasons);
		}
		return (hasIt: false, value: 0f, baseChance: 0f, effectsAndReasons: new(float, string)[0]);
	}

	public bool CanVariantBeChosen(TogetherCard card, ulong groupGUID, ulong characterGUID)
	{
		Together together = Settings.Get<Together>();
		if (card.GUID == together.ForcedDebugCard || card.VariantOfCard == together.ForcedDebugCard)
		{
			return true;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(groupGUID);
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		float cooldownBeforeCardCanBeUsedAgain = together.CooldownBeforeCardCanBeUsedAgain;
		List<ulong> list = new List<ulong>();
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			if (!characters.Contains(item))
			{
				continue;
			}
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
				if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.StartTime >= ParaTime.TotalMinutes - cooldownBeforeCardCanBeUsedAgain)
				{
					list.Add(assetCharacterMemoryLogSaveData.Data.TogetherCardGUID);
				}
			}
		}
		ContextData data = new ContextData
		{
			CharacterGUID = characterGUID,
			SocialGroupGUID = socialGroupByGUID.GUID
		};
		if (card.CardType == TogetherCardType.Storyteller || list.Contains(card.GUID) || card.DisplayName.Contains("******"))
		{
			return false;
		}
		bool flag = true;
		List<ulong> list2 = new List<ulong>();
		if (card.ReferencedRequirements != null)
		{
			UlongAndGuid[] referencedRequirements = card.ReferencedRequirements;
			foreach (UlongAndGuid ulongAndGuid in referencedRequirements)
			{
				TogetherCardReferencedRequirement referencedRequirementByGUID = together.GetReferencedRequirementByGUID(ulongAndGuid);
				if (referencedRequirementByGUID.Requirements == null || referencedRequirementByGUID.Requirements.Length == 0)
				{
					continue;
				}
				ContextRequirement[] requirements = referencedRequirementByGUID.Requirements;
				foreach (ContextRequirement contextRequirement in requirements)
				{
					(bool, List<ulong>, bool) tuple = ContextEvaluationManager.Instance.EvaluateCharacters(contextRequirement, data);
					if (!tuple.Item1)
					{
						flag = false;
						break;
					}
					if (!contextRequirement.DoNotUseForTargetting)
					{
						list2.AddRange(tuple.Item2);
					}
				}
				if (!flag)
				{
					break;
				}
			}
		}
		if (flag && card.RequirementsForPickingThisCard != null)
		{
			if (card.InjectSkinIntoCard)
			{
				ContextRequirement[] requirements = card.RequirementsForPickingThisCard;
				foreach (ContextRequirement requirement in requirements)
				{
					if (!ContextEvaluationManager.Instance.EvaluateSkin(requirement, data).evaluatesTrue)
					{
						flag = false;
						break;
					}
				}
			}
			else
			{
				bool flag2 = list2.Count > 0;
				ContextRequirement[] requirements = card.RequirementsForPickingThisCard;
				foreach (ContextRequirement contextRequirement2 in requirements)
				{
					(bool, List<ulong>, bool) tuple2 = ContextEvaluationManager.Instance.EvaluateCharacters(contextRequirement2, data);
					if (!tuple2.Item1)
					{
						flag = false;
						break;
					}
					if (contextRequirement2.DoNotUseForTargetting || !tuple2.Item3)
					{
						continue;
					}
					if (flag2)
					{
						for (int num2 = list2.Count - 1; num2 >= 0; num2--)
						{
							if (!tuple2.Item2.Contains(list2[num2]))
							{
								list2.RemoveAt(num2);
							}
						}
					}
					else
					{
						list2.AddRange(tuple2.Item2);
					}
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		if (card.TargetsAnotherCharacter && list2.Count == 0)
		{
			return false;
		}
		return true;
	}

	public ulong GetLabelAffectedByCard(ulong cardGUID)
	{
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(cardGUID);
		foreach (List<BrainLogicLine> lineBlock in GetLineBlocks(cardByGUID))
		{
			foreach (BrainLogicLine item in lineBlock)
			{
				if (item.LogicType != BrainLogicType.DO)
				{
					continue;
				}
				if (item.Outcome.Type == OutcomeType.UnlockOrLevelRelationshipLabel)
				{
					return item.Outcome.LabelToAffect;
				}
				if (item.Outcome.Type == OutcomeType.GainRelationshipLabelLevel)
				{
					return item.Outcome.LabelToAffect;
				}
				if (item.Outcome.OutcomesToPerform == null)
				{
					continue;
				}
				Outcome[] outcomesToPerform = item.Outcome.OutcomesToPerform;
				foreach (Outcome outcome in outcomesToPerform)
				{
					if (outcome.Type == OutcomeType.UnlockOrLevelRelationshipLabel)
					{
						return outcome.LabelToAffect;
					}
				}
			}
		}
		return 0uL;
	}
}
