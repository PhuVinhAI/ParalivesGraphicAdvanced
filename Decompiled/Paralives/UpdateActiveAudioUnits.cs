using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateActiveAudioUnits : ParaSystemBase
{
	private static bool _executedAutoPlayWhenGameStartsUp;

	private static Vector3 _mousePositionLastFrame;

	private static float _lastTimeMousePositionMoved;

	private static List<float> _averageSpeeds = new List<float>();

	public override void Update()
	{
		AudioManager audioManager = AudioManager.Instance;
		Audio audio = Settings.Get<Audio>();
		Sound soundSettings = Settings.Get<Sound>();
		foreach (Player player in PlayerManager.Instance.Players)
		{
			audioManager.SetAudioSystemGameMode(player, AudioSystemGameMode.MainMenu, GameLoadingManager.State == State.MainMenu || GameLoadingManager.State == State.Loading);
			audioManager.SetAudioSystemGameMode(player, AudioSystemGameMode.LiveMode, SavedGameManager.Instance.IsGameLoaded && player.State == GameStates.LiveMode);
			audioManager.SetAudioSystemGameMode(player, AudioSystemGameMode.BuildMode, SavedGameManager.Instance.IsGameLoaded && (player.State == GameStates.Bulldozer || player.State == GameStates.Molding || player.State == GameStates.Painting || player.State == GameStates.Pipette || player.State == GameStates.PlaceSegment || player.State == GameStates.BuildMode || player.State == GameStates.Terrain || player.State == GameStates.ReplaceWallWithFence));
			audioManager.SetAudioSystemGameMode(player, AudioSystemGameMode.CharacterCreator, SavedGameManager.Instance.IsGameLoaded && player.State == GameStates.CharacterCreator);
			if (!SavedGameManager.Instance.HasLoadedSavedGame || !HouseholdManager.Instance.HasCurrentHousehold)
			{
				player.AudioSystemTimeSpeed = 1f;
			}
			else
			{
				player.AudioSystemTimeSpeed = Time.timeScale;
			}
			foreach (KeyValuePair<ulong, AudioChannelDuckingData> channelDuckingDatum in audioManager.ChannelDuckingData)
			{
				AudioChannelDuckingData value = channelDuckingDatum.Value;
				float num = 0f;
				for (int i = 0; i < value.DuckingSources.Count; i++)
				{
					if (value.DuckingSources[i].frameIndexWhenPushed + 1 < Time.frameCount)
					{
						value.DuckingSources.RemoveAt(i--);
					}
					else
					{
						num += value.DuckingSources[i].volumeChange;
					}
				}
				value.CurrentDuckingVolumeChange = Mathf.Lerp(value.CurrentDuckingVolumeChange, num, Time.unscaledDeltaTime * 1f);
			}
			float num2 = Vector3.Distance(Input.mousePosition, _mousePositionLastFrame);
			float num3 = num2 * (1f / Time.unscaledDeltaTime) / (float)Screen.height;
			if (num2 >= 1f)
			{
				_lastTimeMousePositionMoved = Time.unscaledTime;
			}
			float target = ((num3 >= 0.0005f || Time.unscaledTime - _lastTimeMousePositionMoved < 0.1f) ? 1f : 0f);
			player.AudioSystemIsMouseCursorMoving = Mathf.MoveTowards(player.AudioSystemIsMouseCursorMoving, target, Time.unscaledDeltaTime * 2f);
			_averageSpeeds.Add(num3);
			if (_averageSpeeds.Count > 10)
			{
				_averageSpeeds.RemoveAt(0);
			}
			float num4 = 0f;
			foreach (float averageSpeed in _averageSpeeds)
			{
				num4 += averageSpeed;
			}
			if (_averageSpeeds.Count > 0)
			{
				num4 /= (float)_averageSpeeds.Count;
			}
			player.AudioSystemMouseCursorSpeed = num4;
			player.MouseCursorXPositionRatio = Mathf.Lerp(-1f, 1f, Input.mousePosition.x / (float)Screen.width);
			player.MouseCursorYPositionRatio = Mathf.Lerp(-1f, 1f, Input.mousePosition.y / (float)Screen.height);
			_mousePositionLastFrame = Input.mousePosition;
		}
		if (!_executedAutoPlayWhenGameStartsUp)
		{
			_executedAutoPlayWhenGameStartsUp = true;
			AudioUnit[] audioContainers = audio.AudioContainers;
			foreach (AudioUnit audioUnit in audioContainers)
			{
				if (audioUnit.Effects.HasFlag(AudioEffects.AutoPlayWhenGameStartsUp))
				{
					audioUnit.GUID.Play();
				}
			}
		}
		for (int k = 0; k < audioManager.ActiveAudioUnits.Count; k++)
		{
			ActiveAudioUnit activeAudioUnit = audioManager.ActiveAudioUnits[k];
			AudioManager.Instance.LogAudioUnitAsCurrentlyPlaying(activeAudioUnit.InstanceID, activeAudioUnit.RootBranch.AudioUnit.GUID);
			GoThroughBranchesRecursively(activeAudioUnit.RootBranch, default(ParentContainerAggregateData));
			if (activeAudioUnit.RootBranch.Completed)
			{
				audioManager.ActiveAudioUnits.RemoveAt(k--);
			}
			void GoThroughBranchesRecursively(AudioUnitSolvingBranch branch, ParentContainerAggregateData aggregateData)
			{
				AudioUnitSolvingBranch branch2 = branch;
				AudioUnit audioUnit2 = branch2.AudioUnit;
				if (branch2.State == ActiveAudioUnitState.ReadyToPlay && branch2.AudioUnit.Effects.HasFlag(AudioEffects.StartDelay) && branch2.IsInRandomStartDelayPeriod())
				{
					return;
				}
				if (branch2.State == ActiveAudioUnitState.ReadyToPlay && IsRestrictedAndCannotPlay())
				{
					branch2.End(allowAttemptToLoop: false);
				}
				if (branch2.Completed)
				{
					return;
				}
				aggregateData.Aggregate(audioUnit2, branch2, activeAudioUnit.AudioChannel);
				int num5;
				object obj;
				if (audioUnit2.Effects.HasFlag(AudioEffects.CopyEffectsFromOtherAudioUnit))
				{
					num5 = ((audioUnit2.CopyEffects != null) ? 1 : 0);
					if (num5 != 0)
					{
						obj = AudioManager.Instance.GetAudioUnitByGUID(audioUnit2.CopyEffects.AudioUnitToCopyEffectsFrom);
						goto IL_00fc;
					}
				}
				else
				{
					num5 = 0;
				}
				obj = null;
				goto IL_00fc;
				IL_00fc:
				AudioUnit audioUnit3 = (AudioUnit)obj;
				if (num5 != 0 && audioUnit3 != null)
				{
					aggregateData.Aggregate(audioUnit3, branch2, null);
				}
				if (branch2.AudioUnit.Effects.HasFlag(AudioEffects.DuckChannelWhenPlaying) && branch2.AudioUnit.ChannelsToDuck != null)
				{
					AudioEffectDuckChannel[] channelsToDuck = branch2.AudioUnit.ChannelsToDuck;
					foreach (AudioEffectDuckChannel audioEffectDuckChannel in channelsToDuck)
					{
						AudioManager.Instance.DuckChannel(audioEffectDuckChannel.ChannelGUID, branch2.AudioUnit.GUID, audioEffectDuckChannel.VolumeVariation);
					}
				}
				if (branch2.Branches == null && audioUnit2.Type != AudioUnitType.Single && audioUnit2.Type != AudioUnitType.VoiceOver && audioUnit2.Type != AudioUnitType.Footstep)
				{
					branch2.Branches = new List<AudioUnitSolvingBranch>();
					AudioUnit[] container = audioUnit2.Container;
					foreach (AudioUnit audioUnit4 in container)
					{
						branch2.Branches.Add(new AudioUnitSolvingBranch
						{
							AudioUnit = audioUnit4,
							Position = branch2.Position,
							AudioSpatialization = branch2.AudioSpatialization,
							UserData = branch2.UserData
						});
					}
				}
				bool flag = false;
				if (audioUnit2.Type == AudioUnitType.Single || audioUnit2.Type == AudioUnitType.VoiceOver || audioUnit2.Type == AudioUnitType.Footstep)
				{
					if (branch2.State == ActiveAudioUnitState.ReadyToPlay)
					{
						if (branch2.AudioSpatialization != null && audioUnit2.Effects.HasFlag(AudioEffects.CanPlayIfTooFar) && audioUnit2.CanPlayIfTooFar == CanPlayIfTooFar.WaitToBeClose && branch2.Position != default(Vector3) && Vector3.Distance(PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.transform.position, branch2.Position) > branch2.AudioSpatialization.MaxDistance)
						{
							return;
						}
						ulong num6 = branch2.AudioUnit.AudioAsset;
						if (audioUnit2.Type == AudioUnitType.VoiceOver)
						{
							num6 = VoiceOverManager.Instance.GetVoiceOverAudioAssetToPlay(audioUnit2, branch2.UserData);
						}
						else if (audioUnit2.Type == AudioUnitType.Footstep)
						{
							num6 = FootstepManager.Instance.GetFootstepAudioAssetToPlay(audioUnit2.GUID, branch2.UserData);
						}
						AssetData asset = AssetManager.Instance.GetAsset(num6);
						if (asset == null)
						{
							branch2.State = ActiveAudioUnitState.Ended;
							return;
						}
						if (!asset.IsLoaded)
						{
							if (!asset.IsLoading)
							{
								asset.TriggerLoadProcess();
							}
							return;
						}
						branch2.Start();
						branch2.AudioInstance = audioManager.CreateAudioInstance(branch2.AudioUnit, activeAudioUnit.InstanceID, num6, activeAudioUnit.RootBranch.AudioUnit.GUID);
						branch2.AudioInstance.InitSpatialization(branch2.Position, branch2.AudioSpatialization);
						if (branch2.AudioInstance.AudioSource.clip != null)
						{
							branch2.AudioInstance.AudioSource.time = 0f;
							branch2.AudioInstance.AudioSource.Play();
							if (audioUnit2.Effects.HasFlag(AudioEffects.RandomStartTime) && audioUnit2.RandomStartTime != null)
							{
								float length = branch2.AudioInstance.AudioSource.clip.length;
								branch2.AudioInstance.AudioSource.time = Random.Range(length * audioUnit2.RandomStartTime.RandomStartTimeMin, length * audioUnit2.RandomStartTime.RandomStartTimeMax);
							}
						}
					}
					if (branch2.State == ActiveAudioUnitState.Playing)
					{
						if (branch2.AudioInstance == null)
						{
							branch2.State = ActiveAudioUnitState.Ended;
							return;
						}
						float num7 = 1f;
						if (activeAudioUnit.AudioChannel != null)
						{
							switch (activeAudioUnit.AudioChannel.TiedToUserOptionsSlider)
							{
							case SoundUserOptionSliders.Music:
								num7 = soundSettings.MusicVolume * 0.01f;
								break;
							case SoundUserOptionSliders.UI:
								num7 = soundSettings.UIVolume * 0.01f;
								break;
							case SoundUserOptionSliders.VoiceOvers:
								num7 = soundSettings.VoiceOversVolume * 0.01f;
								break;
							case SoundUserOptionSliders.Ambiance:
								num7 = soundSettings.AmbianceVolume * 0.01f;
								break;
							}
						}
						float linearVolume = aggregateData.GetLinearVolume();
						branch2.AudioInstance.AudioSource.volume = linearVolume * num7 * soundSettings.MasterVolume * 0.01f;
						float linearPitch = aggregateData.GetLinearPitch();
						branch2.AudioInstance.AudioSource.pitch = linearPitch;
						branch2.AudioInstance.AudioSource.panStereo = aggregateData.StereoPan;
						if (aggregateData.OverridingSpatialBlend)
						{
							branch2.AudioInstance.AudioSource.spatialBlend = aggregateData.SpatialBlend;
						}
						AudioLowPassFilter component = branch2.AudioInstance.AudioSource.GetComponent<AudioLowPassFilter>();
						AudioHighPassFilter component2 = branch2.AudioInstance.AudioSource.GetComponent<AudioHighPassFilter>();
						if (branch2.AudioInstance != null && aggregateData.UsingPassFilters && component != null && component2 != null)
						{
							bool enabled = (component.enabled = aggregateData.UsingPassFilters);
							component2.enabled = enabled;
							component.cutoffFrequency = Mathf.Clamp(aggregateData.LowPassCuttoffFrequency, 10f, 22000f);
							component.lowpassResonanceQ = aggregateData.LowPassResonanceQ;
							component2.cutoffFrequency = Mathf.Clamp(aggregateData.HighPassCuttoffFrequency, 10f, 22000f);
							component2.highpassResonanceQ = aggregateData.HighPassResonanceQ;
						}
						if (activeAudioUnit.AudioChannel != null && activeAudioUnit.AudioChannel.PauseAudioWhenTimeIsPaused)
						{
							if (!ParaTime.IsPaused && !branch2.AudioInstance.AudioSource.isPlaying)
							{
								branch2.AudioInstance.AudioSource.UnPause();
							}
							else if (ParaTime.IsPaused && branch2.AudioInstance.AudioSource.isPlaying)
							{
								branch2.AudioInstance.AudioSource.Pause();
							}
						}
						bool flag2 = !branch2.AudioInstance.AudioSource.isPlaying && branch2.AudioInstance.AudioSource.time == 0f;
						if (branch2.AudioUnit.Effects.HasFlag(AudioEffects.StopConditions) && branch2.AudioUnit.StopConditions != null && ContextEvaluationManager.Instance.Evaluate(branch2.AudioUnit.StopConditions.Requirements, default(ContextData)))
						{
							bool num8 = branch2.AudioUnit.StopConditions.CanOnlyStopOnTheBeat && branch2.AudioUnit.StopConditions.BeatTimeIntervalInSeconds > 0f;
							float num9 = Time.unscaledDeltaTime * 8f;
							bool flag3 = branch2.AudioInstance.AudioSource.time % branch2.AudioUnit.StopConditions.BeatTimeIntervalInSeconds < num9;
							if (!num8 || flag3)
							{
								flag2 = true;
								flag = true;
							}
						}
						if (flag2)
						{
							branch2.State = ActiveAudioUnitState.Ended;
						}
					}
					if (branch2.State == ActiveAudioUnitState.Ended)
					{
						audioManager.TerminateAndPoolAudioInstance(branch2.AudioInstance);
						branch2.End(!flag);
					}
				}
				else if (audioUnit2.Type == AudioUnitType.Multiple)
				{
					if (branch2.State == ActiveAudioUnitState.ReadyToPlay)
					{
						branch2.Start();
					}
					bool flag4 = true;
					foreach (AudioUnitSolvingBranch branch3 in branch2.Branches)
					{
						GoThroughBranchesRecursively(branch3, aggregateData);
						if (!branch3.Completed)
						{
							flag4 = false;
						}
					}
					if (flag4)
					{
						branch2.End();
					}
				}
				else if (audioUnit2.Type == AudioUnitType.SequenceContainer)
				{
					if (branch2.State == ActiveAudioUnitState.ReadyToPlay)
					{
						branch2.Start();
					}
					if (branch2.CurrentSequenceContainerIndex < branch2.Branches.Count)
					{
						AudioUnitSolvingBranch audioUnitSolvingBranch = branch2.Branches[branch2.CurrentSequenceContainerIndex];
						GoThroughBranchesRecursively(audioUnitSolvingBranch, aggregateData);
						if (audioUnitSolvingBranch.Completed)
						{
							branch2.CurrentSequenceContainerIndex++;
						}
					}
					if (branch2.CurrentSequenceContainerIndex >= branch2.Branches.Count)
					{
						branch2.End();
					}
				}
				else if (audioUnit2.Type == AudioUnitType.RandomContainer)
				{
					if (branch2.State == ActiveAudioUnitState.ReadyToPlay)
					{
						branch2.Start();
					}
					if (branch2.Branches.Count > 0)
					{
						AudioUnitSolvingBranch audioUnitSolvingBranch2 = branch2.Branches[branch2.GetRandomContainerIndex()];
						GoThroughBranchesRecursively(audioUnitSolvingBranch2, aggregateData);
						if (audioUnitSolvingBranch2.Completed)
						{
							branch2.End();
						}
					}
					else
					{
						branch2.End();
					}
				}
				else if (audioUnit2.Type == AudioUnitType.SwitchContainer)
				{
					if (branch2.State == ActiveAudioUnitState.ReadyToPlay)
					{
						branch2.Start();
					}
					if (audioUnit2.SwitchTransition != null && audioUnit2.SwitchTransition.CanTransition)
					{
						if (branch2.ActiveSwitchContainerTimers == null)
						{
							branch2.ActiveSwitchContainerTimers = new List<float>();
						}
						while (branch2.ActiveSwitchContainerTimers.Count < branch2.Branches.Count)
						{
							branch2.ActiveSwitchContainerTimers.Add(-1f);
						}
						int currentSwitchContainerIndex = branch2.GetCurrentSwitchContainerIndex();
						for (int m = 0; m < branch2.ActiveSwitchContainerTimers.Count; m++)
						{
							if (currentSwitchContainerIndex != branch2.LastSwitchContainerIndex && m == currentSwitchContainerIndex)
							{
								AudioUnitSolvingBranch audioUnitSolvingBranch3 = branch2.Branches[m];
								if (!audioUnit2.SwitchTransition.OnlyFadeInIfTrackWasAlreadyStarted || (audioUnitSolvingBranch3.AudioInstance != null && audioUnitSolvingBranch3.AudioInstance.AudioSource.time > 0.1f))
								{
									branch2.ActiveSwitchContainerTimers[m] = ((branch2.ActiveSwitchContainerTimers[m] < audioUnit2.SwitchTransition.FadeOutDuration && branch2.ActiveSwitchContainerTimers[m] > 0f) ? (audioUnit2.SwitchTransition.TransitionDuration + (1f - branch2.ActiveSwitchContainerTimers[m] / audioUnit2.SwitchTransition.FadeOutDuration) * audioUnit2.SwitchTransition.FadeInDuration) : 0f);
								}
								else
								{
									branch2.ActiveSwitchContainerTimers[m] = audioUnit2.SwitchTransition.TransitionDuration + audioUnit2.SwitchTransition.FadeInDuration;
								}
							}
							else if (currentSwitchContainerIndex != branch2.LastSwitchContainerIndex && m == branch2.LastSwitchContainerIndex)
							{
								branch2.ActiveSwitchContainerTimers[m] = ((branch2.ActiveSwitchContainerTimers[m] < audioUnit2.SwitchTransition.FadeInDuration + audioUnit2.SwitchTransition.TransitionDuration && branch2.ActiveSwitchContainerTimers[m] > audioUnit2.SwitchTransition.TransitionDuration) ? ((1f - (branch2.ActiveSwitchContainerTimers[m] - audioUnit2.SwitchTransition.TransitionDuration) / audioUnit2.SwitchTransition.FadeInDuration) * audioUnit2.SwitchTransition.FadeOutDuration) : 0f);
							}
							else if (currentSwitchContainerIndex == branch2.LastSwitchContainerIndex && branch2.ActiveSwitchContainerTimers[m] >= 0f)
							{
								branch2.ActiveSwitchContainerTimers[m] += Time.unscaledDeltaTime;
							}
						}
						bool flag5 = true;
						for (int n = 0; n < branch2.Branches.Count; n++)
						{
							float num10 = branch2.ActiveSwitchContainerTimers[n];
							if (num10 >= 0f)
							{
								AudioUnitSolvingBranch audioUnitSolvingBranch4 = branch2.Branches[n];
								ParentContainerAggregateData aggregateData2 = aggregateData;
								bool flag6 = false;
								float num11 = 0f;
								bool flag7 = n == currentSwitchContainerIndex;
								if (audioUnit2.SwitchTransition != null && audioUnit2.SwitchTransition.CanTransition)
								{
									if (flag7)
									{
										float num12 = Mathf.InverseLerp(audioUnit2.SwitchTransition.TransitionDuration, audioUnit2.SwitchTransition.TransitionDuration + audioUnit2.SwitchTransition.FadeInDuration, num10);
										num11 = (1f - num12) * -96f;
									}
									else
									{
										num11 = Mathf.InverseLerp(0f, audioUnit2.SwitchTransition.FadeOutDuration, num10) * -96f;
										if (audioUnit2.SwitchTransition.StopAudioUnitAfterFadeOut && num10 > audioUnit2.SwitchTransition.FadeOutDuration)
										{
											flag6 = true;
										}
									}
								}
								else
								{
									num11 = (flag7 ? 0f : (-96f));
									if (!flag7)
									{
										flag6 = true;
									}
								}
								aggregateData2.Volume += num11;
								if (flag6)
								{
									audioManager.TerminateAndPoolAudioInstance(audioUnitSolvingBranch4.AudioInstance);
									audioManager.TerminateBranches(audioUnitSolvingBranch4.Branches);
									audioUnitSolvingBranch4.End(allowAttemptToLoop: false);
									audioUnitSolvingBranch4.State = ActiveAudioUnitState.ReadyToPlay;
									branch2.ActiveSwitchContainerTimers[n] = -1f;
								}
								else
								{
									GoThroughBranchesRecursively(audioUnitSolvingBranch4, aggregateData2);
								}
								if (!audioUnitSolvingBranch4.Completed)
								{
									flag5 = false;
								}
							}
						}
						if (flag5)
						{
							branch2.End();
						}
						branch2.LastSwitchContainerIndex = currentSwitchContainerIndex;
					}
					else
					{
						if (branch2.StaticSwitchContainerIndex > -1 && branch2.StaticSwitchContainerIndex < branch2.Branches.Count)
						{
							AudioUnitSolvingBranch audioUnitSolvingBranch5 = branch2.Branches[branch2.StaticSwitchContainerIndex];
							GoThroughBranchesRecursively(audioUnitSolvingBranch5, aggregateData);
							if (audioUnitSolvingBranch5.Completed)
							{
								branch2.End();
							}
						}
						else
						{
							branch2.End();
						}
						branch2.LastSwitchContainerIndex = branch2.StaticSwitchContainerIndex;
					}
				}
				bool IsRestrictedAndCannotPlay()
				{
					if (!audioUnit2.Effects.HasFlag(AudioEffects.PlayRestriction) || audioUnit2.PlayRestriction == null || !AudioManager.Instance.LastPlayedData.ContainsKey(audioUnit2.GUID))
					{
						return false;
					}
					AudioUserActionData audioUserActionData = AudioManager.Instance.LastPlayedData[audioUnit2.GUID];
					AudioEffectRestriction playRestriction = audioUnit2.PlayRestriction;
					if (playRestriction.ValueType == AudioVariableTypes.TimeSinceLastPlayed)
					{
						return Time.unscaledTime - audioUserActionData.UnscaledTime < playRestriction.MinimumValueDifferenceAllowed;
					}
					if (branch2.UserData != null)
					{
						if (playRestriction.ValueType == AudioVariableTypes.Float)
						{
							return Mathf.Abs(branch2.UserData.Float - audioUserActionData.Float) < playRestriction.MinimumValueDifferenceAllowed;
						}
						if (playRestriction.ValueType == AudioVariableTypes.Float2)
						{
							return Mathf.Abs(branch2.UserData.Float2 - audioUserActionData.Float2) < playRestriction.MinimumValueDifferenceAllowed;
						}
						if (playRestriction.ValueType == AudioVariableTypes.Vector2)
						{
							return Vector2.Distance(branch2.UserData.Vector2, audioUserActionData.Vector2) < playRestriction.MinimumValueDifferenceAllowed;
						}
						if (playRestriction.ValueType == AudioVariableTypes.Vector3)
						{
							return Vector2.Distance(branch2.UserData.Vector3, audioUserActionData.Vector3) < playRestriction.MinimumValueDifferenceAllowed;
						}
					}
					return false;
				}
			}
		}
	}
}
