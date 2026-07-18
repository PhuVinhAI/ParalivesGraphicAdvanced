using System.Collections.Generic;
using System.Text;
using Setting;
using UnityEngine;

public class UpdateCharacterAutonomy : ParaSystemBase
{
	private int _counterCharacterIndex = -1;

	public static CodeProfiler AutonomyUpdateProfiler;

	public static CodeProfiler AutonomyRule2Profiler;

	public static CodeProfiler AutonomyItemFinderRuleProfiler;

	public static StringBuilder AutonomyRuleLogBuilder;

	public static StringBuilder AutonomyItemFinderRuleLogBuilder;

	public static StringBuilder GetAutonomyLogBuilder;

	public static int TotalCheckedItemsForAutonomyRules;

	public static int TotalRuleChecked;

	public static float MostExpensiveFirstPassRuleEvaluationTime;

	public static float MostExpensiveItemFinderRuleEvaluationTime;

	public override void Update()
	{
		if (ParaTime.IsPaused || !Settings.Get<Autonomy>().EnableAutonomy || PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
		{
			return;
		}
		_counterCharacterIndex++;
		if (_counterCharacterIndex >= CharacterManager.Instance.Characters.Count)
		{
			_counterCharacterIndex = 0;
		}
		bool enableAutonomyForSelectedCharacters = Settings.Get<Gameplay>().EnableAutonomyForSelectedCharacters;
		bool enableAutonomyForOtherCharacters = Settings.Get<Gameplay>().EnableAutonomyForOtherCharacters;
		Autonomy autonomy = Settings.Get<Autonomy>();
		Interactions interactions = Settings.Get<Interactions>();
		AutonomyUpdateProfiler?.Reset();
		AutonomyUpdateProfiler?.Start("UpdateCharacterAutonomy", "Update", 41, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAutonomy.cs");
		TotalRuleChecked = 0;
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (assetCharacter.Data.IsDeadOrTakenAway || assetCharacter.IsDummy || assetCharacter.DoNotLoadVisual)
			{
				continue;
			}
			UpdateCharacterAutonomyRulesTimestampList(assetCharacter);
			bool flag = false;
			foreach (Player player in PlayerManager.Instance.Players)
			{
				if (PlayerManager.Instance.Players[player.PlayerIndex].HasCharacterSelected(assetCharacter.GUID))
				{
					flag = true;
				}
			}
			bool flag2 = false;
			if (!assetCharacter.IsVisualLoaded || (!assetCharacter.IsInHousehold && assetCharacter.Data.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle && !SocialGroupManager.Instance.IsInSocialGroupWithAtLeastOneCurrentHouseholdCharacter(assetCharacter)))
			{
				continue;
			}
			UlongAndGuid[] currentCharacterAutonomyTags = AutonomyManager.Instance.GetCurrentCharacterAutonomyTags(assetCharacter);
			AutonomyUpdateProfiler?.Start("ForcedAutonomyRules", "Update", 69, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAutonomy.cs");
			ForcedAutonomyRule[] autonomyRules = autonomy.AutonomyRules;
			foreach (ForcedAutonomyRule forcedAutonomyRule in autonomyRules)
			{
				if (!autonomy.EnableForcedAutonomy || (assetCharacter.IsInHousehold && forcedAutonomyRule.IsDisablableInSettings && !flag && !enableAutonomyForOtherCharacters) || (assetCharacter.IsInHousehold && forcedAutonomyRule.IsDisablableInSettings && flag && !enableAutonomyForSelectedCharacters) || forcedAutonomyRule.ContextRequirements == null)
				{
					continue;
				}
				InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(forcedAutonomyRule.InteractionToInject?.InjectedInteraction ?? 0);
				if ((interactionByGUID != null && !CharacterManager.Instance.CharacterHasCharacterRequirement(assetCharacter.GUID, interactionByGUID.CharacterRequirement)) || (forcedAutonomyRule.HasToExecuteEveryFrame == HasToExecuteEveryFrame.No && _counterCharacterIndex != i) || (forcedAutonomyRule.HasToExecuteEveryFrame == HasToExecuteEveryFrame.YesIfNPC && assetCharacter.IsInHousehold && _counterCharacterIndex != i) || (forcedAutonomyRule.HasToExecuteEveryFrame == HasToExecuteEveryFrame.YesIfPlayerCharacter && !assetCharacter.IsInHousehold && _counterCharacterIndex != i))
				{
					continue;
				}
				bool flag3 = false;
				if (currentCharacterAutonomyTags != null)
				{
					UlongAndGuid[] array = currentCharacterAutonomyTags;
					foreach (UlongAndGuid ulongAndGuid in array)
					{
						if (autonomy.GetAutonomyTagByGUID(ulongAndGuid).BlockForcedAutonomyWhenTagActive)
						{
							flag3 = true;
						}
					}
				}
				if (flag3)
				{
					continue;
				}
				ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(assetCharacter, canCheckLastFrequentedLot: false);
				SocialGroup socialGroup = assetCharacter.SocialGroup;
				ulong socialGroupGUID = socialGroup?.GUID ?? 0;
				if (!ContextEvaluationManager.Instance.Evaluate(forcedAutonomyRule.ContextRequirements, new ContextData
				{
					CharacterGUID = assetCharacter.GUID,
					LotGUID = lotForCharacter,
					SocialGroupGUID = socialGroupGUID
				}))
				{
					continue;
				}
				if (forcedAutonomyRule.InteractionToInject != null && IsAlreadyInjected(assetCharacter, forcedAutonomyRule.InteractionToInject.InjectedInteraction, 0uL))
				{
					return;
				}
				Logger<UpdateCharacterAutonomy>.GetLogger()?.LogCharacter(assetCharacter, "Autonomy rule " + forcedAutonomyRule.DisplayName + " met requirements.", "Update", 121, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAutonomy.cs");
				bool hasLeftSocialGroup = false;
				bool isInHousehold = assetCharacter.IsInHousehold;
				foreach (AssetCharacterDataInteraction item2 in assetCharacter.Data.CurrentInteractionsInQueue)
				{
					if (socialGroup == null || socialGroup.CharactersInGroup.Count <= 1)
					{
						continue;
					}
					if (isInHousehold)
					{
						hasLeftSocialGroup = true;
					}
					else
					{
						foreach (ulong item3 in socialGroup.CharactersInGroup)
						{
							if (HouseholdManager.Instance.IsCharacterInCurrentHousehold(item3))
							{
								hasLeftSocialGroup = true;
							}
						}
					}
					item2.State = AssetCharacterDataInteractionState.ToBeCanceled;
					SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(item2.SocialGroupGUID, assetCharacter.GUID, stayInCurrentInteraction: true);
				}
				if (forcedAutonomyRule.InteractionToInject == null || interactions.GetInteractionByGUID(forcedAutonomyRule.InteractionToInject.InjectedInteraction) == null)
				{
					foreach (AssetCharacterDataInteraction item4 in assetCharacter.Data.CurrentInteractionsInQueue)
					{
						if (item4.State == AssetCharacterDataInteractionState.Running)
						{
							item4.State = AssetCharacterDataInteractionState.ToBeCanceled;
						}
					}
					flag2 = true;
					AutonomyManager.Instance.ShowNotificationIfAutonomyRuleAllowsIt(assetCharacter, forcedAutonomyRule, hasLeftSocialGroup);
					continue;
				}
				bool flag4 = true;
				bool isIdleAutonomous = false;
				if (forcedAutonomyRule.OnlyInjectInteractionIfIdleAutonomyIsOn)
				{
					isIdleAutonomous = true;
					if (flag && !enableAutonomyForSelectedCharacters)
					{
						flag4 = false;
					}
					else if (!flag && !enableAutonomyForOtherCharacters)
					{
						flag4 = false;
					}
					if (!flag4)
					{
						foreach (AssetCharacterDataInteraction item5 in assetCharacter.Data.CurrentInteractionsInQueue)
						{
							if (item5.State == AssetCharacterDataInteractionState.Running)
							{
								item5.State = AssetCharacterDataInteractionState.ToBeCanceled;
							}
						}
					}
				}
				GetAutonomyLogBuilder?.Append("Force inject autonomy rule " + forcedAutonomyRule.DisplayName + " triggered for character " + assetCharacter.Data.FullName + ".\n");
				if (flag4)
				{
					InjectInteractionIfNotAlreadyInjected(assetCharacter, forcedAutonomyRule, isIdleAutonomous, isForcedAutonomous: true, hasLeftSocialGroup);
				}
				else
				{
					AutonomyManager.Instance.ShowNotificationIfAutonomyRuleAllowsIt(assetCharacter, forcedAutonomyRule, hasLeftSocialGroup);
				}
			}
			AutonomyUpdateProfiler?.StopOneLevel();
			bool num = !assetCharacter.IsInHousehold && assetCharacter.Data.TownAutonomyDestinationState == TownAutonomyDestinationState.Idle;
			bool flag5 = (assetCharacter.IsInHousehold && autonomy.EnableIdleAutonomy && ((flag && enableAutonomyForSelectedCharacters) || (!flag && enableAutonomyForOtherCharacters))) || assetCharacter.Data.CurrentOccupationIndex != -1;
			bool flag6 = num || flag5;
			AutonomyUpdateProfiler?.Start("IdleAutonomy", "Update", 216, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAutonomy.cs");
			if ((flag2 || assetCharacter.Data.CurrentInteractionsInQueue.Count == 0) && flag6)
			{
				assetCharacter.Data.IdleAutonomyCooldown += ParaTime.DeltaMinute;
				if (assetCharacter.Data.TimeLastTriedAutonomy > ParaTime.TotalMinutes)
				{
					flag2 = true;
				}
				float idleCooldownTime = autonomy.IdleCooldownTime;
				if (currentCharacterAutonomyTags != null)
				{
					AutonomyUpdateProfiler?.Start("CheckingIdleCooldownTimeOverrideFromAutonomyTags", "Update", 230, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAutonomy.cs");
					UlongAndGuid[] array = currentCharacterAutonomyTags;
					foreach (UlongAndGuid ulongAndGuid2 in array)
					{
						AutonomyTag autonomyTagByGUID = autonomy.GetAutonomyTagByGUID(ulongAndGuid2);
						if (autonomyTagByGUID != null && autonomyTagByGUID.OverrideIdleCooldownTime && autonomyTagByGUID.IdleCooldownTime < idleCooldownTime)
						{
							idleCooldownTime = autonomyTagByGUID.IdleCooldownTime;
						}
					}
					AutonomyUpdateProfiler?.StopOneLevel();
				}
				if (flag2 || (_counterCharacterIndex == i && assetCharacter.Data.IdleAutonomyCooldown > idleCooldownTime && ParaTime.TotalMinutes > assetCharacter.Data.TimeLastTriedAutonomy + idleCooldownTime))
				{
					assetCharacter.Data.TimeLastTriedAutonomy = ParaTime.TotalMinutes;
					(InteractionToInject, ulong, ulong, AutonomyRule) weightedRandomizedAutonomyRuleInteraction = AutonomyManager.Instance.GetWeightedRandomizedAutonomyRuleInteraction(assetCharacter);
					if (weightedRandomizedAutonomyRuleInteraction.Item1 != null && !IsAlreadyInjected(assetCharacter, weightedRandomizedAutonomyRuleInteraction.Item1.InjectedInteraction, weightedRandomizedAutonomyRuleInteraction.Item2))
					{
						GetAutonomyLogBuilder?.Append("Idle autonomy rule " + weightedRandomizedAutonomyRuleInteraction.Item4.DisplayName + " triggered for character " + assetCharacter.Data.FullName + ".\n");
						AutonomyUpdateProfiler?.Start("InjectingIdleAutonomyInteraction", "Update", 249, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAutonomy.cs");
						InteractionManager.Instance.InjectInteraction(assetCharacter, weightedRandomizedAutonomyRuleInteraction.Item1, skinGUID: weightedRandomizedAutonomyRuleInteraction.Item2, targetOtherCharacter: CharacterManager.Instance.GetCharacterByGUID(weightedRandomizedAutonomyRuleInteraction.Item3), isIdleAutonomous: true, isForcedAutonomous: false, lotGUID: 0uL);
						AutonomyManager.Instance.ShowNotificationIfAutonomyRuleAllowsIt(assetCharacter, weightedRandomizedAutonomyRuleInteraction.Item4, hasLeftSocialGroup: false);
						AutonomyUpdateProfiler?.StopOneLevel();
					}
				}
			}
			else
			{
				assetCharacter.Data.IdleAutonomyCooldown = 0f;
			}
			AutonomyUpdateProfiler?.StopOneLevel();
		}
		if (GetAutonomyLogBuilder != null && TotalRuleChecked > 0)
		{
			Debug.Log($"[{Time.frameCount}] Checked {TotalCheckedItemsForAutonomyRules} items, {TotalRuleChecked} rules checked. " + GetAutonomyLogBuilder.ToString());
		}
		AutonomyUpdateProfiler?.StopOneLevel();
		if (AutonomyUpdateProfiler != null && AutonomyUpdateProfiler.GetTotalMilliseconds() > 0.5f)
		{
			AutonomyUpdateProfiler?.PrintAll();
		}
		if (AutonomyRuleLogBuilder != null && AutonomyRuleLogBuilder.Length > 0)
		{
			Debug.Log($"Expensive first pass rules (Most expensive: {MostExpensiveFirstPassRuleEvaluationTime:0.00} ms)\n\n--------\n" + AutonomyRuleLogBuilder.ToString());
		}
		if (AutonomyItemFinderRuleLogBuilder != null && AutonomyItemFinderRuleLogBuilder.Length > 0)
		{
			Debug.Log($"Expensive item finder rule evaluations (Most expensive: {MostExpensiveItemFinderRuleEvaluationTime:0.00} ms)\n\n--------\n" + AutonomyItemFinderRuleLogBuilder.ToString());
		}
		GetAutonomyLogBuilder?.Clear();
		AutonomyItemFinderRuleLogBuilder?.Clear();
		AutonomyRuleLogBuilder?.Clear();
		TotalCheckedItemsForAutonomyRules = 0;
		MostExpensiveItemFinderRuleEvaluationTime = 0f;
		MostExpensiveFirstPassRuleEvaluationTime = 0f;
		static void InjectInteractionIfNotAlreadyInjected(AssetCharacter character, ForcedAutonomyRule autonomyRule, bool isIdleAutonomous2, bool isForcedAutonomous, bool hasLeftSocialGroup2)
		{
			if (!IsAlreadyInjected(character, autonomyRule.InteractionToInject.InjectedInteraction, 0uL))
			{
				List<(ulong, float)> autonomyRulesTimestamps = character.Data.AutonomyRulesTimestamps;
				float cooldownTime = autonomyRule.CooldownTime;
				for (int l = 0; l < autonomyRulesTimestamps.Count; l++)
				{
					(ulong, float) value = autonomyRulesTimestamps[l];
					if (value.Item1 == autonomyRule.GUID)
					{
						if (ParaTime.TotalMinutes > value.Item2 + cooldownTime)
						{
							AutonomyManager.Instance.ShowNotificationIfAutonomyRuleAllowsIt(character, autonomyRule, hasLeftSocialGroup2);
							value.Item2 = ParaTime.TotalMinutes;
							InteractionManager.Instance.InjectInteraction(character, autonomyRule.InteractionToInject, null, isIdleAutonomous2, isForcedAutonomous, 0uL, CharacterManager.Instance.GetLotForCharacter(character));
						}
						autonomyRulesTimestamps[l] = value;
					}
				}
			}
		}
		static bool IsAlreadyInjected(AssetCharacter character, ulong interactionGUID, ulong skinGUID)
		{
			foreach (AssetCharacterDataInteraction item6 in character.Data.CurrentInteractionsInQueue)
			{
				if (item6.InteractionSettingGUID == interactionGUID && item6.SkinGUID == skinGUID)
				{
					return true;
				}
			}
			return false;
		}
		static void UpdateCharacterAutonomyRulesTimestampList(AssetCharacter character)
		{
			List<(ulong, float)> autonomyRulesTimestamps = character.Data.AutonomyRulesTimestamps;
			ForcedAutonomyRule[] autonomyRules2 = Settings.Get<Autonomy>().AutonomyRules;
			List<int> list = new List<int>();
			for (int l = 0; l < autonomyRulesTimestamps.Count; l++)
			{
				ulong item = autonomyRulesTimestamps[l].Item1;
				bool flag7 = false;
				ForcedAutonomyRule[] array2 = autonomyRules2;
				foreach (ForcedAutonomyRule forcedAutonomyRule2 in array2)
				{
					if (item == forcedAutonomyRule2.GUID)
					{
						flag7 = true;
						break;
					}
				}
				if (!flag7)
				{
					list.Add(l);
				}
			}
			foreach (int item7 in list)
			{
				autonomyRulesTimestamps.RemoveAt(item7);
			}
			if (autonomyRulesTimestamps.Count != autonomyRules2.Length)
			{
				ForcedAutonomyRule[] array2 = autonomyRules2;
				foreach (ForcedAutonomyRule forcedAutonomyRule3 in array2)
				{
					bool flag8 = false;
					foreach (var item8 in autonomyRulesTimestamps)
					{
						if (item8.Item1 == forcedAutonomyRule3.GUID)
						{
							flag8 = true;
							break;
						}
					}
					if (!flag8)
					{
						autonomyRulesTimestamps.Add((forcedAutonomyRule3.GUID, 0f));
					}
				}
			}
		}
	}
}
