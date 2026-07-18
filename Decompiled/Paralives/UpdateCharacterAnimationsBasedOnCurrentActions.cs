using System.Collections.Generic;
using Animancer;
using Setting;
using UnityEngine;

public class UpdateCharacterAnimationsBasedOnCurrentActions : ParaSystemBase
{
	public override void Update()
	{
		Actions actions = Settings.Get<Actions>();
		Animations animationSettings = Settings.Get<Animations>();
		Player player = PlayerManager.Instance.HybridPlayer1.Player;
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter characterAsset = CharacterManager.Instance.Characters[i];
			if (!characterAsset.IsVisualLoaded)
			{
				continue;
			}
			CharacterVisual characterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(characterAsset.GUID);
			if (characterVisual == null)
			{
				continue;
			}
			CharacterAnimator characterAnimator = characterVisual.CharacterAnimator;
			if (characterAnimator == null)
			{
				continue;
			}
			bool flag = player.IsInIntro && !characterAsset.IsInHousehold && (characterAsset.WaitingToBeUsedByStoryboard || StoryboardManager.Instance.IsCharacterInStoryboardBeingEditedOrPlayed(characterAsset.GUID));
			bool flag2 = false;
			List<AssetCharacterDataInteraction> currentInteractionsInQueue = characterAsset.Data.CurrentInteractionsInQueue;
			for (int j = 0; j < currentInteractionsInQueue.Count; j++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = currentInteractionsInQueue[j];
				if (assetCharacterDataInteraction.State != AssetCharacterDataInteractionState.Running || !assetCharacterDataInteraction.IsActionPerformedVisually || assetCharacterDataInteraction.CurrentActionList == null || assetCharacterDataInteraction.CurrentActionListIndex >= assetCharacterDataInteraction.CurrentActionList.Count)
				{
					continue;
				}
				CurrentAction currentAction = assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex];
				if (currentAction.Data.AnimationWasInited && currentAction.Data.UpdateAnimationBasedOnCurrentAction && assetCharacterDataInteraction.AnimationContainerPlayingData != null && !assetCharacterDataInteraction.AnimationContainerPlayingData.CompletedTheAnimationContainer)
				{
					AnimationContainerPlayingData animationContainerPlayingData = assetCharacterDataInteraction.AnimationContainerPlayingData;
					UpdateAnimationContainer(animationContainerPlayingData, assetCharacterDataInteraction, currentAction.Data.NextAnimationForcedStartTime, currentAction.Data.NextAnimationForcedBlendTime);
					characterAsset.Data.AnimationContainerNotTiedToAnAction = null;
					if (assetCharacterDataInteraction.AnimationContainerPlayingData.CurrentlyPlayingAnimation != null && assetCharacterDataInteraction.AnimationContainerPlayingData.CurrentlyPlayingAnimation.Layer == Setting.AnimancerLayer.Base)
					{
						flag2 = true;
					}
				}
			}
			if (flag)
			{
				if (characterAsset.Data.AnimationContainerNotTiedToAnAction != null)
				{
					UpdateAnimationContainer(characterAsset.Data.AnimationContainerNotTiedToAnAction, null, -1f, -1f);
				}
			}
			else if (characterAsset.Data.AnimationContainerNotTiedToAnAction != null || !flag2)
			{
				characterAsset.Data.FrameSinceNoAnimationPlayingOnCharacter++;
				if (characterAsset.Data.FrameSinceNoAnimationPlayingOnCharacter >= 2 || (characterAsset.Data.AnimationContainerNotTiedToAnAction != null && characterAsset.Data.AnimationContainerNotTiedToAnAction.IsFromControlPanel))
				{
					if (characterAsset.Data.AnimationContainerNotTiedToAnAction == null && !flag)
					{
						characterAsset.Data.CurrentPosture = Settings.Get<Actions>().GetDefaultPostureForCharacter(characterAsset.GUID);
						Posture postureByGUID = actions.GetPostureByGUID(characterAsset.Data.CurrentPosture);
						if (postureByGUID != null)
						{
							characterAsset.Data.AnimationContainerNotTiedToAnAction = new AnimationContainerPlayingData
							{
								RootAnimationUnitGUID = postureByGUID.DefaultAnimationToPlayInThisPosture
							};
						}
					}
					characterAsset.Data.FrameSinceNoAnimationPlayingOnCharacter = 0;
					if (characterAsset.Data.AnimationContainerNotTiedToAnAction != null)
					{
						UpdateAnimationContainer(characterAsset.Data.AnimationContainerNotTiedToAnAction, null, -1f, -1f);
					}
				}
			}
			else
			{
				characterAsset.Data.FrameSinceNoAnimationPlayingOnCharacter = 0;
			}
			if (!flag)
			{
				if (characterAsset.Data.AnimationContainerEmotion != null)
				{
					UpdateAnimationContainer(characterAsset.Data.AnimationContainerEmotion, null, -1f, -1f);
				}
				if (characterAsset.Data.AnimationContainerCarryingCharacter != null)
				{
					UpdateAnimationContainer(characterAsset.Data.AnimationContainerCarryingCharacter, null, -1f, -1f);
				}
				if (characterAsset.Data.AnimationContainerCarryingItem != null)
				{
					UpdateAnimationContainer(characterAsset.Data.AnimationContainerCarryingItem, null, -1f, -1f);
				}
			}
			void UpdateAnimationContainer(AnimationContainerPlayingData animationContainer, AssetCharacterDataInteraction currentInteraction, float animationForcedNormalizedTime, float animationForcedBlendTime)
			{
				animationContainer.CurrentlyPlayingAnimationTimer += Time.deltaTime;
				bool num = characterAnimator.IsCurrentContainerAnimationPlaying(animationContainer.UniqueContainerGUID);
				AnimationUnit currentlyPlayingAnimation = animationContainer.CurrentlyPlayingAnimation;
				if (num && currentlyPlayingAnimation != null)
				{
					float num2 = animationContainer.CurrentlyPlayingAnimationTimer / AssetManager.Instance.GetAnimation(currentlyPlayingAnimation.AnimationAsset).length * 100f;
					if (currentlyPlayingAnimation.Type == AnimationUnitType.PlaySingle && currentlyPlayingAnimation.Effects.HasFlag(AnimationEffects.AudioTriggers) && currentlyPlayingAnimation.AudioTriggers != null)
					{
						AnimationEffectAudioTrigger[] audioTriggers = currentlyPlayingAnimation.AudioTriggers;
						for (int k = 0; k < audioTriggers.Length; k++)
						{
							AnimationEffectAudioTrigger animationEffectAudioTrigger = audioTriggers[k];
							long num3 = 1 << k;
							if (num2 >= animationEffectAudioTrigger.StartTimePercentage && (animationContainer.BitFlagOfPlayedAudioTriggerIndexes & num3) == 0L)
							{
								animationContainer.BitFlagOfPlayedAudioTriggerIndexes |= num3;
								ulong num4 = animationEffectAudioTrigger.AudioContainer;
								if (currentInteraction == null || animationEffectAudioTrigger.CanPlayIfAlreadyPlaying || !currentInteraction.AudioToStopIfActionStops.Contains(num4))
								{
									if (animationEffectAudioTrigger.Skinnable && currentInteraction != null)
									{
										SkinProperty property = Settings.Get<Skins>().GetSkinByGUID(currentInteraction.SkinGUID).GetProperty(animationEffectAudioTrigger.SkinTag);
										if (property != null)
										{
											num4 = property.AudioToPlay;
										}
									}
									if (num4 != 0L)
									{
										if (animationEffectAudioTrigger.StopAudioWhenAnimationStops)
										{
											animationContainer.AudiosToStop.Add(num4);
										}
										if (currentInteraction != null)
										{
											if (animationEffectAudioTrigger.StopAudioWhenActionStops)
											{
												currentInteraction.AudioToStopIfActionStops.Add(num4);
											}
											if (animationEffectAudioTrigger.StopAudioWhenInteractionStops)
											{
												currentInteraction.AudioToStopIfInteractionEnds.Add(num4);
											}
										}
									}
									ulong num5 = 0uL;
									ulong surfaceGUID = 0uL;
									CharacterPathfindingData pathfindingData = characterAsset.Data.PathfindingData;
									if (pathfindingData != null && pathfindingData.CurrentPathLink != null && pathfindingData.CurrentPathLink.NavMeshLinkType == NavMeshLinkType.Stairs && pathfindingData.CurrentPathLink.ItemObjectNavMeshLink.Item != null && pathfindingData.CurrentPathLink.ItemObjectNavMeshLink.Item.Root != null)
									{
										surfaceGUID = pathfindingData.CurrentPathLink.ItemObjectNavMeshLink.Item.Root.GetDefaultSurfaces()[0];
									}
									else if (characterAsset.Data.OnZoneWallPlatformObject != null)
									{
										surfaceGUID = characterAsset.Data.OnZoneWallPlatformObject.SurfaceGUID;
									}
									else if (characterAsset.Data.OnItemRoot != null)
									{
										surfaceGUID = characterAsset.Data.OnItemRoot.GetDefaultSurfaces()[0];
									}
									num5 = GetAudioMaterial(surfaceGUID);
									if (characterAsset.Data.OnTerrain3DMesh != null && num5 == 0L)
									{
										num5 = characterAsset.Data.OnTerrain3DMesh.AudioMaterial;
									}
									num4.PlayAt(characterAsset.Data.Position, new AudioUserActionData
									{
										ActorIdentifier = VoiceOverManager.Instance.GetCharacterVoiceActorOrDefault(characterAsset).ActorIdentifier,
										AudioMaterial = num5,
										AudioEquipments = characterAsset.Visual.Data.CurrentAudioEquipment
									}, null, characterAsset.GUID);
								}
							}
						}
					}
					if (currentlyPlayingAnimation.Type == AnimationUnitType.PlaySingle && currentlyPlayingAnimation.Effects.HasFlag(AnimationEffects.Outcomes) && currentlyPlayingAnimation.Outcomes != null)
					{
						AnimationOutcome[] outcomes = currentlyPlayingAnimation.Outcomes;
						for (int l = 0; l < outcomes.Length; l++)
						{
							AnimationOutcome animationOutcome = outcomes[l];
							long num6 = 1 << l;
							bool flag3 = false;
							if (animationOutcome.Timing == ActionTiming.During && num2 >= animationOutcome.StartTimePercentage && num2 < animationOutcome.EndTimePercentage)
							{
								flag3 = true;
							}
							if (animationOutcome.Timing == ActionTiming.Start && num2 >= animationOutcome.StartTimePercentage && (animationContainer.BitFlagOfProcessedOutcomes & num6) == 0L)
							{
								animationContainer.BitFlagOfProcessedOutcomes |= num6;
								flag3 = true;
							}
							if (animationOutcome.Timing == ActionTiming.End && num2 >= animationOutcome.EndTimePercentage && (animationContainer.BitFlagOfProcessedOutcomes & num6) == 0L)
							{
								animationContainer.BitFlagOfProcessedOutcomes |= num6;
								flag3 = true;
							}
							if (flag3)
							{
								int itemInstanceID = 0;
								ulong otherCharacterGUID = 0uL;
								ulong lotGUID = 0uL;
								if (currentInteraction != null)
								{
									itemInstanceID = currentInteraction.ItemInstanceID;
									otherCharacterGUID = currentInteraction.TargetCharacterGUID;
									lotGUID = currentInteraction.LotGUID;
								}
								OutcomeManager.Instance.ProcessOutcome(animationOutcome.Outcome, new OutcomeData
								{
									CharacterGUID = characterAsset.GUID,
									OtherCharacterGUID = otherCharacterGUID,
									Timing = animationOutcome.Timing,
									ItemInstanceID = itemInstanceID,
									LotGUID = lotGUID,
									Interaction = currentInteraction
								});
							}
						}
					}
				}
				else
				{
					if (animationContainer.AnimationsWaitingToBePlayed.Count == 0)
					{
						if (animationContainer.HierarchyCursor == null)
						{
							animationContainer.HierarchyCursor = new List<AnimationContainerHierarchyCursor>();
							animationContainer.HierarchyCursor.Add(new AnimationContainerHierarchyCursor
							{
								AnimationUnitGUID = animationContainer.RootAnimationUnitGUID
							});
						}
						LogStringBuilder logStringBuilder = null;
						if (Settings.Get<Loggers>().LogCharacterAnimations)
						{
							logStringBuilder = new LogStringBuilder();
							logStringBuilder.AppendLine($"Updating animation container for character {characterAsset.Data.FullName} with root animation unit {animationContainer.RootAnimationUnitGUID}. ");
						}
						logStringBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($"Starting NavigateContainer of {animationContainer.HierarchyCursor.Count} elements in hierarchy cursor.", 237, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
						NavigateContainer(currentInteraction, logStringBuilder?.ForSubFunction());
						if (logStringBuilder != null && currentInteraction != null)
						{
							logStringBuilder.AppendLine("");
							logStringBuilder.AppendLine("HierarchyCursorContainer:");
							for (int m = 0; m < animationContainer.HierarchyCursor.Count; m++)
							{
								AnimationContainerHierarchyCursor animationContainerHierarchyCursor = animationContainer.HierarchyCursor[m];
								AnimationUnit childAnimationUnit = animationSettings.GetChildAnimationUnit(animationContainer.RootAnimationUnitGUID, animationContainerHierarchyCursor.AnimationUnitGUID);
								logStringBuilder.AppendLine($" - [{m}] Animation unit <color=#eeeeee>{childAnimationUnit.DisplayName}</color> of type {childAnimationUnit.Type}.");
							}
							Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetLogger()?.LogCharacterInteraction(characterAsset, currentInteraction, logStringBuilder.ToString(), "Update", 251, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs");
						}
					}
					if (animationContainer.AnimationsWaitingToBePlayed.Count > 0)
					{
						AnimationUnit currentlyPlayingAnimation2 = animationContainer.CurrentlyPlayingAnimation;
						animationContainer.CurrentlyPlayingAnimation = animationContainer.AnimationsWaitingToBePlayed[0];
						animationContainer.CurrentlyPlayingAnimationTimer = 0f;
						if (animationForcedNormalizedTime != -1f)
						{
							animationContainer.CurrentlyPlayingAnimationTimer = animationForcedNormalizedTime;
						}
						animationContainer.BitFlagOfPlayedAudioTriggerIndexes = 0L;
						animationContainer.BitFlagOfSpawnedItemsIndexes = 0L;
						animationContainer.BitFlagOfDespawnedItemsIndexes = 0L;
						animationContainer.BitFlagOfProcessedOutcomes = 0L;
						animationContainer.AnimationsWaitingToBePlayed.RemoveAt(0);
						if (animationContainer.CurrentlyPlayingAnimation != null)
						{
							ulong animationAsset = animationContainer.CurrentlyPlayingAnimation.AnimationAsset;
							if (animationAsset != 0L)
							{
								bool num7 = animationContainer.LastPlayingAnimationGUID == animationAsset;
								animationContainer.LastPlayingAnimationGUID = animationAsset;
								float fadeDuration = 0.25f;
								if (num7)
								{
									fadeDuration = 0f;
								}
								else if (animationForcedBlendTime != -1f)
								{
									fadeDuration = animationForcedBlendTime;
								}
								else if (animationContainer.CurrentlyPlayingAnimation.Effects.HasFlag(AnimationEffects.FadeInDuration))
								{
									fadeDuration = animationContainer.CurrentlyPlayingAnimation.FadeInDuration;
								}
								float num8 = 1f;
								if (animationContainer.CurrentlyPlayingAnimation.Effects.HasFlag(AnimationEffects.AnimationPlaySpeedForLocomotion) && animationContainer.CurrentlyPlayingAnimation.ReferenceHeight != 0f)
								{
									float num9 = (animationContainer.CurrentlyPlayingAnimation.ConsiderEquipmentHeight ? characterAsset.Visual.Data.CharacterHeight : (characterAsset.Visual.Data.CharacterHeight - characterAsset.Visual.Data.CharacterYOffset));
									num8 = animationContainer.CurrentlyPlayingAnimation.ReferenceHeight * animationContainer.CurrentlyPlayingAnimation.TranslationSpeed / (num9 * animationContainer.CurrentlyPlayingAnimation.ReferenceTranslationSpeed);
								}
								float num10 = 0f;
								if (currentInteraction?.AnimationContainerPlayingData != null)
								{
									AnimancerState animancerState = characterVisual.CharacterAnimator.GetAnimancerState(currentInteraction.AnimationContainerPlayingData.UniqueContainerGUID);
									if (animancerState != null)
									{
										_ = animancerState.Time;
										num10 = animancerState.NormalizedTime;
									}
								}
								AnimancerState animancerState2 = characterAnimator.PlayAnimation(animationAsset, animationContainer, fadeDuration, num8);
								float num11 = 0f;
								if (num7)
								{
									num11 = num10 % 1f + Time.deltaTime * num8 / animancerState2.Duration;
								}
								else if (animationForcedNormalizedTime != -1f)
								{
									num11 = Mathf.Max(animationForcedNormalizedTime, 0f);
								}
								if (float.IsNaN(num11) || float.IsInfinity(num11))
								{
									num11 = 0f;
								}
								animancerState2.NormalizedTime = num11;
								bool flag4 = false;
								if (animationContainer.CurrentlyPlayingAnimation.Layer != Setting.AnimancerLayer.Base)
								{
									flag4 = false;
								}
								else if (animationContainer.CurrentlyPlayingAnimation.RiggingConstraints == null && characterVisual.ProceduralAnimator.CurrentConstraintGroups.Count > 0)
								{
									flag4 = true;
								}
								else if (animationContainer.CurrentlyPlayingAnimation.RiggingConstraints != null && characterVisual.ProceduralAnimator.CurrentConstraintGroups.Count != animationContainer.CurrentlyPlayingAnimation.RiggingConstraints.Length)
								{
									flag4 = true;
								}
								else if (animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights == null && characterVisual.ProceduralAnimator.CurrentConstraintGroups.Count > 0)
								{
									flag4 = true;
								}
								else if (animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights != null && characterVisual.ProceduralAnimator.CurrentConstraintGroups.Count != animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights.Length)
								{
									flag4 = true;
								}
								else if (animationContainer.CurrentlyPlayingAnimation.RiggingConstraints != null && animationContainer.CurrentlyPlayingAnimation.RiggingConstraints.Length != 0)
								{
									for (int n = 0; n < animationContainer.CurrentlyPlayingAnimation.RiggingConstraints.Length; n++)
									{
										if (characterVisual.ProceduralAnimator.CurrentConstraintGroups[n].ConstraintGroupGUID != animationContainer.CurrentlyPlayingAnimation.RiggingConstraints[n].ConstraintGroupGUID)
										{
											flag4 = true;
											break;
										}
									}
									if (!flag4)
									{
										for (int num12 = 0; num12 < animationContainer.CurrentlyPlayingAnimation.RiggingConstraints.Length; num12++)
										{
											characterVisual.ProceduralAnimator.CurrentConstraintGroups[num12].Identifier = animationContainer.UniqueContainerGUID;
										}
									}
								}
								else if (animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights != null && animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights.Length != 0)
								{
									for (int num13 = 0; num13 < animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights.Length; num13++)
									{
										AnimationConstraintGroupsWithWeights constraintGroupWithWeightsByGUID = Settings.Get<AnimationProceduralConstraints>().GetConstraintGroupWithWeightsByGUID(animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights[num13]);
										if (characterVisual.ProceduralAnimator.CurrentConstraintGroups[num13].ConstraintGroupGUID != constraintGroupWithWeightsByGUID.ConstraintGroupGUID)
										{
											flag4 = true;
											break;
										}
									}
									if (!flag4)
									{
										for (int num14 = 0; num14 < animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights.Length; num14++)
										{
											characterVisual.ProceduralAnimator.CurrentConstraintGroups[num14].Identifier = animationContainer.UniqueContainerGUID;
										}
									}
								}
								if (flag4 && currentlyPlayingAnimation2 == animationContainer.CurrentlyPlayingAnimation)
								{
									bool flag5 = false;
									foreach (ulong item in characterVisual.ProceduralAnimator.PreviousFrameContraintGroup)
									{
										bool flag6 = false;
										if (animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights != null)
										{
											UlongAndGuid[] riggingConstraintsWithWeights = animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights;
											foreach (UlongAndGuid ulongAndGuid in riggingConstraintsWithWeights)
											{
												AnimationConstraintGroupsWithWeights constraintGroupWithWeightsByGUID2 = Settings.Get<AnimationProceduralConstraints>().GetConstraintGroupWithWeightsByGUID(ulongAndGuid);
												if (item == constraintGroupWithWeightsByGUID2.ConstraintGroupGUID)
												{
													flag6 = true;
												}
											}
										}
										if (animationContainer.CurrentlyPlayingAnimation.RiggingConstraints != null)
										{
											AnimationRiggingConstraints[] riggingConstraints = animationContainer.CurrentlyPlayingAnimation.RiggingConstraints;
											foreach (AnimationRiggingConstraints animationRiggingConstraints in riggingConstraints)
											{
												if (item == animationRiggingConstraints.ConstraintGroupGUID)
												{
													flag6 = true;
												}
											}
										}
										if (!flag6)
										{
											flag5 = false;
											break;
										}
										flag5 = true;
									}
									if (flag5)
									{
										flag4 = false;
									}
								}
								if (flag4)
								{
									characterVisual.ProceduralAnimator.RemoveAllConstraintGroups();
									if (animationContainer.CurrentlyPlayingAnimation.RiggingConstraints != null && animationContainer.CurrentlyPlayingAnimation.RiggingConstraints.Length != 0)
									{
										AnimationRiggingConstraints[] riggingConstraints = animationContainer.CurrentlyPlayingAnimation.RiggingConstraints;
										foreach (AnimationRiggingConstraints animationRiggingConstraints2 in riggingConstraints)
										{
											characterVisual.ProceduralAnimator.AddConstraintGroup(animationRiggingConstraints2.ConstraintGroupGUID, animationContainer.UniqueContainerGUID);
										}
									}
									else if (animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights != null && animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights.Length != 0)
									{
										UlongAndGuid[] riggingConstraintsWithWeights = animationContainer.CurrentlyPlayingAnimation.RiggingConstraintsWithWeights;
										foreach (UlongAndGuid ulongAndGuid2 in riggingConstraintsWithWeights)
										{
											if (Settings.Get<AnimationProceduralConstraints>().GetConstraintGroupWithWeightsByGUID(ulongAndGuid2) != null)
											{
												characterVisual.ProceduralAnimator.AddConstraintGroupWithWeights(ulongAndGuid2, animationContainer.UniqueContainerGUID);
											}
										}
									}
								}
							}
						}
					}
					else
					{
						animationContainer.CompletedTheAnimationContainer = true;
					}
				}
				void NavigateContainer(AssetCharacterDataInteraction assetCharacterDataInteraction2, LogStringBuilder logBuilder)
				{
					AnimationContainerHierarchyCursor current2;
					AnimationUnit currentAnimationUnit;
					if (animationContainer.HierarchyCursor.Count != 0)
					{
						current2 = animationContainer.HierarchyCursor[animationContainer.HierarchyCursor.Count - 1];
						ulong animationUnitGUID = current2.AnimationUnitGUID;
						currentAnimationUnit = animationSettings.GetChildAnimationUnit(animationContainer.RootAnimationUnitGUID, animationUnitGUID);
						if (currentAnimationUnit == null)
						{
							logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsgError($"->Couldn't find animation unit with GUID <color=#eeeeee>{animationUnitGUID}</color>.", 264, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
						}
						else
						{
							logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($"[Element {animationContainer.HierarchyCursor.Count - 1}] Navigating animation unit <color=#eeeeee>{currentAnimationUnit.DisplayName}</color> of type {currentAnimationUnit.Type}.", 275, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
							if (currentAnimationUnit.Type == AnimationUnitType.PlaySingle)
							{
								animationContainer.AnimationsWaitingToBePlayed.Add(currentAnimationUnit);
								current2.NumberOfTimeThisAnimationUnitWasStarted++;
								logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsgGood(" - Animation unit <color=#eeeeee>" + currentAnimationUnit.DisplayName + "</color> is a leaf unit and will be played. ", 281, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
								if (!ShouldLoop())
								{
									OnEndAnimation(animationContainer, characterAsset);
									animationContainer.HierarchyCursor.RemoveAt(animationContainer.HierarchyCursor.Count - 1);
									logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg(" - Animation unit <color=#eeeeee>" + currentAnimationUnit.DisplayName + "</color> will not loop. Moving back to the parent in the hierarchy. ", 287, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
								}
							}
							else if (currentAnimationUnit.Type == AnimationUnitType.PlayMultipleInSequence)
							{
								if (current2.CurrentContainerIndex >= currentAnimationUnit.Container.Length)
								{
									current2.NumberOfTimeThisAnimationUnitWasStarted++;
									if (ShouldLoop())
									{
										logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg(" - Reached the end of the sequence for animation unit, looping back to the start of the sequence. ", 299, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
										current2.CurrentContainerIndex = 0;
									}
									else
									{
										logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg(" - Reached the end of the sequence for animation unit, with no looping. Moving back to the parent in the hierarchy. ", 304, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
										animationContainer.HierarchyCursor.RemoveAt(animationContainer.HierarchyCursor.Count - 1);
									}
								}
								else
								{
									logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($" - Switching on sequence at index {current2.CurrentContainerIndex} (total {currentAnimationUnit.Container.Length}).", 310, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
									animationContainer.HierarchyCursor.Add(new AnimationContainerHierarchyCursor
									{
										AnimationUnitGUID = currentAnimationUnit.Container[current2.CurrentContainerIndex++].GUID
									});
								}
								NavigateContainer(assetCharacterDataInteraction2, logBuilder?.ForSubFunction());
							}
							else if (currentAnimationUnit.Type == AnimationUnitType.PlayOneAtRandom)
							{
								current2.NumberOfTimeThisAnimationUnitWasStarted++;
								if (!ShouldLoop())
								{
									animationContainer.HierarchyCursor.RemoveAt(animationContainer.HierarchyCursor.Count - 1);
								}
								int num16 = Random.Range(0, currentAnimationUnit.Container.Length);
								AnimationUnit animationUnit = currentAnimationUnit.Container[num16];
								animationContainer.HierarchyCursor.Add(new AnimationContainerHierarchyCursor
								{
									AnimationUnitGUID = animationUnit.GUID
								});
								logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($" - Randomly selected animation unit <color=#eeeeee>{animationUnit.DisplayName}</color> at index {num16} in container <color=#eeeeee>{currentAnimationUnit.DisplayName}</color>. ", 329, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
								NavigateContainer(assetCharacterDataInteraction2, logBuilder?.ForSubFunction());
							}
							else if (currentAnimationUnit.Type == AnimationUnitType.PlayBasedOnCondition)
							{
								current2.NumberOfTimeThisAnimationUnitWasStarted++;
								if (!ShouldLoop())
								{
									animationContainer.HierarchyCursor.RemoveAt(animationContainer.HierarchyCursor.Count - 1);
								}
								ulong num17 = assetCharacterDataInteraction2?.TargetCharacterGUID ?? 0;
								AssetCharacter character = AssetManager.Instance.GetCharacter(num17);
								int num18 = 0;
								if (currentAnimationUnit.Condition == AnimationConditionTypes.CharacterIndexInInteraction)
								{
									num18 = assetCharacterDataInteraction2.CharacterAnimationIndex;
								}
								else if (currentAnimationUnit.Condition == AnimationConditionTypes.CharactersByAscendingHeights)
								{
									num18 = ((GetCharacterHeight(characterAsset) > GetCharacterHeight(character)) ? 1 : ((GetCharacterHeight(characterAsset) == GetCharacterHeight(character)) ? assetCharacterDataInteraction2.CharacterAnimationIndex : 0));
								}
								else if (currentAnimationUnit.Condition == AnimationConditionTypes.ContextRequirement && currentAnimationUnit.ContextRequirements != null)
								{
									for (int num19 = 0; num19 < currentAnimationUnit.Container.Length; num19++)
									{
										if (num19 >= currentAnimationUnit.ContextRequirements.Length)
										{
											num18 = num19;
											logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($" - No context requirement defined for animation unit at index {num19} in container <color=#eeeeee>{currentAnimationUnit.DisplayName}</color>, using this animation unit by default. ", 357, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
											break;
										}
										if (ContextEvaluationManager.Instance.Evaluate(currentAnimationUnit.ContextRequirements[num19], new ContextData
										{
											CharacterGUID = characterAsset.GUID,
											OtherCharacterGUID = num17,
											SocialGroupGUID = (assetCharacterDataInteraction2?.SocialGroupGUID ?? 0)
										}))
										{
											num18 = num19;
											logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($" - Context requirement at index {num19} in container <color=#eeeeee>{currentAnimationUnit.DisplayName}</color> passed, using this animation unit. ", 369, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
											break;
										}
									}
								}
								else if (currentAnimationUnit.Condition == AnimationConditionTypes.AnimationSkinTag)
								{
									if (assetCharacterDataInteraction2.SkinGUID == 0L)
									{
										return;
									}
									Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(assetCharacterDataInteraction2.SkinGUID);
									ulong num20 = 0uL;
									SkinProperty property2 = skinByGUID.GetProperty(currentAnimationUnit.SkinTag);
									if (property2 != null)
									{
										num20 = property2.AnimationTag;
									}
									for (int num21 = 0; num21 < currentAnimationUnit.Container.Length; num21++)
									{
										if (num21 >= currentAnimationUnit.AnimationSkinTags.Length)
										{
											num18 = num21;
											logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($" - No animation skin tag defined for animation unit at index {num21} in container, using this animation unit by default. ", 390, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
											break;
										}
										if (currentAnimationUnit.AnimationSkinTags[num21] == num20)
										{
											num18 = num21;
											logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($" - Switching on animation skin tag (index {num21}) in container matched.", 396, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
											break;
										}
									}
								}
								else if (currentAnimationUnit.Condition == AnimationConditionTypes.AnimationSkinStepTag)
								{
									Skin skinByGUID2 = Settings.Get<Skins>().GetSkinByGUID(assetCharacterDataInteraction2.SkinGUID);
									SkinProperty[] array = null;
									SkinProperty property3 = skinByGUID2.GetProperty(currentAnimationUnit.SkinTag);
									if (property3 != null)
									{
										array = property3.SkinnedSteps;
									}
									if (array != null)
									{
										ulong animationTag = array[assetCharacterDataInteraction2.CurrentActionList[assetCharacterDataInteraction2.CurrentActionListIndex].Data.SkinnedActionStep].AnimationTag;
										for (int num22 = 0; num22 < currentAnimationUnit.Container.Length; num22++)
										{
											if (num22 >= currentAnimationUnit.AnimationSkinTags.Length)
											{
												num18 = num22;
												logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($" - No animation skin step tag defined for animation unit at index {num22} in container {currentAnimationUnit.DisplayName}, using this animation unit by default. ", 417, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
												break;
											}
											if (animationTag == currentAnimationUnit.AnimationSkinTags[num22])
											{
												num18 = num22;
												logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($" - Switching on animation skin step tag <color=#eeeeee>{currentAnimationUnit.DisplayName}</color> (index {num22}) in container matched. ", 424, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
												break;
											}
										}
									}
								}
								else if (currentAnimationUnit.Condition == AnimationConditionTypes.ItemHasTag)
								{
									CatalogueItem catalogueItem = null;
									ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(assetCharacterDataInteraction2.ItemInstanceID);
									if (itemByInstanceID != null)
									{
										catalogueItem = Settings.Get<Items>().GetItemByGUID(itemByInstanceID.CatalogueGUID);
									}
									if (catalogueItem != null)
									{
										for (int num23 = 0; num23 < currentAnimationUnit.Container.Length; num23++)
										{
											if (num23 >= currentAnimationUnit.Tags.Length)
											{
												num18 = num23;
												logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($" - No item tag defined for animation unit at index {num23} in container {currentAnimationUnit.DisplayName}, using this animation unit by default. ", 443, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
												break;
											}
											if (catalogueItem.Tag.Contains(currentAnimationUnit.Tags[num23]))
											{
												num18 = num23;
												logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($" - Switching on item tag <color=#eeeeee>{currentAnimationUnit.DisplayName}</color> (index {num23}) in container matched. ", 450, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
												break;
											}
										}
									}
								}
								else if (currentAnimationUnit.Container.Length == currentAnimationUnit.ConditionValues.Length)
								{
									float num24 = 0f;
									if (currentAnimationUnit.Condition == AnimationConditionTypes.CharactersHeightDifference)
									{
										num24 = Mathf.Abs(GetCharacterHeight(characterAsset) - GetCharacterHeight(character));
									}
									else if (currentAnimationUnit.Condition == AnimationConditionTypes.LocomotionAngle && characterAsset.Data.PathfindingData != null)
									{
										num24 = characterAsset.Data.PathfindingData.CurrentAngleChange;
									}
									else if (currentAnimationUnit.Condition == AnimationConditionTypes.LocomotionType && characterAsset.Data.PathfindingData != null)
									{
										num24 = (float)characterAsset.Data.PathfindingData.CurrentWalkState;
									}
									else if (currentAnimationUnit.Condition == AnimationConditionTypes.LocomotionStepSize && characterAsset.Data.PathfindingData != null)
									{
										num24 = (float)characterAsset.Data.PathfindingData.CurrentStepSize;
									}
									for (int num25 = 0; num25 < currentAnimationUnit.ConditionValues.Length; num25++)
									{
										if (num25 == currentAnimationUnit.ConditionValues.Length - 1)
										{
											if (num24 >= (float)currentAnimationUnit.ConditionValues[num25])
											{
												num18 = num25;
												logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($"Range value at index {num25} in container {currentAnimationUnit.DisplayName} matched, using this animation unit. ", 486, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
											}
										}
										else if (num24 >= (float)currentAnimationUnit.ConditionValues[num25] && num24 < (float)currentAnimationUnit.ConditionValues[num25 + 1])
										{
											num18 = num25;
											logBuilder?.AppendLine(Logger<UpdateCharacterAnimationsBasedOnCurrentActions>.GetUrledMsg($"Range value at index {num25} in container {currentAnimationUnit.DisplayName} matched, using this animation unit. ", 492, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateCharacterAnimationsBasedOnCurrentActions.cs"));
											break;
										}
									}
								}
								if (num18 >= currentAnimationUnit.Container.Length)
								{
									num18 = currentAnimationUnit.Container.Length - 1;
								}
								AnimationUnit animationUnit2 = currentAnimationUnit.Container[num18];
								animationContainer.HierarchyCursor.Add(new AnimationContainerHierarchyCursor
								{
									AnimationUnitGUID = animationUnit2.GUID
								});
								NavigateContainer(assetCharacterDataInteraction2, logBuilder?.ForSubFunction());
							}
						}
					}
					float GetCharacterHeight(AssetCharacter assetCharacter)
					{
						if (assetCharacter == null)
						{
							return 0f;
						}
						if (!currentAnimationUnit.ConsiderEquipmentHeightOffset)
						{
							return assetCharacter.Visual.Data.CharacterHeight - assetCharacter.Visual.Data.CharacterYOffset;
						}
						return assetCharacter.Visual.Data.CharacterHeight;
					}
					bool ShouldLoop()
					{
						if (currentAnimationUnit.LoopType != AnimationLoopType.LoopForever && (currentAnimationUnit.LoopType != AnimationLoopType.LoopFixedCount || current2.NumberOfTimeThisAnimationUnitWasStarted >= currentAnimationUnit.LoopCount))
						{
							if (currentAnimationUnit.LoopType == AnimationLoopType.LoopRandomCount)
							{
								return current2.NumberOfTimeThisAnimationUnitWasStarted < current2.GetRandomLoopCount(currentAnimationUnit.MinLoopCount, currentAnimationUnit.MaxLoopCount);
							}
							return false;
						}
						return true;
					}
				}
			}
		}
	}

	private ulong GetAudioMaterial(ulong surfaceGUID)
	{
		Surface surfaceByGUID = Settings.Get<Surfaces>().GetSurfaceByGUID(surfaceGUID);
		AudioMaterial[] audioMaterials = Settings.Get<Audio>().AudioMaterials;
		if (surfaceByGUID != null && ((surfaceByGUID.BuildModeTags != null && surfaceByGUID.BuildModeTags.Length != 0) || surfaceByGUID.GroupForOverrideSurfaceSelection != 0L))
		{
			AudioMaterial[] array = audioMaterials;
			foreach (AudioMaterial audioMaterial in array)
			{
				if (audioMaterial == null || ((audioMaterial.MustHaveAnyTags == null || audioMaterial.MustHaveAnyTags.Length == 0) && (audioMaterial.MustHaveAnyGroup == null || audioMaterial.MustHaveAnyGroup.Length == 0)))
				{
					continue;
				}
				if (surfaceByGUID.BuildModeTags != null && surfaceByGUID.BuildModeTags.Length != 0)
				{
					UlongAndGuid[] buildModeTags = surfaceByGUID.BuildModeTags;
					foreach (UlongAndGuid value in buildModeTags)
					{
						if (audioMaterial.MustHaveAnyTags.Contains(value))
						{
							return audioMaterial.GUID;
						}
					}
				}
				if (audioMaterial.MustHaveAnyGroup.Contains(surfaceByGUID.GroupForOverrideSurfaceSelection))
				{
					return audioMaterial.GUID;
				}
			}
		}
		return 0uL;
	}

	private void OnEndAnimation(AnimationContainerPlayingData animation, AssetCharacter character)
	{
		foreach (ulong item in animation.AudiosToStop)
		{
			item.Stop(character.GUID);
		}
		animation.AudiosToStop.Clear();
	}
}
