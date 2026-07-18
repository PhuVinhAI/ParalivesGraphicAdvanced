using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Setting;
using UnityEngine;

public sealed class AutonomyManager
{
	public enum GetScoreFilter
	{
		OnlyMandatoryRules,
		OnlyIdle
	}

	public struct GetAllPossibleScoredBasedAutonomousInteractionsResult
	{
		public ScoreBasedIdleAutonomyRule AutonomyRule;

		public int AccumulatedScore;

		public ulong SkinGUID;

		public ulong OtherCharacterGUID;

		public ItemFinderRuleManager.ItemFinderParams ItemFinderParams;

		public InteractionUnit InteractionUnit;
	}

	private static readonly Lazy<AutonomyManager> _lazy = new Lazy<AutonomyManager>(() => new AutonomyManager());

	public static AutonomyManager Instance => _lazy.Value;

	private AutonomyManager()
	{
	}

	public (InteractionToInject interactionToInject, ulong skinGUID, ulong otherCharacterGUID, AutonomyRule autonomyRule) GetWeightedRandomizedAutonomyRuleInteraction(AssetCharacter character)
	{
		ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(character, canCheckLastFrequentedLot: false);
		if (lotForCharacter == 0L)
		{
			Result<ItemIDAndSlot>.Fail("Target lot null for character " + character.Data.FullName);
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotForCharacter);
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("MendatoryRules", "GetWeightedRandomizedAutonomyRuleInteraction", 25, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		(InteractionToInject, ulong, ulong, AutonomyRule) weightedRandomizedAutonomyRuleInteraction = GetWeightedRandomizedAutonomyRuleInteraction(character, lotByGUID, GetScoreFilter.OnlyMandatoryRules);
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		if (weightedRandomizedAutonomyRuleInteraction.Item1 != null)
		{
			return weightedRandomizedAutonomyRuleInteraction;
		}
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("IdleRules", "GetWeightedRandomizedAutonomyRuleInteraction", 32, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		weightedRandomizedAutonomyRuleInteraction = GetWeightedRandomizedAutonomyRuleInteraction(character, lotByGUID, GetScoreFilter.OnlyIdle);
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		return weightedRandomizedAutonomyRuleInteraction;
	}

	private (InteractionToInject interactionToInject, ulong skinGUID, ulong otherCharacterGUID, AutonomyRule autonomyRule) GetWeightedRandomizedAutonomyRuleInteraction(AssetCharacter character, AssetLot targetLot, GetScoreFilter filter)
	{
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("GetWeighted-GetAllPossibleScoredBasedAutonomousInteractions", "GetWeightedRandomizedAutonomyRuleInteraction", 41, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		List<GetAllPossibleScoredBasedAutonomousInteractionsResult> allPossibleScoredBasedAutonomousInteractions = GetAllPossibleScoredBasedAutonomousInteractions(character, targetLot, filter);
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		if (allPossibleScoredBasedAutonomousInteractions.Count == 0)
		{
			return (interactionToInject: null, skinGUID: 0uL, otherCharacterGUID: 0uL, autonomyRule: null);
		}
		List<int> list = new List<int>();
		int numberOfBestAutonomyRulesToRandomizeFrom = Settings.Get<Autonomy>().NumberOfBestAutonomyRulesToRandomizeFrom;
		List<(ScoreBasedIdleAutonomyRule, int, ulong, ulong)> list2 = new List<(ScoreBasedIdleAutonomyRule, int, ulong, ulong)>();
		int accumulatedScore = allPossibleScoredBasedAutonomousInteractions[0].AccumulatedScore;
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("GetWeighted-Getting best autonomy rules based on score and usable Item Slot", "GetWeightedRandomizedAutonomyRuleInteraction", 53, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		for (int i = 0; i < allPossibleScoredBasedAutonomousInteractions.Count && (allPossibleScoredBasedAutonomousInteractions[i].AccumulatedScore > accumulatedScore || list2.Count < numberOfBestAutonomyRulesToRandomizeFrom); i++)
		{
			UpdateCharacterAutonomy.TotalRuleChecked = i + 1;
			UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.Reset();
			UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.Start(allPossibleScoredBasedAutonomousInteractions[i].AutonomyRule.DisplayName, "GetWeightedRandomizedAutonomyRuleInteraction", 62, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
			if (allPossibleScoredBasedAutonomousInteractions[i].ItemFinderParams.ItemFinderRule != 0L)
			{
				int num = -1;
				if (targetLot != null)
				{
					list.Clear();
					UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.Start("ItemFinderRuleEvaluation", "GetWeightedRandomizedAutonomyRuleInteraction", 73, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("GetWeighted-GetItemsMatchingItemFinderRuleInLot", "GetWeightedRandomizedAutonomyRuleInteraction", 74, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
					ItemFinderRule itemRuleByGUID = Settings.Get<ItemFinderRules>().GetItemRuleByGUID(allPossibleScoredBasedAutonomousInteractions[i].ItemFinderParams.ItemFinderRule);
					if (itemRuleByGUID != null && itemRuleByGUID.ItemFinderSubRules != null)
					{
						ItemFinderRuleManager.Instance.GetItemsMatchingItemFinderRuleInLot(itemRuleByGUID, targetLot, list);
					}
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
					UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.StopOneLevel();
					for (int j = 0; j < list.Count; j++)
					{
						UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("GetWeighted-CheckUsabilityRulesForItems", "GetWeightedRandomizedAutonomyRuleInteraction", 87, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
						UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.Start("CheckUsabilityRulesForItems", "GetWeightedRandomizedAutonomyRuleInteraction", 88, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
						List<InteractionUsabilityRule> faillingInteractionUsabilityRule = InteractionManager.Instance.GetFaillingInteractionUsabilityRule(allPossibleScoredBasedAutonomousInteractions[i].InteractionUnit, list[j], -1, character.GUID, allPossibleScoredBasedAutonomousInteractions[i].OtherCharacterGUID, targetLot.GUID, returnOnFirstFailedRule: true);
						UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
						UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.StopOneLevel();
						if (faillingInteractionUsabilityRule.Count == 0)
						{
							num = list[j];
							break;
						}
					}
				}
				if (num == -1)
				{
					continue;
				}
				UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.Start("GetNearestUsableItemSlot", "GetWeightedRandomizedAutonomyRuleInteraction", 119, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
				UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("GetWeighted-GetNearestUsableItemSlot", "GetWeightedRandomizedAutonomyRuleInteraction", 120, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
				Result<ItemIDAndSlot> nearestUsableItemSlot = ItemSlotManager.Instance.GetNearestUsableItemSlot(new int[1] { num }, allPossibleScoredBasedAutonomousInteractions[i].ItemFinderParams);
				UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
				UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.StopOneLevel();
				if (UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler != null && UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler.GetTotalMilliseconds() > 0.05f)
				{
					UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.StopOneLevel();
					UpdateCharacterAutonomy.AutonomyItemFinderRuleLogBuilder?.Append($"Item finder rule evaluation for autonomy rule {allPossibleScoredBasedAutonomousInteractions[i].AutonomyRule.DisplayName} checked {list.Count} items.\n");
					UpdateCharacterAutonomy.AutonomyItemFinderRuleLogBuilder?.Append(UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler.GetFormattedResults(includeCallingFunctionNames: false, includeURLs: false));
					UpdateCharacterAutonomy.AutonomyItemFinderRuleLogBuilder?.Append("\n--------\n\n");
					UpdateCharacterAutonomy.MostExpensiveItemFinderRuleEvaluationTime = Math.Max(UpdateCharacterAutonomy.MostExpensiveItemFinderRuleEvaluationTime, UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler.GetTotalMilliseconds());
				}
				if (nearestUsableItemSlot.Failure)
				{
					continue;
				}
			}
			list2.Add((allPossibleScoredBasedAutonomousInteractions[i].AutonomyRule, allPossibleScoredBasedAutonomousInteractions[i].AccumulatedScore, allPossibleScoredBasedAutonomousInteractions[i].SkinGUID, allPossibleScoredBasedAutonomousInteractions[i].OtherCharacterGUID));
		}
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		UpdateCharacterAutonomy.GetAutonomyLogBuilder?.Append($"bestValidRules:{list2.Count}, ");
		if (list2.Count == 0)
		{
			Logger<AutonomyManager>.GetLogger()?.LogCharacter(character, $"No valid autonomy rule found in the {allPossibleScoredBasedAutonomousInteractions.Count} rules after checking for usable item slots. Returning null.", "GetWeightedRandomizedAutonomyRuleInteraction", 152, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
			return (interactionToInject: null, skinGUID: 0uL, otherCharacterGUID: 0uL, autonomyRule: null);
		}
		int index = UnityEngine.Random.Range(0, list2.Count);
		if (Settings.Get<Loggers>().LogAutonomyManager)
		{
			string text = ((list2[index].Item4 == 0L) ? "None" : AssetManager.Instance.GetCharacter(list2[index].Item4)?.Data.FullName);
			Logger<AutonomyManager>.GetLogger()?.LogCharacter(character, "Rule chosen: " + list2[index].Item1.DisplayName + " with other character: " + text, "GetWeightedRandomizedAutonomyRuleInteraction", 161, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		}
		return (interactionToInject: list2[index].Item1.InteractionToInject, skinGUID: list2[index].Item3, otherCharacterGUID: list2[index].Item4, autonomyRule: list2[index].Item1);
	}

	public List<AssetCharacter> GetPossibleCharactersForInteractionToInject(AssetCharacter character, InteractionToInject interactionToInject, ulong lotGUID)
	{
		if (interactionToInject.TargetOtherCharacter == TargetOtherCharacterOfInjectedInteraction.None)
		{
			return null;
		}
		AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(character);
		List<AssetCharacter> list = null;
		list = ((householdOfCharacter == null) ? new List<AssetCharacter>(0) : householdOfCharacter.Data.Characters.Select((ulong characterGUID) => AssetManager.Instance.GetCharacter(characterGUID)).ToList());
		List<AssetCharacter> list2 = new List<AssetCharacter>();
		List<AssetCharacter> obj = ((interactionToInject.TargetOtherCharacter == TargetOtherCharacterOfInjectedInteraction.ClosestCharacterInHousehold) ? list : CharacterManager.Instance.Characters.ToList());
		ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(character, canCheckLastFrequentedLot: false);
		foreach (AssetCharacter item2 in obj)
		{
			ulong lotForCharacter2 = CharacterManager.Instance.GetLotForCharacter(item2, canCheckLastFrequentedLot: false);
			if ((interactionToInject.TargetOtherCharacter == TargetOtherCharacterOfInjectedInteraction.ClosestCharacterInLot && lotForCharacter != lotForCharacter2) || item2.GUID == character.GUID || item2.IsDummy || item2.Data.IsDeadOrTakenAway || !item2.IsVisualLoaded)
			{
				continue;
			}
			if (interactionToInject.OtherCharacterRequirements != null && interactionToInject.OtherCharacterRequirements.Length != 0)
			{
				bool flag = true;
				ContextRequirement[] otherCharacterRequirements = interactionToInject.OtherCharacterRequirements;
				foreach (ContextRequirement requirement in otherCharacterRequirements)
				{
					if (!ContextEvaluationManager.Instance.Evaluate(requirement, new ContextData
					{
						CharacterGUID = item2.GUID,
						OtherCharacterGUID = character.GUID,
						LotGUID = lotGUID
					}))
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			list2.Add(item2);
		}
		foreach (SocialGroup allSocialGroup in SocialGroupManager.Instance.GetAllSocialGroups())
		{
			if (allSocialGroup.CharactersInGroup.Count < 2)
			{
				continue;
			}
			foreach (ulong item3 in allSocialGroup.CharactersInGroup)
			{
				list2.Remove(AssetManager.Instance.GetCharacter(item3));
			}
		}
		List<(AssetCharacter, float)> list3 = new List<(AssetCharacter, float)>();
		foreach (AssetCharacter item4 in list2)
		{
			float item = Vector3.Distance(character.Data.Position, item4.Data.Position);
			list3.Add((item4, item));
		}
		return (list3 = list3.OrderBy(((AssetCharacter, float) x) => x.Item2).ToList()).Select(((AssetCharacter, float) x) => x.Item1).ToList();
	}

	public List<GetAllPossibleScoredBasedAutonomousInteractionsResult> GetAllPossibleScoredBasedAutonomousInteractions(AssetCharacter character, AssetLot targetLot, GetScoreFilter filter)
	{
		ScoreBasedIdleAutonomyRule[] scoreBasedIdleAutonomyRules = Settings.Get<Autonomy>().ScoreBasedIdleAutonomyRules;
		List<GetAllPossibleScoredBasedAutonomousInteractionsResult> list = new List<GetAllPossibleScoredBasedAutonomousInteractionsResult>();
		bool logAutonomyManager = Settings.Get<Loggers>().LogAutonomyManager;
		List<(string, string)> list2 = new List<(string, string)>();
		List<string> list3 = new List<string>();
		List<(string, string)> list4 = new List<(string, string)>();
		List<(string, float)> list5 = new List<(string, float)>();
		List<string> list6 = new List<string>();
		ulong lotGUID = targetLot?.GUID ?? 0;
		ScoreBasedIdleAutonomyRule[] array = scoreBasedIdleAutonomyRules;
		foreach (ScoreBasedIdleAutonomyRule scoreBasedIdleAutonomyRule in array)
		{
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(scoreBasedIdleAutonomyRule.InteractionToInject.InjectedInteraction);
			if (interactionByGUID == null)
			{
				if (logAutonomyManager)
				{
					list2.Add((scoreBasedIdleAutonomyRule.DisplayName, "No interaction found"));
				}
				continue;
			}
			if (scoreBasedIdleAutonomyRule.AlwaysChooseThisRuleIfRequirementsAreMet || (scoreBasedIdleAutonomyRule.AlwaysChooseThisRuleIfCharacterHasTags && CharacterHasAtLeastOneAutonomyTag(character, scoreBasedIdleAutonomyRule.AutonomyTagsForPriority)))
			{
				if (filter == GetScoreFilter.OnlyIdle)
				{
					continue;
				}
			}
			else if (filter == GetScoreFilter.OnlyMandatoryRules)
			{
				continue;
			}
			UpdateCharacterAutonomy.AutonomyRule2Profiler?.Reset();
			UpdateCharacterAutonomy.AutonomyRule2Profiler?.Start(scoreBasedIdleAutonomyRule.DisplayName, "GetAllPossibleScoredBasedAutonomousInteractions", 278, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
			UpdateCharacterAutonomy.AutonomyRule2Profiler?.Start("character requirements evaluation", "GetAllPossibleScoredBasedAutonomousInteractions", 280, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
			if (!CharacterManager.Instance.CharacterHasCharacterRequirement(character.GUID, interactionByGUID.CharacterRequirement))
			{
				if (logAutonomyManager)
				{
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("AllPossibleScored-Logging", "GetAllPossibleScoredBasedAutonomousInteractions", 286, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
					list2.Add((scoreBasedIdleAutonomyRule.DisplayName, "Character requirements not met"));
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
				}
				UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
				UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
				continue;
			}
			UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
			ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(interactionByGUID.ActionGUID);
			int num = scoreBasedIdleAutonomyRule.Score;
			if (scoreBasedIdleAutonomyRule.ContextRequirements != null)
			{
				UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("AllPossibleScored-AutonomyRuleContextRequirements Evaluation", "GetAllPossibleScoredBasedAutonomousInteractions", 302, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
				UpdateCharacterAutonomy.AutonomyRule2Profiler?.Start("ContextRequirementsEvaluation", "GetAllPossibleScoredBasedAutonomousInteractions", 303, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
				LogStringBuilder logStringBuilder = null;
				if (Settings.Get<Loggers>().LogAutonomyManager || Settings.Get<Loggers>().LogCharacterAutonomyUpdates)
				{
					logStringBuilder = new LogStringBuilder();
				}
				if (!ContextEvaluationManager.Instance.Evaluate(scoreBasedIdleAutonomyRule.ContextRequirements, new ContextData
				{
					CharacterGUID = character.GUID,
					LotGUID = lotGUID,
					LogStringBuilder = logStringBuilder
				}))
				{
					if (logAutonomyManager)
					{
						list2.Add((scoreBasedIdleAutonomyRule.DisplayName, (logStringBuilder != null) ? logStringBuilder.ToString() : "Context requirements not met"));
					}
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
					UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
					UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
					continue;
				}
				UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
				UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
			}
			ulong num2 = 0uL;
			if (scoreBasedIdleAutonomyRule.InteractionToInject.TargetOtherCharacter != TargetOtherCharacterOfInjectedInteraction.None)
			{
				List<AssetCharacter> possibleCharactersForInteractionToInject = GetPossibleCharactersForInteractionToInject(character, scoreBasedIdleAutonomyRule.InteractionToInject, lotGUID);
				if (possibleCharactersForInteractionToInject.Count > 0)
				{
					num2 = possibleCharactersForInteractionToInject[0].GUID;
				}
				if (num2 == 0L)
				{
					if (logAutonomyManager)
					{
						list3.Add(scoreBasedIdleAutonomyRule.DisplayName);
					}
					continue;
				}
				UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("AllPossibleScored-CheckCharacterUsabilityRulesForInteraction", "GetAllPossibleScoredBasedAutonomousInteractions", 344, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
				UpdateCharacterAutonomy.AutonomyRule2Profiler?.Start("CheckCharacterUsabilityRulesForInteraction", "GetAllPossibleScoredBasedAutonomousInteractions", 345, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
				List<InteractionUsabilityRule> faillingInteractionUsabilityRule = InteractionManager.Instance.GetFaillingInteractionUsabilityRule(interactionByGUID, 0, -1, character.GUID, num2, lotGUID, returnOnFirstFailedRule: true);
				if (faillingInteractionUsabilityRule.Count != 0)
				{
					if (logAutonomyManager)
					{
						UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("AllPossibleScored-Logging", "GetAllPossibleScoredBasedAutonomousInteractions", 352, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
						string text = string.Join(", ", faillingInteractionUsabilityRule.Select((InteractionUsabilityRule x) => x.ToString()).ToArray());
						list4.Add((scoreBasedIdleAutonomyRule.DisplayName, "Failed on character usability rule: " + text));
						UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
					}
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
					UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
					UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
					continue;
				}
				UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
				UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
			}
			ulong num3 = 0uL;
			Skins skins = Settings.Get<Skins>();
			if (interactionByGUID.SkinnedInteractionType == SkinnedInteractionTypes.PickRandomSkinType)
			{
				num3 = skins.GetRandomSkinByType(interactionByGUID.ItemSkinType);
			}
			else if (interactionByGUID.SkinnedInteractionType == SkinnedInteractionTypes.PickRandomSkinTypeOfSkillAtHighestLevel)
			{
				num3 = skins.GetRandomHighestLevelSkinOfTypeBySkill(interactionByGUID.ItemSkinType, interactionByGUID.SkinSkillRequirementProperty, character.GUID);
			}
			else if (interactionByGUID.SkinnedInteractionType == SkinnedInteractionTypes.InjectSkin)
			{
				num3 = interactionByGUID.ItemSkinGUID;
			}
			else if (interactionByGUID.SkinnedInteractionType == SkinnedInteractionTypes.PickRandomKnownSkinOfType)
			{
				List<Skin> usableKnownSkins = ItemManager.Instance.GetUsableKnownSkins(character, interactionByGUID.ItemSkinType, returnRandomAndFirstOneOnly: true);
				if (usableKnownSkins.Count == 0)
				{
					UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
					list4.Add((scoreBasedIdleAutonomyRule.DisplayName, $"Failed on character usability rule: No known skin of type {interactionByGUID.ItemSkinType} is usable"));
					continue;
				}
				num3 = usableKnownSkins[0].GUID;
			}
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("AllPossibleScored-CreateItemFinderParams", "GetAllPossibleScoredBasedAutonomousInteractions", 394, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
			ItemFinderRuleManager.ItemFinderFunctionParam itemFinderFunctionParam = ItemFinderRuleManager.ItemFinderFunctionParam.ReturnOnFirstItemSlotFound | ItemFinderRuleManager.ItemFinderFunctionParam.ShuffleItems;
			var (itemFinderParams, navigateToFirstActionWithItemFinderResult) = ItemFinderRuleManager.Instance.CreateItemFinderParams(actionByGUID, character, num3, itemFinderFunctionParam);
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
			if (navigateToFirstActionWithItemFinderResult != ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.Found && navigateToFirstActionWithItemFinderResult != ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.ActionRequiresNoItemFinder)
			{
				UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
				continue;
			}
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("AllPossibleScored-EvaluateScoreModifiers", "GetAllPossibleScoredBasedAutonomousInteractions", 411, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
			UpdateCharacterAutonomy.AutonomyRule2Profiler?.Start("EvaluateScoreModifiers", "GetAllPossibleScoredBasedAutonomousInteractions", 412, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
			if (scoreBasedIdleAutonomyRule.ScoreModifiers != null)
			{
				ScoreModifier[] scoreModifiers = scoreBasedIdleAutonomyRule.ScoreModifiers;
				foreach (ScoreModifier scoreModifier in scoreModifiers)
				{
					if (scoreModifier.IsMultipliedByContextRequirementValue)
					{
						float num5 = ContextEvaluationManager.Instance.EvaluateFloat(scoreModifier.ContextRequirement, new ContextData
						{
							CharacterGUID = character.GUID,
							LotGUID = lotGUID
						});
						float num6 = (float)scoreModifier.Modifier * num5;
						num += (int)num6;
					}
					else if (ContextEvaluationManager.Instance.Evaluate(scoreModifier.ContextRequirement, new ContextData
					{
						CharacterGUID = character.GUID,
						LotGUID = lotGUID
					}))
					{
						num += scoreModifier.Modifier;
					}
				}
			}
			UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
			if (num > 0)
			{
				GetAllPossibleScoredBasedAutonomousInteractionsResult item = new GetAllPossibleScoredBasedAutonomousInteractionsResult
				{
					AutonomyRule = scoreBasedIdleAutonomyRule,
					AccumulatedScore = num,
					SkinGUID = num3,
					OtherCharacterGUID = num2,
					ItemFinderParams = itemFinderParams,
					InteractionUnit = interactionByGUID
				};
				list.Add(item);
				list5.Add((scoreBasedIdleAutonomyRule.DisplayName, num));
			}
			else
			{
				list6.Add(scoreBasedIdleAutonomyRule.DisplayName);
			}
			UpdateCharacterAutonomy.AutonomyRule2Profiler?.StopOneLevel();
			if (UpdateCharacterAutonomy.AutonomyRule2Profiler != null && UpdateCharacterAutonomy.AutonomyRule2Profiler.GetTotalMilliseconds() > 0.05f)
			{
				UpdateCharacterAutonomy.AutonomyRuleLogBuilder?.Append(UpdateCharacterAutonomy.AutonomyRule2Profiler.GetFormattedResults(includeCallingFunctionNames: false, includeURLs: false));
				UpdateCharacterAutonomy.AutonomyRuleLogBuilder?.Append("\n--------\n\n");
				UpdateCharacterAutonomy.MostExpensiveFirstPassRuleEvaluationTime = Math.Max(UpdateCharacterAutonomy.MostExpensiveFirstPassRuleEvaluationTime, UpdateCharacterAutonomy.AutonomyRule2Profiler.GetTotalMilliseconds());
			}
		}
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("AllPossibleScored-Sorting", "GetAllPossibleScoredBasedAutonomousInteractions", 464, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		list.Sort((GetAllPossibleScoredBasedAutonomousInteractionsResult x, GetAllPossibleScoredBasedAutonomousInteractionsResult y) => y.AccumulatedScore.CompareTo(x.AccumulatedScore));
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("AllPossibleScored-Logging", "GetAllPossibleScoredBasedAutonomousInteractions", 468, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		if (logAutonomyManager)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Logger<AutonomyManager>.GetLogger()?.LogCharacter(character, $"{filter} at {ParaTime.TotalMinutes}", "GetAllPossibleScoredBasedAutonomousInteractions", 472, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
			List<string> list7 = list2.Select(GetLogText).ToList();
			List<string> list8 = new List<string>();
			int num7 = 15000;
			for (int num8 = 0; num8 < list7.Count; num8++)
			{
				if (stringBuilder.Length + list7[num8].Length > num7)
				{
					list8.Add(stringBuilder.ToString());
					stringBuilder.Clear();
				}
				stringBuilder.AppendLine(list7[num8]);
			}
			if (stringBuilder.Length > 0)
			{
				list8.Add(stringBuilder.ToString());
				stringBuilder.Clear();
			}
			for (int num9 = 0; num9 < list8.Count; num9++)
			{
				Logger<AutonomyManager>.GetLogger()?.LogCharacter(character, $"Rules that didn't meet basic requirements Part {num9 + 1}/{list8.Count}:\n{list8[num9]}", "GetAllPossibleScoredBasedAutonomousInteractions", 496, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
			}
			stringBuilder.AppendLine($"Rules with no possible character for interaction ({list3.Count}):\n" + string.Join("\n", list3.Select((string displayName) => "- <color=#dddddd>" + displayName + "</color>").ToArray()));
			stringBuilder.AppendLine("\n-----------------------------\n");
			stringBuilder.AppendLine($"Rules that failed Usability Check ({list4.Count}):\n" + string.Join("\n", list4.Select(GetLogText).ToArray()));
			stringBuilder.AppendLine("\n-----------------------------\n");
			stringBuilder.AppendLine($"Rules with scores ({list5.Count}):\n" + string.Join("\n", list5.Select<(string, float), string>(((string DisplayName, float Score) tuple2) => $"- <color=#dddddd>{tuple2.DisplayName}</color>: {tuple2.Score}").ToArray()));
			stringBuilder.AppendLine("\n-----------------------------\n");
			stringBuilder.AppendLine($"Rules with no score ({list6.Count}):\n" + string.Join("\n", list6.Select((string displayName) => "- <color=#dddddd>" + displayName + "</color>").ToArray()));
			Logger<AutonomyManager>.GetLogger()?.LogCharacter(character, stringBuilder.ToString(), "GetAllPossibleScoredBasedAutonomousInteractions", 507, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		}
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
		return list;
	}

	private string GetLogText((string displayName, string reason) tuple)
	{
		return "- <color=#dddddd>" + tuple.displayName + "</color>: " + tuple.reason;
	}

	public void ShowNotificationIfAutonomyRuleAllowsIt(AssetCharacter character, AutonomyRule autonomyRule, bool hasLeftSocialGroup)
	{
		if (autonomyRule.Notification != 0L)
		{
			bool flag = false;
			if ((!character.IsInHousehold) ? (autonomyRule.NotificationForNPCAppears == ShowNotificationForAutonomy.Always || (autonomyRule.NotificationForNPCAppears == ShowNotificationForAutonomy.OnlyWhenLeavingSocialGroup && hasLeftSocialGroup)) : (autonomyRule.NotificationForHouseholdCharacterAppears == ShowNotificationForAutonomy.Always || (autonomyRule.NotificationForHouseholdCharacterAppears == ShowNotificationForAutonomy.OnlyWhenLeavingSocialGroup && hasLeftSocialGroup)))
			{
				NotificationManager.Instance.ShowNotification(new NotificationData
				{
					CharacterGUIDs = new ulong[1] { character.GUID },
					NotificationGUID = autonomyRule.Notification
				}, ignoreNonHouseholdCharacters: false);
			}
		}
	}

	public UlongAndGuid[] GetCurrentCharacterAutonomyTags(AssetCharacter character)
	{
		List<UlongAndGuid> list = new List<UlongAndGuid>();
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, character.Data.CurrentOccupationIndex);
		if (occupationByIndex != null && occupationByIndex.AutonomyTags != null)
		{
			UlongAndGuid[] autonomyTags = occupationByIndex.AutonomyTags;
			foreach (UlongAndGuid item in autonomyTags)
			{
				list.AddUnique(item);
			}
		}
		TownAutonomyRule townAutonomyRuleByGUID = Settings.Get<Autonomy>().GetTownAutonomyRuleByGUID(character.Data.CurrentTownAutonomyRule);
		if (townAutonomyRuleByGUID != null && townAutonomyRuleByGUID.IdleAutonomyTags != null)
		{
			UlongAndGuid[] autonomyTags = townAutonomyRuleByGUID.IdleAutonomyTags;
			foreach (UlongAndGuid item2 in autonomyTags)
			{
				list.AddUnique(item2);
			}
		}
		if (!character.IsInHousehold)
		{
			List<UlongAndGuid> list2 = new List<UlongAndGuid>();
			foreach (UlongAndGuid item4 in list)
			{
				if (item4 != Settings.Get<Autonomy>().WorkAutonomyTags)
				{
					continue;
				}
				for (int j = 0; j < character.Data.Occupations.Count; j++)
				{
					(bool, bool) tuple = OccupationsManager.Instance.CheckIfInSchedule(character, j, ParaTime.DayOfWeek, ParaTime.MinutesOfDay);
					if (tuple.Item1 && tuple.Item2)
					{
						Occupation occupationByIndex2 = OccupationsManager.Instance.GetOccupationByIndex(character, j);
						if (occupationByIndex2.AutonomyTags != null)
						{
							list2.AddRangeUnique(occupationByIndex2.AutonomyTags);
						}
						break;
					}
				}
				break;
			}
			list.AddRange(list2);
		}
		if (character.Data.TownAutonomyForcedOccupation != -1)
		{
			Occupation occupationByIndex3 = OccupationsManager.Instance.GetOccupationByIndex(character, character.Data.TownAutonomyForcedOccupation);
			if (occupationByIndex3 != null && occupationByIndex3.AutonomyTags != null)
			{
				UlongAndGuid[] autonomyTags = occupationByIndex3.AutonomyTags;
				foreach (UlongAndGuid item3 in autonomyTags)
				{
					list.AddUnique(item3);
				}
			}
		}
		return list.ToArray();
	}

	public bool CharacterHasAtLeastOneAutonomyTag(AssetCharacter character, UlongAndGuid[] tags)
	{
		if (tags == null)
		{
			return true;
		}
		UlongAndGuid[] currentCharacterAutonomyTags = GetCurrentCharacterAutonomyTags(character);
		foreach (UlongAndGuid ulongAndGuid in currentCharacterAutonomyTags)
		{
			foreach (UlongAndGuid ulongAndGuid2 in tags)
			{
				if (ulongAndGuid == ulongAndGuid2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public ActionChainingAutonomy FindTriggeringActionChainingAutonomy(ulong currentAction, ulong characterGuid, List<ulong> actionsToIgnore)
	{
		ActionChainingAutonomy[] actionChainingAutonomies = Settings.Get<Autonomy>().ActionChainingAutonomies;
		if (actionChainingAutonomies == null || actionChainingAutonomies.Length == 0)
		{
			return null;
		}
		ContextData data = new ContextData
		{
			CharacterGUID = characterGuid
		};
		ActionChainingAutonomy[] array = actionChainingAutonomies;
		foreach (ActionChainingAutonomy actionChainingAutonomy in array)
		{
			if (actionChainingAutonomy.TriggeringActionGUID != currentAction || actionsToIgnore.Contains(actionChainingAutonomy.ActionToInject) || !ContextEvaluationManager.Instance.Evaluate(actionChainingAutonomy.ContextRequirements, data))
			{
				continue;
			}
			ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(actionChainingAutonomy.ActionToInject);
			if (actionByGUID == null)
			{
				continue;
			}
			if (actionByGUID.ItemFinderRule != 0L)
			{
				AssetCharacter character = AssetManager.Instance.GetCharacter(characterGuid);
				List<ulong> lots = new List<ulong> { CharacterManager.Instance.GetLotForCharacter(character) };
				List<int> itemsMatchingItemFinderRule = ItemFinderRuleManager.Instance.GetItemsMatchingItemFinderRule(actionByGUID.ItemFinderRule, lots);
				if (itemsMatchingItemFinderRule == null || itemsMatchingItemFinderRule.Count == 0)
				{
					continue;
				}
			}
			return actionChainingAutonomy;
		}
		return null;
	}

	public void SetTownAutonomyWalkDone(AssetCharacter character)
	{
		AssetCharacterData data = character.Data;
		if (data.CurrentTownAutonomyDurationBasedOnWorkSchedule)
		{
			float num = ParaTime.TotalMinutes;
			for (int i = 0; i < character.Data.Occupations.Count; i++)
			{
				if (character.Data.Occupations[i].IsActive)
				{
					(ScheduleDaysOfWeek, OccupiedHours) scheduleModifiedWithExtras = OccupationsManager.Instance.GetScheduleModifiedWithExtras(character, i);
					num = scheduleModifiedWithExtras.Item2.StartTime + scheduleModifiedWithExtras.Item2.Duration;
				}
			}
			data.EndOfCurrentTownAutonomyAction = ParaTime.TotalMinutes + num - ParaTime.MinutesOfDay;
		}
		else
		{
			int num2 = Mathf.FloorToInt(ParaTime.TotalMinutes / 1440f) * 1440;
			float min = (float)num2 + 0f;
			float num3 = (float)num2 + 1440f;
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(data.CurrentTownAutonomyTargetLot);
			if (lotByGUID != null)
			{
				ulong lotTypeGUID = lotByGUID.Data.LotTypeGUID;
				LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(lotTypeGUID);
				if (lotTypeByGUID != null)
				{
					min = (float)num2 + lotTypeByGUID.OpeningHoursStart;
					num3 = ((!(lotTypeByGUID.OpeningHoursEnd < lotTypeByGUID.OpeningHoursStart)) ? ((float)num2 + lotTypeByGUID.OpeningHoursEnd) : ((float)(num2 + 1440) + lotTypeByGUID.OpeningHoursEnd));
				}
				if (lotByGUID.ImpostorObject != null)
				{
					character.IsInImpostorLot = true;
				}
			}
			data.EndOfCurrentTownAutonomyAction = Mathf.Clamp(ParaTime.TotalMinutes + data.CurrentTownAutonomyDuration, min, num3 + (float)UnityEngine.Random.Range(-10, 10));
		}
		if (data.TownAutonomyDestinationState == TownAutonomyDestinationState.HeadingOutOfTown)
		{
			data.TownAutonomyDestinationState = TownAutonomyDestinationState.OutOfTown;
		}
		else
		{
			data.TownAutonomyDestinationState = TownAutonomyDestinationState.Idle;
		}
		Logger<AutonomyManager>.GetLogger()?.LogCharacter(character, $"Completed Town Autonomy Walk, setting destination state to {data.TownAutonomyDestinationState}", "SetTownAutonomyWalkDone", 714, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		PathfindingManager.Instance.Unstuck(character);
	}

	public void InjectTownAutonomyToCharacter(AssetCharacter characterAsset, ulong ruleGUID, ulong lotGUID, ulong characterHouseholdGUID, bool onlyDoInjection = false, bool forceUseFrontSegment = false)
	{
		Autonomy autonomy = Settings.Get<Autonomy>();
		AssetCharacterData data = characterAsset.Data;
		TownAutonomyRule townAutonomyRuleByGUID = autonomy.GetTownAutonomyRuleByGUID(ruleGUID);
		if (data.CurrentTownAutonomyRule != ruleGUID)
		{
			TownAutonomyRule townAutonomyRuleByGUID2 = autonomy.GetTownAutonomyRuleByGUID(data.CurrentTownAutonomyRule);
			TownAutonomyRule townAutonomyRuleByGUID3 = autonomy.GetTownAutonomyRuleByGUID(ruleGUID);
			if (townAutonomyRuleByGUID2 != null && townAutonomyRuleByGUID2.Outcomes != null)
			{
				TownAutonomyOutcome[] outcomes = townAutonomyRuleByGUID2.Outcomes;
				foreach (TownAutonomyOutcome townAutonomyOutcome in outcomes)
				{
					if (townAutonomyOutcome.Timing == ActionTiming.End)
					{
						OutcomeManager.Instance.ProcessOutcome(townAutonomyOutcome.Outcome, new OutcomeData
						{
							CharacterGUID = characterAsset.GUID
						});
					}
				}
			}
			if (townAutonomyRuleByGUID3 != null && townAutonomyRuleByGUID3.Outcomes != null)
			{
				TownAutonomyOutcome[] outcomes = townAutonomyRuleByGUID3.Outcomes;
				foreach (TownAutonomyOutcome townAutonomyOutcome2 in outcomes)
				{
					if (townAutonomyOutcome2.Timing == ActionTiming.Start)
					{
						OutcomeManager.Instance.ProcessOutcome(townAutonomyOutcome2.Outcome, new OutcomeData
						{
							CharacterGUID = characterAsset.GUID
						});
					}
				}
			}
		}
		data.TownAutonomyForcedOccupation = -1;
		data.EndOfCurrentTownAutonomyAction = 0f;
		data.CurrentTownAutonomyRule = ruleGUID;
		data.CurrentTownAutonomyTargetLot = lotGUID;
		data.CurrentTownAutonomyDuration = UnityEngine.Random.Range(townAutonomyRuleByGUID.StayDurationMin, townAutonomyRuleByGUID.StayDurationMax);
		data.CurrentTownAutonomyDurationBasedOnWorkSchedule = townAutonomyRuleByGUID.DurationIsBasedOnWorkSchedule;
		data.CurrentTownAutonomyDurationIsWhileLotLoadedAndOpen = townAutonomyRuleByGUID.DurationIsWhileLotLoadedAndOpen;
		data.CurrentTownAutonomyDurationIsBasedOnRequirement = townAutonomyRuleByGUID.DurationIsBasedOnRequirement;
		data.RequirementForCurrentTownAutonomyDuration = townAutonomyRuleByGUID.RequirementForDuration;
		data.CurrentTownAutonomyWalkPath.Clear();
		characterAsset.IsInImpostorLot = false;
		if (onlyDoInjection)
		{
			return;
		}
		bool flag = false;
		foreach (AssetCharacterTownAutonomyCooldowns townAutonomyCooldown in data.TownAutonomyCooldowns)
		{
			if (townAutonomyCooldown.RuleGUID == ruleGUID)
			{
				townAutonomyCooldown.Cooldown = ParaTime.TotalMinutes + townAutonomyRuleByGUID.Cooldown;
				flag = true;
				break;
			}
		}
		if (!flag && townAutonomyRuleByGUID.Cooldown > 0f)
		{
			data.TownAutonomyCooldowns.Add(new AssetCharacterTownAutonomyCooldowns
			{
				RuleGUID = ruleGUID,
				Cooldown = ParaTime.TotalMinutes + townAutonomyRuleByGUID.Cooldown
			});
		}
		if (ruleGUID == autonomy.TownAutonomyTakeWalkRule)
		{
			data.CurrentTownAutonomyTargetLot = 0uL;
			data.CurrentTownAutonomyTargetsAnImpostor = false;
			data.TownAutonomyDestinationState = TownAutonomyDestinationState.OnAWalkAroundTown;
			List<TownWaypoint> walkPathInClosestLoop = TownWaypointManager.Instance.GetWalkPathInClosestLoop(data.Position);
			data.CurrentTownAutonomyWalkPath = GetPath(walkPathInClosestLoop, data.Position, data.Position);
			Logger<AutonomyManager>.GetLogger()?.LogCharacter(characterAsset, "Start walking around town, with starting waypoint " + walkPathInClosestLoop[0].name + ", ending waypoint " + walkPathInClosestLoop[walkPathInClosestLoop.Count - 1].name, "InjectTownAutonomyToCharacter", 778, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		}
		else if (ruleGUID == autonomy.TownAutonomyGoToFakeHomeRule || townAutonomyRuleByGUID.IsGoingToFakeHome)
		{
			data.CurrentTownAutonomyTargetLot = 0uL;
			data.CurrentTownAutonomyTargetsAnImpostor = false;
			data.TownAutonomyDestinationState = TownAutonomyDestinationState.HeadingOutOfTown;
			Vector3 zero = Vector3.zero;
			UnityEngine.Random.InitState((int)(characterHouseholdGUID % int.MaxValue));
			TownWaypoint randomEntryPoint = TownWaypointManager.Instance.GetRandomEntryPoint();
			UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
			zero = ((!(randomEntryPoint != null)) ? data.Position : randomEntryPoint.transform.position);
			List<TownWaypoint> waypoints = TownWaypointManager.Instance.FindPath(data.Position, zero);
			data.CurrentTownAutonomyWalkPath = GetPath(waypoints, data.Position, zero);
			Logger<AutonomyManager>.GetLogger()?.LogCharacter(characterAsset, "Going to fake home, heading towards entry point " + randomEntryPoint.name, "InjectTownAutonomyToCharacter", 799, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		}
		else
		{
			data.TownAutonomyDestinationState = TownAutonomyDestinationState.HeadingToALot;
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotGUID);
			if (lotByGUID == null)
			{
				CharacterManager.Instance.ResetTownAutonomy(characterAsset);
				return;
			}
			data.CurrentTownAutonomyTargetsAnImpostor = lotByGUID.ImpostorObject != null;
			Vector3 pointToPathfindToForLot = GetPointToPathfindToForLot(characterAsset, lotGUID, townAutonomyRuleByGUID.TargetLotFrontSegment || forceUseFrontSegment);
			if (float.IsNaN(data.Position.x) || float.IsNaN(data.Position.y) || float.IsNaN(data.Position.z))
			{
				if (Application.isEditor)
				{
					Debug.LogError($"Character {characterAsset.Data.FullName} has invalid position {data.Position}. This can cause issues with pathfinding for town autonomy. Setting position to target position {pointToPathfindToForLot} to avoid this.");
				}
				data.Position = pointToPathfindToForLot;
			}
			List<TownWaypoint> waypoints2 = TownWaypointManager.Instance.FindPath(data.Position, pointToPathfindToForLot);
			data.CurrentTownAutonomyWalkPath = GetPath(waypoints2, data.Position, pointToPathfindToForLot);
			Logger<AutonomyManager>.GetLogger()?.LogCharacter(characterAsset, $"Going to lot {LotManager.Instance.GetLogDebugName(lotByGUID)}, heading towards position {pointToPathfindToForLot}", "InjectTownAutonomyToCharacter", 824, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AutonomyManager.cs");
		}
		if (data.CurrentTownAutonomyWalkPath != null && data.CurrentTownAutonomyWalkPath.Count > 0)
		{
			AssetCharacterTownAutonomyWalkPaths assetCharacterTownAutonomyWalkPaths = data.CurrentTownAutonomyWalkPath[data.CurrentTownAutonomyWalkPath.Count - 1];
			if (Vector3.Distance(assetCharacterTownAutonomyWalkPaths.To, Vector3.zero) < 0.01f)
			{
				Debug.LogError("Generated a town autonomy walk path with Vector3.zero as last position for character " + characterAsset.Data.FullName + " on rule " + townAutonomyRuleByGUID.DisplayName);
				if (assetCharacterTownAutonomyWalkPaths.ToWaypoint == 0L)
				{
					Debug.LogError($"No waypoint associated. Destination was {data.TownAutonomyDestinationState}");
				}
				else
				{
					Debug.LogError("Generated a town autonomy walk path with Vector3.zero as last position for character " + characterAsset.Data.FullName + " on rule " + townAutonomyRuleByGUID.DisplayName + " but with a waypoint... so maybe code is broken further up the chain?");
				}
			}
		}
		if (townAutonomyRuleByGUID.OutfitType == 0L && townAutonomyRuleByGUID.SpecificOutfit == 0L)
		{
			return;
		}
		if (townAutonomyRuleByGUID.OutfitType != 0L)
		{
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterAsset);
			OutfitLifeStage outfitLigeStageByLifeStage = Settings.Get<CharacterOutfits>().GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
			SaveDataCharacterOutfit saveDataCharacterOutfit = OutfitManager.Instance.GetRandomOutfitOfType(characterAsset, outfitLigeStageByLifeStage.GUID, townAutonomyRuleByGUID.OutfitType);
			if (saveDataCharacterOutfit == null)
			{
				Debug.LogError("Outfit for type was null");
				saveDataCharacterOutfit = OutfitManager.Instance.GetRandomOutfitOfTypeFromPremadeOutfits(characterAsset, outfitLigeStageByLifeStage.GUID, townAutonomyRuleByGUID.OutfitType, 0uL);
			}
			OutfitManager.Instance.ChangeCurrentOutfit(characterAsset, saveDataCharacterOutfit.GUID);
		}
		else if (townAutonomyRuleByGUID.SpecificOutfit != 0L)
		{
			AssetOutfit assetOfType = AssetManager.Instance.GetAssetOfType<AssetOutfit>(townAutonomyRuleByGUID.SpecificOutfit);
			OutfitManager.Instance.EquipPremadeOutfitTemporary(characterAsset, assetOfType);
		}
	}

	public Vector3 GetPointToPathfindToForLot(AssetCharacter character, ulong lotGUID, bool targetLotFrontSegment)
	{
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lotGUID);
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotGUID);
		(PathfindingManager.FindRandomPositionInLotResult, Vector3) tuple = PathfindingManager.Instance.FindRandomPositionInLot(character, lotByGUID, PathfindingManager.FindRandomPositionValidPositions.All | PathfindingManager.FindRandomPositionValidPositions.RandomPointInsideLotPerimeter);
		Vector3 vector = lotPerimeterZoneObjectByGUID.RandomPositionInZone();
		if (tuple.Item1 == PathfindingManager.FindRandomPositionInLotResult.Success)
		{
			vector = tuple.Item2;
		}
		LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(lotByGUID.Data.LotTypeGUID);
		Vector3 vector2 = vector;
		if (lotPerimeterZoneObjectByGUID.FrontSegmentIndex == -1)
		{
			lotPerimeterZoneObjectByGUID.FrontSegmentIndex = 0;
		}
		SegmentObject segment = lotPerimeterZoneObjectByGUID.Segments[lotPerimeterZoneObjectByGUID.FrontSegmentIndex].Segment;
		if (segment != null)
		{
			vector2 = segment.GetCenter();
		}
		if (targetLotFrontSegment)
		{
			vector = vector2;
		}
		else if (lotTypeByGUID != null && lotTypeByGUID.GenerateImpostor && lotByGUID.ImpostorObject != null && lotPerimeterZoneObjectByGUID.Segments.Count > 0)
		{
			if (lotByGUID.Data.ImpostorEntrancePosition != Vector3.zero)
			{
				vector = lotByGUID.Data.ImpostorEntrancePosition;
			}
			else
			{
				vector = vector2;
				vector = Vector3.Lerp(vector, lotPerimeterZoneObjectByGUID.AveragePosition, 0.2f);
			}
		}
		return PathfindingManager.Instance.GetClosestPositionOnNavMesh(vector).position;
	}

	public List<AssetCharacterTownAutonomyWalkPaths> GetPath(List<TownWaypoint> waypoints, Vector3 from, Vector3 to)
	{
		List<AssetCharacterTownAutonomyWalkPaths> list = new List<AssetCharacterTownAutonomyWalkPaths>();
		if (!SavedGameManager.Instance.CurrentSavedGame.IsTown || (waypoints.Count == 2 && waypoints[0] == waypoints[1]))
		{
			list.Add(new AssetCharacterTownAutonomyWalkPaths
			{
				From = from,
				To = to
			});
			return list;
		}
		for (int i = 0; i < waypoints.Count - 1; i++)
		{
			list.Add(new AssetCharacterTownAutonomyWalkPaths
			{
				From = waypoints[i].transform.position,
				To = waypoints[i + 1].transform.position,
				FromWaypoint = waypoints[i].GUID,
				ToWaypoint = waypoints[i + 1].GUID
			});
		}
		AssetCharacterTownAutonomyWalkPaths assetCharacterTownAutonomyWalkPaths = list[0];
		Vector3 vector = MathService.GetClosestPointOnSegment(from, assetCharacterTownAutonomyWalkPaths.From, assetCharacterTownAutonomyWalkPaths.To);
		assetCharacterTownAutonomyWalkPaths.ProgressStart = (assetCharacterTownAutonomyWalkPaths.Progress = Vector3.Distance(vector, assetCharacterTownAutonomyWalkPaths.From) / Vector3.Distance(assetCharacterTownAutonomyWalkPaths.From, assetCharacterTownAutonomyWalkPaths.To));
		AssetCharacterTownAutonomyWalkPaths assetCharacterTownAutonomyWalkPaths2 = list[list.Count - 1];
		Vector3 vector2 = MathService.GetClosestPointOnSegment(to, assetCharacterTownAutonomyWalkPaths2.From, assetCharacterTownAutonomyWalkPaths2.To);
		float progressTarget = Vector3.Distance(vector2, assetCharacterTownAutonomyWalkPaths2.From) / Vector3.Distance(assetCharacterTownAutonomyWalkPaths2.From, assetCharacterTownAutonomyWalkPaths2.To);
		assetCharacterTownAutonomyWalkPaths2.ProgressTarget = progressTarget;
		if (from != vector)
		{
			list.Insert(0, new AssetCharacterTownAutonomyWalkPaths
			{
				From = from,
				To = vector
			});
		}
		if (to != vector2)
		{
			list.Add(new AssetCharacterTownAutonomyWalkPaths
			{
				From = vector2,
				To = to
			});
		}
		return list;
	}

	public void CheckToFillLotByTeleportingNPCs(AssetLot lot)
	{
		if (lot == null)
		{
			return;
		}
		LotTypes lotTypes = Settings.Get<LotTypes>();
		if (lotTypes.PrintTeleportationToEnsurePresence)
		{
			Debug.Log("Checking to fill lot " + lot.GUID);
		}
		LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(lot.Data.LotTypeGUID);
		if (lotTypeByGUID != null)
		{
			Autonomy autonomy = Settings.Get<Autonomy>();
			TownAutonomyRule townAutonomyRuleByGUID = autonomy.GetTownAutonomyRuleByGUID(lotTypeByGUID.WorkTownAutonomyRuleToInject);
			TownAutonomyRule townAutonomyRuleByGUID2 = autonomy.GetTownAutonomyRuleByGUID(lotTypeByGUID.VisitorTownAutonomyRuleToInject);
			if (lotTypeByGUID.TeleportNPCsToEnsureWorkerPresence)
			{
				CheckHowManyNPCsAndTeleport(mustBeWorking: true, lot, lotTypeByGUID.MinWorkerAmountRandomRange.x, lotTypeByGUID.MinWorkerAmountRandomRange.y, townAutonomyRuleByGUID);
			}
			if (lotTypeByGUID.TeleportNPCsToEnsureVisitorPresence)
			{
				CheckHowManyNPCsAndTeleport(mustBeWorking: false, lot, lotTypeByGUID.MinVisitorAmountRandomRange.x, lotTypeByGUID.MinVisitorAmountRandomRange.y, townAutonomyRuleByGUID2);
			}
		}
	}

	private void CheckHowManyNPCsAndTeleport(bool mustBeWorking, AssetLot lot, int min, int max, TownAutonomyRule townAutonomyRule)
	{
		LotTypes lotTypes = Settings.Get<LotTypes>();
		Occupations occupations = Settings.Get<Occupations>();
		Autonomy autonomySetting = Settings.Get<Autonomy>();
		CharacterRequirements characterRequirementSetting = Settings.Get<CharacterRequirements>();
		int num = 0;
		int num2 = UnityEngine.Random.Range(min, max + 1);
		List<AssetCharacter> allNPCs = CharacterManager.Instance.GetAllNPCs();
		if (lotTypes.PrintTeleportationToEnsurePresence)
		{
			Debug.Log("Filling lot " + lot.GUID + " with " + num2 + " " + (mustBeWorking ? "workers" : "visitors"));
		}
		foreach (AssetCharacter item4 in allNPCs)
		{
			if (item4.Data.TownAutonomyDestinationState == TownAutonomyDestinationState.Idle)
			{
				if (lotTypes.PrintTeleportationToEnsurePresence)
				{
					Debug.Log("Trying to find " + (mustBeWorking ? "workers" : "visitors") + ": " + item4.Data.FullName + " not idle (walking?)");
				}
				continue;
			}
			if (item4.Data.CurrentTownAutonomyDurationBasedOnWorkSchedule != mustBeWorking)
			{
				if (lotTypes.PrintTeleportationToEnsurePresence)
				{
					Debug.Log("Trying to find " + (mustBeWorking ? "workers" : "visitors") + ": " + item4.Data.FullName + " is at work when we're looking for visitors, or vice versa");
				}
				continue;
			}
			if (CharacterManager.Instance.GetLotForCharacter(item4) != lot.GUID)
			{
				if (lotTypes.PrintTeleportationToEnsurePresence)
				{
					Debug.Log("Trying to find " + (mustBeWorking ? "workers" : "visitors") + ": " + item4.Data.FullName + " is not at the right lot");
				}
				continue;
			}
			num++;
			if (lotTypes.PrintTeleportationToEnsurePresence)
			{
				Debug.Log(item4.Data.FullName + " is at the lot being a " + (mustBeWorking ? "workers" : "visitors"));
			}
			if (num < num2)
			{
				continue;
			}
			if (lotTypes.PrintTeleportationToEnsurePresence)
			{
				Debug.Log("Found " + num + " " + (mustBeWorking ? "workers" : "visitors") + " already, which is more than enough");
			}
			return;
		}
		if (lotTypes.PrintTeleportationToEnsurePresence)
		{
			Debug.Log("Found " + num + " " + (mustBeWorking ? "workers" : "visitors") + " present");
		}
		num2 -= num;
		List<(AssetCharacter, int, int)> list = new List<(AssetCharacter, int, int)>();
		foreach (AssetCharacter item5 in allNPCs)
		{
			if (item5.IsVisualLoaded)
			{
				if (lotTypes.PrintTeleportationToEnsurePresence)
				{
					Debug.Log(item5.Data.FullName + " is visible");
				}
				continue;
			}
			if (item5.Data.IsDeadOrTakenAway)
			{
				if (lotTypes.PrintTeleportationToEnsurePresence)
				{
					Debug.Log(item5.Data.FullName + " is dead or taken away");
				}
				continue;
			}
			if (item5.IsThumbnailDummy)
			{
				if (lotTypes.PrintTeleportationToEnsurePresence)
				{
					Debug.Log(item5.Data.FullName + " is a thumbnail dummy");
				}
				continue;
			}
			if (!CharacterManager.Instance.CharacterHasCharacterRequirement(item5, lotTypes.CharacterRequirementForTeleportationToEnsurePresence))
			{
				if (lotTypes.PrintTeleportationToEnsurePresence)
				{
					Debug.Log(item5.Data.FullName + " does not meet the teleportation requirements");
				}
				continue;
			}
			if (item5.Data.CurrentTownAutonomyDurationBasedOnWorkSchedule)
			{
				if (lotTypes.PrintTeleportationToEnsurePresence)
				{
					Debug.Log(item5.Data.FullName + " is already at school or work");
				}
				continue;
			}
			int item = -1;
			if (mustBeWorking)
			{
				bool flag = false;
				for (int i = 0; i < item5.Data.Occupations.Count; i++)
				{
					if (!item5.Data.Occupations[i].IsActive)
					{
						continue;
					}
					Occupation occupationByGUID = occupations.GetOccupationByGUID(item5.Data.Occupations[i].Occupation);
					ulong[] companies = lot.Data.Companies;
					for (int j = 0; j < companies.Length; j++)
					{
						if (companies[j] == occupationByGUID.Company)
						{
							if (lotTypes.PrintTeleportationToEnsurePresence)
							{
								Debug.Log(item5.Data.FullName + " has an occupation at lot " + lot.GUID);
							}
							flag = true;
							item = i;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				if (!flag)
				{
					if (lotTypes.PrintTeleportationToEnsurePresence)
					{
						Debug.Log(item5.Data.FullName + " is not working at the lot and we're looking for workers");
					}
					continue;
				}
			}
			ContextData contextData = new ContextData
			{
				CharacterGUID = item5.GUID,
				LotGUID = lot.GUID
			};
			int item2 = GetScoreForOneRuleAndLot(item5.Data, townAutonomyRule, characterRequirementSetting, contextData, lot.Data.LotTypeGUID, autonomySetting).score;
			if (item2 > 0)
			{
				list.Add((item5, item2, item));
			}
			if (lotTypes.PrintTeleportationToEnsurePresence)
			{
				Debug.Log(item5.Data.FullName + " scored " + item2);
			}
		}
		list.Sort(((AssetCharacter, int, int) a, (AssetCharacter, int, int) b) => b.Item2.CompareTo(a.Item2));
		for (int num3 = 0; num3 < Mathf.Min(num2, list.Count); num3++)
		{
			AssetCharacter item3 = list[num3].Item1;
			CharacterManager.Instance.ResetTownAutonomy(item3);
			foreach (AssetCharacterDataInteraction item6 in item3.Data.CurrentInteractionsInQueue)
			{
				item6.State = AssetCharacterDataInteractionState.ToBeCanceled;
			}
			InjectTownAutonomyToCharacter(item3, townAutonomyRule.GUID, lot.GUID, 0uL, onlyDoInjection: true);
			item3.IsInImpostorLot = true;
			item3.WaitingToLoadInLot = lot.GUID;
			item3.Data.EndOfCurrentTownAutonomyAction = ParaTime.TotalMinutes + item3.Data.CurrentTownAutonomyDuration;
			item3.Data.TownAutonomyDestinationState = TownAutonomyDestinationState.Idle;
			if (mustBeWorking)
			{
				item3.Data.TownAutonomyForcedOccupation = list[num3].Item3;
				OccupationsManager.Instance.ChangeToWorkOutfit(item3, item3.Data.Occupations[item3.Data.TownAutonomyForcedOccupation].Occupation);
			}
			if (lotTypes.PrintTeleportationToEnsurePresence)
			{
				Debug.Log("Adding " + item3.Data.FullName + " to the lot as a " + (mustBeWorking ? "worker" : "visitor"));
			}
		}
	}

	public (bool automaticTrue, int score) GetScoreForOneRuleAndLot(AssetCharacterData characterData, TownAutonomyRule rule, CharacterRequirements characterRequirementSetting, ContextData contextData, ulong lotTypeGUID, Autonomy autonomySetting)
	{
		if (rule.Cooldown > 0f)
		{
			foreach (AssetCharacterTownAutonomyCooldowns townAutonomyCooldown in characterData.TownAutonomyCooldowns)
			{
				if (townAutonomyCooldown.RuleGUID == rule.GUID && townAutonomyCooldown.Cooldown < ParaTime.TotalMinutes)
				{
					return (automaticTrue: false, score: -1);
				}
			}
		}
		if (rule.CharacterRequirement != 0L && !ContextEvaluationManager.Instance.Evaluate(characterRequirementSetting.GetCharacterRequirementByGUID(rule.CharacterRequirement).ContextRequirements, contextData))
		{
			return (automaticTrue: false, score: -2);
		}
		bool flag = true;
		if (rule.TargetLotTypes != null && rule.TargetLotTypes.Length != 0)
		{
			flag = false;
			UlongAndGuid[] targetLotTypes = rule.TargetLotTypes;
			for (int i = 0; i < targetLotTypes.Length; i++)
			{
				if (targetLotTypes[i] == lotTypeGUID)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return (automaticTrue: false, score: -3);
		}
		int score = rule.BaseScore;
		bool automaticFalse = false;
		bool automaticTrue = false;
		if (rule.ScoreRuleReferences != null)
		{
			UlongAndGuid[] targetLotTypes = rule.ScoreRuleReferences;
			foreach (UlongAndGuid ulongAndGuid in targetLotTypes)
			{
				TownAutonomyRule townAutonomyRuleByGUID = autonomySetting.GetTownAutonomyRuleByGUID(ulongAndGuid);
				if (townAutonomyRuleByGUID != null && townAutonomyRuleByGUID.Enabled)
				{
					CheckRulesInList(townAutonomyRuleByGUID.ScoredRules);
					if (automaticTrue || automaticFalse)
					{
						break;
					}
				}
			}
		}
		if (!automaticFalse && !automaticTrue)
		{
			CheckRulesInList(rule.ScoredRules);
		}
		if (automaticFalse)
		{
			return (automaticTrue: false, score: -4);
		}
		if (automaticTrue)
		{
			return (automaticTrue: true, score: 1000);
		}
		return (automaticTrue: false, score: score);
		void CheckRulesInList(TownAutonomyScoredRule[] rules)
		{
			if (rules != null && rules.Length != 0)
			{
				foreach (TownAutonomyScoredRule townAutonomyScoredRule in rules)
				{
					if (townAutonomyScoredRule.Requirement != null)
					{
						if (ContextEvaluationManager.Instance.Evaluate(townAutonomyScoredRule.Requirement, contextData))
						{
							if (townAutonomyScoredRule.AutomaticallyPickedIfTrue)
							{
								automaticTrue = true;
							}
							score += townAutonomyScoredRule.Score;
						}
						else if (townAutonomyScoredRule.AutomaticallyFailIfFalse)
						{
							automaticFalse = true;
							break;
						}
					}
				}
			}
		}
	}
}
