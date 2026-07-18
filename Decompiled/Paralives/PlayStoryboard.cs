using System.Collections.Generic;
using System.Linq;
using Paralives.UIAnimations;
using Setting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayStoryboard : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		StoryboardManager instance = StoryboardManager.Instance;
		instance.CurrentlyPlayingStoryboardTimeOfDay = -1f;
		instance.CurrentlyPlayingStoryboardTimeSpeed = 1f;
		instance.CurrentlyPlayingStoryboardCameraIsOrthographic = false;
		instance.CurrentlyPlayingStoryboardCameraFieldOfView = -1f;
		instance.CurrentlyPlayingStoryboardCameraOrthographicSize = -1f;
		instance.CurrentlyPlayingStoryboardLocksCameraMovement = false;
		instance.CurrentlyPlayingStoryboardSpatialBlendForAudioDiegeticTransition = 1f;
		instance.CurrentlyPlayingStoryboardOverridesFogIntensity = false;
		instance.CurrentlyPlayingStoryboardOverridesFogColor = false;
		instance.InStoryboardWithActiveCamera = false;
		if (!instance.IsCurrentlyPlayingStoryboards)
		{
			return;
		}
		Storyboards storyboards = Settings.Get<Storyboards>();
		UIStoryboards uIStoryboards = UI.Get<UIStoryboards>(player.PlayerIndex);
		int index = 0;
		bool flag = false;
		bool flag2 = false;
		bool isVisible = false;
		for (int i = 0; i < StoryboardManager.Instance.CurrentlyPlayingStoryboards.Count; i++)
		{
			StoryboardPlayingData storyboardPlayingData = StoryboardManager.Instance.CurrentlyPlayingStoryboards[i];
			Storyboard storyboardByGUID = storyboards.GetStoryboardByGUID(storyboardPlayingData.StoryboardGUID);
			float playbackTime = storyboardPlayingData.PlaybackTime;
			float storyboardTotalDuration = instance.GetStoryboardTotalDuration(storyboardByGUID);
			if (storyboardByGUID.StoryboardElements != null && storyboardByGUID.StoryboardElements.Length != 0)
			{
				List<(float, float, float, float)> list = new List<(float, float, float, float)>();
				StoryboardElement[] storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement in storyboardElements)
				{
					if (storyboardElement.Type == StoryboardElementType.TimeSpeed && instance.IsElementPlaying(playbackTime, storyboardElement))
					{
						float progressRatio = instance.GetProgressRatio(playbackTime, storyboardElement);
						list.Add((storyboardElement.Time, storyboardElement.Duration, progressRatio, storyboardElement.TimeSpeed));
					}
				}
				if (list.Count >= 2)
				{
					bool num = list[0].Item1 <= list[1].Item1;
					(float, float, float, float) tuple = (num ? list[0] : list[1]);
					(float, float, float, float) tuple2 = (num ? list[1] : list[0]);
					float item = tuple2.Item1;
					float b = tuple.Item1 + tuple.Item2;
					float t = Mathf.InverseLerp(item, b, playbackTime);
					instance.CurrentlyPlayingStoryboardTimeSpeed = Mathf.Lerp(tuple.Item4, tuple2.Item4, t);
				}
				else if (list.Count == 1)
				{
					instance.CurrentlyPlayingStoryboardTimeSpeed = list[0].Item4;
				}
				else if (list.Count == 0 && storyboardByGUID.TimeSpeed != 1f)
				{
					instance.CurrentlyPlayingStoryboardTimeSpeed = storyboardByGUID.TimeSpeed;
				}
				List<(float, float, float, float)> list2 = new List<(float, float, float, float)>();
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement2 in storyboardElements)
				{
					if (storyboardElement2.Type == StoryboardElementType.TimeOfDay && instance.IsElementPlaying(playbackTime, storyboardElement2))
					{
						float progressRatio2 = instance.GetProgressRatio(playbackTime, storyboardElement2);
						list2.Add((storyboardElement2.Time, storyboardElement2.Duration, progressRatio2, storyboardElement2.TimeOfDay));
					}
				}
				if (list2.Count >= 2)
				{
					bool num2 = list2[0].Item1 <= list2[1].Item1;
					(float, float, float, float) tuple3 = (num2 ? list2[0] : list2[1]);
					(float, float, float, float) tuple4 = (num2 ? list2[1] : list2[0]);
					float item2 = tuple4.Item1;
					float b2 = tuple3.Item1 + tuple3.Item2;
					float t2 = Mathf.InverseLerp(item2, b2, playbackTime);
					instance.CurrentlyPlayingStoryboardTimeOfDay = Mathf.Lerp(tuple3.Item4, tuple4.Item4, t2);
				}
				else if (list2.Count == 1)
				{
					instance.CurrentlyPlayingStoryboardTimeOfDay = list2[0].Item4;
				}
				List<(float, float, float, float, float, float)> list3 = new List<(float, float, float, float, float, float)>();
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement3 in storyboardElements)
				{
					if (storyboardElement3.Type == StoryboardElementType.DepthOfField && instance.IsElementPlaying(playbackTime, storyboardElement3) && storyboardElement3.DepthOfField != null)
					{
						float progressRatio3 = instance.GetProgressRatio(playbackTime, storyboardElement3);
						list3.Add((storyboardElement3.Time, storyboardElement3.Duration, progressRatio3, storyboardElement3.DepthOfField.FocusDistance, storyboardElement3.DepthOfField.FocalLength, storyboardElement3.DepthOfField.Aperture));
					}
				}
				if (list3.Count >= 2)
				{
					bool num3 = list3[0].Item1 <= list3[1].Item1;
					(float, float, float, float, float, float) tuple5 = (num3 ? list3[0] : list3[1]);
					(float, float, float, float, float, float) tuple6 = (num3 ? list3[1] : list3[0]);
					float item3 = tuple6.Item1;
					float b3 = tuple5.Item1 + tuple5.Item2;
					float t3 = Mathf.InverseLerp(item3, b3, playbackTime);
					ParaDepthOfField depthOfFieldData = new ParaDepthOfField
					{
						Mode = DepthOfFieldMode.Bokeh,
						FocusDistance = Mathf.Lerp(tuple5.Item4, tuple6.Item4, t3),
						FocalLength = (int)Mathf.Lerp(tuple5.Item5, tuple6.Item5, t3),
						Aperture = Mathf.Lerp(tuple5.Item6, tuple6.Item6, t3),
						BladeCount = 5,
						BladeCurvature = 1f,
						BladeRotation = 0
					};
					PostProcessingManager.Instance.AddMainDepthOfFiledFilter(depthOfFieldData);
					flag = true;
				}
				else if (list3.Count == 1)
				{
					ParaDepthOfField depthOfFieldData2 = new ParaDepthOfField
					{
						Mode = DepthOfFieldMode.Bokeh,
						FocusDistance = list3[0].Item4,
						FocalLength = (int)list3[0].Item5,
						Aperture = list3[0].Item6,
						BladeCount = 5,
						BladeCurvature = 1f,
						BladeRotation = 0
					};
					PostProcessingManager.Instance.AddMainDepthOfFiledFilter(depthOfFieldData2);
					flag = true;
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement4 in storyboardElements)
				{
					if (storyboardElement4.Type == StoryboardElementType.Filter && instance.IsElementPlaying(playbackTime, storyboardElement4) && storyboardElement4.Filter != null)
					{
						PostProcessingManager.Instance.AddFilter(storyboardElement4.Filter.Filter, isOnlyFilter: true);
						PostProcessingManager.Instance.SetFilterWeight(storyboardElement4.Filter.Filter, storyboardElement4.Filter.FilterIntensity);
						flag2 = true;
					}
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement5 in storyboardElements)
				{
					if (storyboardElement5.Type == StoryboardElementType.CameraShake && instance.IsElementPlaying(playbackTime, storyboardElement5))
					{
						player.ShakeCamera(storyboardElement5.CameraShakeProfile);
					}
				}
				List<(float, float, float, bool, float, float)> list4 = new List<(float, float, float, bool, float, float)>();
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement6 in storyboardElements)
				{
					if (storyboardElement6.Type == StoryboardElementType.CameraPerspective && instance.IsElementPlaying(playbackTime, storyboardElement6))
					{
						float progressRatio4 = instance.GetProgressRatio(playbackTime, storyboardElement6);
						float t4 = progressRatio4;
						if (storyboardElement6.CurveType == CurveType.CurvePresets)
						{
							t4 = AnimationEasing.CalculateEasing(storyboardElement6.EasingPreset, 0f, 1f, progressRatio4);
						}
						else if (storyboardElement6.CurveType == CurveType.CustomCurve)
						{
							t4 = storyboardElement6.CustomCurve.Evaluate(progressRatio4);
						}
						float item4 = Mathf.Lerp(storyboardElement6.FieldOfViewAtStart, storyboardElement6.FieldOfViewAtEnd, t4);
						float item5 = Mathf.Lerp(storyboardElement6.OrthographicSizeAtStart, storyboardElement6.OrthographicSizeAtEnd, t4);
						list4.Add((storyboardElement6.Time, storyboardElement6.Duration, progressRatio4, storyboardElement6.IsOrthographic, item4, item5));
					}
				}
				if (list4.Count >= 2)
				{
					bool num4 = list4[0].Item1 <= list4[1].Item1;
					(float, float, float, bool, float, float) tuple7 = (num4 ? list4[0] : list4[1]);
					(float, float, float, bool, float, float) tuple8 = (num4 ? list4[1] : list4[0]);
					float item6 = tuple8.Item1;
					float b4 = tuple7.Item1 + tuple7.Item2;
					float t5 = Mathf.InverseLerp(item6, b4, playbackTime);
					instance.CurrentlyPlayingStoryboardCameraIsOrthographic = tuple7.Item4;
					instance.CurrentlyPlayingStoryboardCameraFieldOfView = Mathf.Lerp(tuple7.Item5, tuple8.Item5, t5);
					instance.CurrentlyPlayingStoryboardCameraOrthographicSize = Mathf.Lerp(tuple7.Item6, tuple8.Item6, t5);
				}
				else if (list4.Count == 1)
				{
					instance.CurrentlyPlayingStoryboardCameraIsOrthographic = list4[0].Item4;
					instance.CurrentlyPlayingStoryboardCameraFieldOfView = list4[0].Item5;
					instance.CurrentlyPlayingStoryboardCameraOrthographicSize = list4[0].Item6;
				}
				List<(float, float, float, Vector3, Quaternion)> list5 = new List<(float, float, float, Vector3, Quaternion)>();
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement7 in storyboardElements)
				{
					if (storyboardElement7.Type != StoryboardElementType.Camera || !instance.IsElementPlaying(playbackTime, storyboardElement7))
					{
						continue;
					}
					Vector3 vector = storyboardElement7.StartPosition;
					if (storyboardElement7.StartPositionIsRelativeToCharacterOrItemOfGUID != 0L)
					{
						AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(storyboardElement7.StartPositionIsRelativeToCharacterOrItemOfGUID);
						if (characterByGUID != null)
						{
							vector = characterByGUID.Data.Position + vector;
						}
						else
						{
							ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID((int)storyboardElement7.StartPositionIsRelativeToCharacterOrItemOfGUID);
							if (itemByInstanceID != null)
							{
								vector = itemByInstanceID.transform.position + vector;
							}
						}
					}
					Vector3 vector2 = storyboardElement7.EndPosition;
					if (storyboardElement7.StartPositionIsRelativeToCharacterOrItemOfGUID != 0L)
					{
						AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(storyboardElement7.StartPositionIsRelativeToCharacterOrItemOfGUID);
						if (characterByGUID2 != null)
						{
							vector2 = characterByGUID2.Data.Position + vector2;
						}
						else
						{
							ItemObjectRoot itemByInstanceID2 = ItemManager.Instance.GetItemByInstanceID((int)storyboardElement7.StartPositionIsRelativeToCharacterOrItemOfGUID);
							if (itemByInstanceID2 != null)
							{
								vector2 = itemByInstanceID2.transform.position + vector2;
							}
						}
					}
					float progressRatio5 = instance.GetProgressRatio(playbackTime, storyboardElement7);
					float t6 = progressRatio5;
					if (storyboardElement7.CurveType == CurveType.CurvePresets)
					{
						t6 = AnimationEasing.CalculateEasing(storyboardElement7.EasingPreset, 0f, 1f, progressRatio5);
					}
					else if (storyboardElement7.CurveType == CurveType.CustomCurve)
					{
						t6 = storyboardElement7.CustomCurve.Evaluate(progressRatio5);
					}
					Vector3 vector3 = Vector3.Lerp(vector, vector2, t6);
					Quaternion quaternion = Quaternion.Lerp(storyboardElement7.StartRotation, storyboardElement7.EndRotation, t6);
					if (storyboardElement7.FadeInOut != null)
					{
						Transform cameraTransform = PlayerManager.Instance.HybridPlayer1.HybridCamera.FreeCamera.CameraTransform;
						float timeElapsedInsideElement = instance.GetTimeElapsedInsideElement(playbackTime, storyboardElement7);
						float remainingTimeInsideElement = instance.GetRemainingTimeInsideElement(playbackTime, storyboardElement7);
						if (storyboardElement7.FadeInOut.OutDuration > 0f && remainingTimeInsideElement <= storyboardElement7.FadeInOut.OutDuration)
						{
							float value = remainingTimeInsideElement / storyboardElement7.FadeInOut.OutDuration;
							value = AnimationEasing.CalculateEasing(storyboardElement7.FadeInOut.OutEasing, 0f, 1f, value);
							vector3 = Vector3.Lerp(cameraTransform.position, vector3, value);
							quaternion = Quaternion.Lerp(cameraTransform.rotation, quaternion, value);
						}
						else if (storyboardElement7.FadeInOut.InDuration > 0f && timeElapsedInsideElement <= storyboardElement7.FadeInOut.InDuration)
						{
							float value2 = timeElapsedInsideElement / storyboardElement7.FadeInOut.InDuration;
							value2 = AnimationEasing.CalculateEasing(storyboardElement7.FadeInOut.InEasing, 0f, 1f, value2);
							vector3 = Vector3.Lerp(cameraTransform.position, vector3, value2);
							quaternion = Quaternion.Lerp(cameraTransform.rotation, quaternion, value2);
						}
					}
					list5.Add((storyboardElement7.Time, storyboardElement7.Duration, progressRatio5, vector3, quaternion));
				}
				if (list5.Count >= 2)
				{
					bool num5 = list5[0].Item1 <= list5[1].Item1;
					(float, float, float, Vector3, Quaternion) tuple9 = (num5 ? list5[0] : list5[1]);
					(float, float, float, Vector3, Quaternion) tuple10 = (num5 ? list5[1] : list5[0]);
					float item7 = tuple10.Item1;
					float b5 = tuple9.Item1 + tuple9.Item2;
					float t7 = Mathf.InverseLerp(item7, b5, playbackTime);
					instance.StoryboardCameraPosition = Vector3.Lerp(tuple9.Item4, tuple10.Item4, t7);
					instance.StoryboardCameraRotation = Quaternion.Lerp(tuple9.Item5, tuple10.Item5, t7);
					instance.InStoryboardWithActiveCamera = true;
				}
				else if (list5.Count == 1)
				{
					(float, float, float, Vector3, Quaternion) tuple11 = list5[0];
					instance.StoryboardCameraPosition = tuple11.Item4;
					instance.StoryboardCameraRotation = tuple11.Item5;
					instance.InStoryboardWithActiveCamera = true;
				}
				else if (list5.Count == 0)
				{
					HybridPlayer hybridPlayer = PlayerManager.Instance.HybridPlayer1;
					instance.StoryboardCameraPosition = hybridPlayer.HybridCamera.FreeCamera.CameraTransform.position;
					instance.StoryboardCameraRotation = hybridPlayer.HybridCamera.FreeCamera.CameraTransform.rotation;
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement8 in storyboardElements)
				{
					if (storyboardElement8.Type == StoryboardElementType.PlayerViewPosition && instance.IsElementPlaying(playbackTime, storyboardElement8) && storyboardElement8.PlayerView != null)
					{
						HybridPlayer hybridPlayer2 = PlayerManager.Instance.GetHybridPlayer(0);
						hybridPlayer2.HybridCamera.FreeCamera.LookTarget.position = storyboardElement8.PlayerView.CameraPosition;
						hybridPlayer2.HybridCamera.FreeCamera.LookTarget.localEulerAngles = storyboardElement8.PlayerView.CameraRotation;
						hybridPlayer2.HybridCamera.FreeCamera.Distance = storyboardElement8.PlayerView.CameraDistance;
						hybridPlayer2.HybridCamera.FreeCamera.TargetDistance = storyboardElement8.PlayerView.CameraDistance;
						hybridPlayer2.HybridCamera.FreeCamera.XAngleRatio = storyboardElement8.PlayerView.CameraXAngleRatio;
						hybridPlayer2.Player.SetLayerInLot(0uL, storyboardElement8.PlayerView.CurrentSelectedFloorLayer);
						instance.CurrentlyPlayingStoryboardLocksCameraMovement = true;
					}
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement9 in storyboardElements)
				{
					if (storyboardElement9.Type == StoryboardElementType.Text && instance.IsElementPlaying(playbackTime, storyboardElement9))
					{
						uIStoryboards.UIListStoryboardImageAndTextItems.GetItemAtIndex<UIStoryboardsImageAndTextItem>(index++).Init(storyboardElement9);
					}
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement10 in storyboardElements)
				{
					if (storyboardElement10.Type == StoryboardElementType.Image && instance.IsElementPlaying(playbackTime, storyboardElement10))
					{
						uIStoryboards.UIListStoryboardImageAndTextItems.GetItemAtIndex<UIStoryboardsImageAndTextItem>(index++).Init(storyboardElement10);
					}
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement11 in storyboardElements)
				{
					if (storyboardElement11.Type != StoryboardElementType.BlackBars || !instance.IsElementPlaying(playbackTime, storyboardElement11))
					{
						continue;
					}
					isVisible = true;
					if (storyboardElement11.FadeInOut != null)
					{
						AnimationScale[] uIContainerBlackBarAnimations = uIStoryboards.UIContainerBlackBarAnimations;
						foreach (AnimationScale obj in uIContainerBlackBarAnimations)
						{
							obj.DurationIn = storyboardElement11.FadeInOut.InDuration;
							obj.EaseTypeIn = (int)storyboardElement11.FadeInOut.InEasing;
							obj.DurationOut = storyboardElement11.FadeInOut.OutDuration;
							obj.EaseTypeOut = (int)storyboardElement11.FadeInOut.OutEasing;
						}
					}
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement12 in storyboardElements)
				{
					if (storyboardElement12.Type == StoryboardElementType.Fog && instance.IsElementPlaying(playbackTime, storyboardElement12) && storyboardElement12.Fog != null)
					{
						instance.CurrentlyPlayingStoryboardOverridesFogIntensity = true;
						instance.CurrentlyPlayingStoryboardFogIntensity = storyboardElement12.Fog.FogIntensity;
						instance.CurrentlyPlayingStoryboardOverridesFogColor = storyboardElement12.Fog.OverrideFogColor;
						instance.CurrentlyPlayingStoryboardFogColor = storyboardElement12.Fog.FogColor;
					}
				}
				Dictionary<ulong, CharacterMovedByStoryboard> charactersMovedByStoryboard = storyboardPlayingData.CharactersMovedByStoryboard;
				foreach (KeyValuePair<ulong, CharacterMovedByStoryboard> item9 in charactersMovedByStoryboard)
				{
					item9.Value.IsCurrentlyMoved = false;
					item9.Value.IsCurrentlyAnimated = false;
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement13 in storyboardElements)
				{
					if (storyboardElement13.Characters == null || storyboardElement13.Type != StoryboardElementType.CharacterPositionAndRotation || !instance.IsElementPlaying(playbackTime, storyboardElement13))
					{
						continue;
					}
					StoryboardCharacter[] characters = storyboardElement13.Characters;
					foreach (StoryboardCharacter storyboardCharacter in characters)
					{
						AssetCharacter characterByGUID3 = CharacterManager.Instance.GetCharacterByGUID(storyboardCharacter.Character);
						if (characterByGUID3 != null && (!storyboardByGUID.DoNotAnimateAndPositionCharactersOfOwnHousehold || !characterByGUID3.IsInHousehold))
						{
							if (!charactersMovedByStoryboard.ContainsKey(storyboardCharacter.Character))
							{
								charactersMovedByStoryboard.Add(storyboardCharacter.Character, new CharacterMovedByStoryboard());
							}
							CharacterMovedByStoryboard characterMovedByStoryboard = charactersMovedByStoryboard[storyboardCharacter.Character];
							if (!characterMovedByStoryboard.IsOriginalPositionSet)
							{
								characterMovedByStoryboard.IsOriginalPositionSet = true;
								characterMovedByStoryboard.OriginalPosition = characterByGUID3.Data.Position;
								characterMovedByStoryboard.OriginalRotation = characterByGUID3.Data.Rotation;
							}
							characterMovedByStoryboard.IsCurrentlyMoved = true;
							characterMovedByStoryboard.ShouldResetPositionIfCharacterIsNotAnimated = storyboardElement13.ShouldResetPositionIfCharacterIsNotAnimated;
							characterByGUID3.Data.Position = storyboardCharacter.CharacterPosition;
							characterByGUID3.Data.Rotation = storyboardCharacter.CharacterRotation;
						}
					}
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement14 in storyboardElements)
				{
					if (storyboardElement14.Type == StoryboardElementType.Audio && instance.IsEventElementReadyToPlay(storyboardPlayingData, storyboardElement14))
					{
						storyboardElement14.AudioContainer.Play();
					}
				}
				List<(float, float, float, float)> list6 = new List<(float, float, float, float)>();
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement15 in storyboardElements)
				{
					if (storyboardElement15.Type == StoryboardElementType.AudioDiegeticTransition && instance.IsElementPlaying(playbackTime, storyboardElement15))
					{
						float progressRatio6 = instance.GetProgressRatio(playbackTime, storyboardElement15);
						list6.Add((storyboardElement15.Time, storyboardElement15.Duration, progressRatio6, storyboardElement15.AudioDiegeticTransitionSpatialBlend));
					}
				}
				if (list6.Count >= 2)
				{
					bool num6 = list6[0].Item1 <= list6[1].Item1;
					(float, float, float, float) tuple12 = (num6 ? list6[0] : list6[1]);
					(float, float, float, float) tuple13 = (num6 ? list6[1] : list6[0]);
					float item8 = tuple13.Item1;
					float b6 = tuple12.Item1 + tuple12.Item2;
					float t8 = Mathf.InverseLerp(item8, b6, playbackTime);
					instance.CurrentlyPlayingStoryboardSpatialBlendForAudioDiegeticTransition = Mathf.Lerp(tuple12.Item4, tuple13.Item4, t8);
				}
				else if (list6.Count == 1)
				{
					instance.CurrentlyPlayingStoryboardSpatialBlendForAudioDiegeticTransition = list6[0].Item4;
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement16 in storyboardElements)
				{
					if ((storyboardElement16.Type != StoryboardElementType.Outcomes && storyboardElement16.Type != StoryboardElementType.CharacterOutcomes) || !instance.IsEventElementReadyToPlay(storyboardPlayingData, storyboardElement16) || storyboardElement16.Outcomes == null)
					{
						continue;
					}
					if (storyboardElement16.Type == StoryboardElementType.Outcomes)
					{
						Outcome[] outcomes = storyboardElement16.Outcomes;
						foreach (Outcome outcome in outcomes)
						{
							OutcomeManager.Instance.ProcessOutcome(outcome, default(OutcomeData));
						}
					}
					else
					{
						if (storyboardElement16.Type != StoryboardElementType.CharacterOutcomes)
						{
							continue;
						}
						StoryboardCharacter[] characters = storyboardElement16.Characters;
						foreach (StoryboardCharacter storyboardCharacter2 in characters)
						{
							Outcome[] outcomes = storyboardElement16.Outcomes;
							foreach (Outcome outcome2 in outcomes)
							{
								OutcomeManager.Instance.ProcessOutcome(outcome2, new OutcomeData
								{
									CharacterGUID = storyboardCharacter2.Character
								});
							}
						}
					}
				}
				Dictionary<int, ItemHiddenByStoryboard> itemsHiddenByStoryboard = storyboardPlayingData.ItemsHiddenByStoryboard;
				foreach (KeyValuePair<int, ItemHiddenByStoryboard> item10 in itemsHiddenByStoryboard)
				{
					item10.Value.WasHiddenLastFrame = item10.Value.IsCurrentlyHidden;
					item10.Value.IsCurrentlyHidden = false;
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement17 in storyboardElements)
				{
					if ((storyboardElement17.Type != StoryboardElementType.HideItem && storyboardElement17.Type != StoryboardElementType.AnimateItemAppearing) || !instance.IsElementPlaying(playbackTime, storyboardElement17) || !HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 0)
					{
						continue;
					}
					foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
					{
						foreach (ItemObjectRoot lotItem in ItemManager.Instance.GetLotItems(ownedLot))
						{
							if (!itemsHiddenByStoryboard.ContainsKey(lotItem.InstanceID))
							{
								itemsHiddenByStoryboard.Add(lotItem.InstanceID, new ItemHiddenByStoryboard
								{
									OriginalScale = lotItem.transform.localScale,
									ItemObjectRoot = lotItem
								});
							}
							if (storyboardElement17.Type != StoryboardElementType.HideItem)
							{
								continue;
							}
							bool flag3 = false;
							if (storyboardElement17.Items == null)
							{
								continue;
							}
							StoryboardItem[] items = storyboardElement17.Items;
							for (int k = 0; k < items.Length; k++)
							{
								if (items[k].ItemInstanceID == lotItem.InstanceID)
								{
									flag3 = true;
									break;
								}
							}
							if (flag3)
							{
								itemsHiddenByStoryboard[lotItem.InstanceID].IsCurrentlyHidden = true;
							}
						}
					}
					if (storyboardElement17.Type != StoryboardElementType.AnimateItemAppearing)
					{
						continue;
					}
					if (storyboardElement17.ItemAppearAnimation == null)
					{
						storyboardElement17.ItemAppearAnimation = new StoryboardItemAppearAnimation();
					}
					List<ItemHiddenByStoryboard> list7 = new List<ItemHiddenByStoryboard>();
					foreach (KeyValuePair<int, ItemHiddenByStoryboard> item11 in itemsHiddenByStoryboard)
					{
						bool flag4 = false;
						if (storyboardElement17.Items != null)
						{
							StoryboardItem[] items = storyboardElement17.Items;
							for (int k = 0; k < items.Length; k++)
							{
								if (items[k].ItemInstanceID == item11.Value.ItemObjectRoot.InstanceID)
								{
									flag4 = true;
									break;
								}
							}
						}
						if (storyboardElement17.ItemAppearAnimation.AssignedItemFiltering == StoryboardItemVisibilityAnimationAssignedItems.Off || (storyboardElement17.ItemAppearAnimation.AssignedItemFiltering == StoryboardItemVisibilityAnimationAssignedItems.OnlyAssignedItems && flag4) || (storyboardElement17.ItemAppearAnimation.AssignedItemFiltering == StoryboardItemVisibilityAnimationAssignedItems.AllButAssignedItems && !flag4))
						{
							list7.Add(item11.Value);
						}
					}
					if (storyboardElement17.ItemAppearAnimation.Animation == StoryboardItemVisibilityAnimation.OldToNew)
					{
						list7 = list7.OrderBy((ItemHiddenByStoryboard itemHiddenByStoryboard2) => itemHiddenByStoryboard2.ItemObjectRoot.InstanceID).ToList();
					}
					else if (storyboardElement17.ItemAppearAnimation.Animation == StoryboardItemVisibilityAnimation.LeftToRight)
					{
						Plane plane = default(Plane);
						plane.SetNormalAndPosition(storyboardElement17.ItemAppearAnimation.PivotNormal, storyboardElement17.ItemAppearAnimation.PivotPosition);
						list7 = list7.OrderBy((ItemHiddenByStoryboard itemHiddenByStoryboard2) => plane.GetDistanceToPoint(itemHiddenByStoryboard2.ItemObjectRoot.transform.position)).ToList();
					}
					if (storyboardElement17.ItemAppearAnimation.InvertOrder)
					{
						list7.Reverse();
					}
					for (int num7 = 0; num7 < list7.Count; num7++)
					{
						ItemHiddenByStoryboard itemHiddenByStoryboard = list7[num7];
						float num8 = Mathf.InverseLerp(storyboardElement17.Time + storyboardElement17.ItemAppearAnimation.StartDelayInSeconds, storyboardElement17.Time + storyboardElement17.Duration, playbackTime);
						float num9 = (float)num7 / (float)Mathf.Max(1, list7.Count - 1);
						itemHiddenByStoryboard.IsCurrentlyHidden = num9 >= num8;
						if (storyboardElement17.ItemAppearAnimation.PlayItemAppearAnimationTween && itemHiddenByStoryboard.WasHiddenLastFrame && !itemHiddenByStoryboard.IsCurrentlyHidden)
						{
							ItemObjectRoot itemObjectRoot = itemHiddenByStoryboard.ItemObjectRoot;
							Transform transform = itemObjectRoot.transform;
							AnimationTween animationTween = Settings.Get<Items>().GetItemByGUID(itemObjectRoot.CatalogueGUID).GetAnimationTween();
							if (animationTween != null)
							{
								itemObjectRoot.IsAnimated = true;
								ItemManager.Instance.AnimatedItems.AddUnique(new ItemAnimation
								{
									Item = itemObjectRoot,
									Tween = animationTween,
									StartingPosition = transform.localPosition,
									StartingRotation = transform.rotation,
									StartingScale = itemHiddenByStoryboard.OriginalScale
								});
							}
							else
							{
								itemObjectRoot.IsAnimated = false;
							}
						}
					}
				}
				foreach (KeyValuePair<int, ItemHiddenByStoryboard> item12 in itemsHiddenByStoryboard)
				{
					ItemHiddenByStoryboard value3 = item12.Value;
					value3.ItemObjectRoot.transform.localScale = (value3.IsCurrentlyHidden ? Vector3.zero : value3.OriginalScale);
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement18 in storyboardElements)
				{
					if (storyboardElement18.Type != StoryboardElementType.CharacterAnimation || !instance.IsElementPlaying(playbackTime, storyboardElement18) || storyboardElement18.Characters == null)
					{
						continue;
					}
					bool flag5 = true;
					StoryboardCharacter[] characters = storyboardElement18.Characters;
					foreach (StoryboardCharacter storyboardCharacter3 in characters)
					{
						CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(storyboardCharacter3.Character);
						if (loadedCharacterVisual == null)
						{
							flag5 = false;
						}
						else if (loadedCharacterVisual.CharacterAnimator == null)
						{
							flag5 = false;
						}
					}
					if (!flag5)
					{
						continue;
					}
					bool flag6 = instance.IsEventElementReadyToPlay(storyboardPlayingData, storyboardElement18);
					characters = storyboardElement18.Characters;
					foreach (StoryboardCharacter storyboardCharacter4 in characters)
					{
						AssetCharacter characterByGUID4 = CharacterManager.Instance.GetCharacterByGUID(storyboardCharacter4.Character);
						CharacterVisual loadedCharacterVisual2 = CharacterManager.Instance.GetLoadedCharacterVisual(storyboardCharacter4.Character);
						if (loadedCharacterVisual2 == null)
						{
							continue;
						}
						CharacterAnimator characterAnimator = loadedCharacterVisual2.CharacterAnimator;
						if (characterAnimator == null || (storyboardByGUID.DoNotAnimateAndPositionCharactersOfOwnHousehold && HouseholdManager.Instance.IsCharacterInCurrentHousehold(storyboardCharacter4.Character)))
						{
							continue;
						}
						if (flag6)
						{
							if (storyboardElement18.AnimationContainer != 0L)
							{
								characterByGUID4.Data.AnimationContainerNotTiedToAnAction = new AnimationContainerPlayingData
								{
									RootAnimationUnitGUID = storyboardElement18.AnimationContainer
								};
							}
							else
							{
								AssetAnimation assetAnimation = (AssetAnimation)AssetManager.Instance.GetAsset(storyboardElement18.Animation);
								if (assetAnimation == null)
								{
									continue;
								}
								characterAnimator.IsPlayingCheatAnimation = true;
								characterAnimator.PlayAnimation(assetAnimation.GUID, null, storyboardElement18.AnimationFadeInDuration).Events.OnEnd = delegate
								{
									characterAnimator.IsPlayingCheatAnimation = false;
								};
							}
						}
						if (storyboardElement18.FreezeAnimationPose)
						{
							foreach (CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer in loadedCharacterVisual2.CharacterAnimator.CurrentlyPlayingAnimationContainers)
							{
								currentlyPlayingAnimationContainer.CurrentAnimancerState.NormalizedTime = storyboardElement18.FreezeAnimationPoseNormalizedTime;
							}
						}
						if (charactersMovedByStoryboard.ContainsKey(storyboardCharacter4.Character))
						{
							charactersMovedByStoryboard[storyboardCharacter4.Character].IsCurrentlyAnimated = true;
						}
					}
				}
				foreach (KeyValuePair<ulong, CharacterMovedByStoryboard> item13 in charactersMovedByStoryboard)
				{
					CharacterMovedByStoryboard value4 = item13.Value;
					if ((!value4.IsCurrentlyMoved && storyboardByGUID.ResetCharacterPositionWhenNotExplicitelySet) || (!value4.IsCurrentlyAnimated && value4.ShouldResetPositionIfCharacterIsNotAnimated))
					{
						AssetCharacter characterByGUID5 = CharacterManager.Instance.GetCharacterByGUID(item13.Key);
						if (characterByGUID5 != null)
						{
							characterByGUID5.Data.Position = value4.OriginalPosition;
							characterByGUID5.Data.Rotation = value4.OriginalRotation;
						}
					}
				}
				storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement19 in storyboardElements)
				{
					if (storyboardElement19.Type != StoryboardElementType.CharacterInteraction || !instance.IsEventElementReadyToPlay(storyboardPlayingData, storyboardElement19) || storyboardElement19.Characters == null)
					{
						continue;
					}
					List<ulong> list8 = new List<ulong>();
					Vector3 vector4 = Vector3.zero;
					StoryboardCharacter[] characters = storyboardElement19.Characters;
					foreach (StoryboardCharacter storyboardCharacter5 in characters)
					{
						AssetCharacter character = AssetManager.Instance.GetCharacter(storyboardCharacter5.Character);
						if (character == null || (storyboardByGUID.DoNotAnimateAndPositionCharactersOfOwnHousehold && character.IsInHousehold))
						{
							continue;
						}
						list8.Add(storyboardCharacter5.Character);
						if (vector4 == Vector3.zero)
						{
							vector4 = character.Data.Position;
						}
						foreach (AssetCharacterDataInteraction item14 in character.Data.CurrentInteractionsInQueue)
						{
							item14.State = AssetCharacterDataInteractionState.ToBeCanceled;
						}
					}
					if (list8.Count > 0)
					{
						InteractionManager.NewInteractionValues newInteractionValues = new InteractionManager.NewInteractionValues
						{
							CurrentInteractionGUID = AssetManager.GetNewGUID(),
							InteractionSettingGUID = storyboardElement19.Interaction,
							Characters = list8,
							Target = new InteractionTarget
							{
								ItemInstanceID = storyboardElement19.InteractionItemInstanceID,
								WorldPosition = ((storyboardElement19.InteractionPosition == Vector3.zero) ? vector4 : storyboardElement19.InteractionPosition)
							}
						};
						InteractionManager.Instance.AddToInteractionQueueOfCharacters(list8, newInteractionValues);
					}
				}
			}
			if (instance.BenchmarkingDataPerCameraElement != null)
			{
				StoryboardElement storyboardElement20 = null;
				StoryboardElement[] storyboardElements = storyboardByGUID.StoryboardElements;
				foreach (StoryboardElement storyboardElement21 in storyboardElements)
				{
					if (storyboardElement21.Type == StoryboardElementType.Camera && instance.IsElementPlaying(playbackTime, storyboardElement21))
					{
						storyboardElement20 = storyboardElement21;
					}
				}
				if (storyboardElement20 != null)
				{
					StoryboardBenchmarkingData storyboardBenchmarkingData = null;
					foreach (StoryboardBenchmarkingData item15 in instance.BenchmarkingDataPerCameraElement)
					{
						if (item15.CameraElementGUID == storyboardElement20.GUID)
						{
							storyboardBenchmarkingData = item15;
							break;
						}
					}
					if (storyboardBenchmarkingData == null)
					{
						storyboardBenchmarkingData = new StoryboardBenchmarkingData
						{
							CameraElementGUID = storyboardElement20.GUID,
							CameraElementDisplayName = storyboardElement20.DisplayName
						};
						instance.BenchmarkingDataPerCameraElement.Add(storyboardBenchmarkingData);
					}
					storyboardBenchmarkingData.DeltaTimes.Add(Time.unscaledDeltaTime);
				}
			}
			storyboardPlayingData.PlaybackTime += Time.unscaledDeltaTime * storyboardByGUID.PlaybackSpeed;
			if (playbackTime >= storyboardTotalDuration)
			{
				if (storyboardByGUID.LoopType == StoryboardLoopType.Loop)
				{
					instance.Play(storyboardPlayingData.StoryboardGUID);
					continue;
				}
				instance.Stop(storyboardPlayingData.StoryboardGUID);
				i--;
			}
		}
		uIStoryboards.UIListStoryboardImageAndTextItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		if (!flag)
		{
			PostProcessingManager.Instance.RemoveMainDepthOfFieldFilter();
		}
		if (!flag2)
		{
			PostProcessingManager.Instance.AddFilter(Settings.Get<Accessibility>().DefaultPostProcessingPreset, isOnlyFilter: true);
		}
		uIStoryboards.UIContainerBlackBars.IsVisible = isVisible;
	}
}
