using System;
using System.Collections.Generic;
using Paralives.UIAnimations;
using Setting;
using UnityEngine;

public class StoryboardManager
{
	private static readonly Lazy<StoryboardManager> lazy = new Lazy<StoryboardManager>(() => new StoryboardManager());

	public bool CurrentlyPlayingStoryboardOverridesFogIntensity;

	public float CurrentlyPlayingStoryboardFogIntensity;

	public bool CurrentlyPlayingStoryboardOverridesFogColor;

	public Color CurrentlyPlayingStoryboardFogColor;

	private ulong _currentStoryboardBeingEdited;

	private bool _isMaximizeActive;

	private bool _isMaximizeActiveCached;

	private bool _isFreeCameraActive;

	private bool _isFreeCameraActiveCached;

	private bool _isHideUIOnPlayActive;

	private bool _isHideUIOnPlayActiveCached;

	public static StoryboardManager Instance => lazy.Value;

	public bool IsCurrentlyEditingAStoryboard { get; set; }

	public float StoryboardEditorCursorTime { get; set; }

	public bool IsCurrentlyPlayingStoryboards => CurrentlyPlayingStoryboards.Count > 0;

	public bool IsCurrentlyPlayingTheStoryboardBeingEdited => GetStoryboardPlayingData(CurrentStoryboardBeingEdited) != null;

	public List<StoryboardPlayingData> CurrentlyPlayingStoryboards { get; set; } = new List<StoryboardPlayingData>();

	public bool InStoryboardWithActiveCamera { get; set; }

	public bool CurrentlyPlayingStoryboardCameraIsOrthographic { get; set; }

	public float CurrentlyPlayingStoryboardCameraFieldOfView { get; set; } = -1f;

	public float CurrentlyPlayingStoryboardCameraOrthographicSize { get; set; } = -1f;

	public bool CurrentlyPlayingStoryboardLocksCameraMovement { get; set; }

	public Vector3 StoryboardCameraPosition { get; set; }

	public Quaternion StoryboardCameraRotation { get; set; }

	public float CurrentlyPlayingStoryboardTimeSpeed { get; set; } = 1f;

	public float CurrentlyPlayingStoryboardTimeOfDay { get; set; } = -1f;

	public float CurrentlyPlayingStoryboardSpatialBlendForAudioDiegeticTransition { get; set; } = 1f;

	public List<StoryboardBenchmarkingData> BenchmarkingDataPerCameraElement { get; set; }

	public ulong CurrentStoryboardBeingEdited
	{
		get
		{
			Storyboards storyboards = Settings.Get<Storyboards>();
			if (_currentStoryboardBeingEdited == 0L || storyboards.GetStoryboardByGUID(_currentStoryboardBeingEdited) == null)
			{
				if (storyboards.AllStoryboards == null || storyboards.AllStoryboards.Length == 0)
				{
					_currentStoryboardBeingEdited = 0uL;
				}
				else if (PlayerPrefs.HasKey("CurrentStoryboard"))
				{
					ulong num = ulong.Parse(PlayerPrefs.GetString("CurrentStoryboard"));
					if (storyboards.GetStoryboardByGUID(num) == null)
					{
						_currentStoryboardBeingEdited = 0uL;
					}
					else
					{
						_currentStoryboardBeingEdited = num;
					}
				}
				else
				{
					_currentStoryboardBeingEdited = storyboards.AllStoryboards[0].GUID;
				}
			}
			return _currentStoryboardBeingEdited;
		}
		set
		{
			_currentStoryboardBeingEdited = value;
			PlayerPrefs.SetString("CurrentStoryboard", _currentStoryboardBeingEdited.ToString());
		}
	}

	public bool IsMaximizeActive
	{
		get
		{
			if (!_isMaximizeActiveCached)
			{
				_isMaximizeActiveCached = true;
				_isMaximizeActive = PlayerPrefs.GetInt("StoryboardMaximizeUI", 0) == 1;
			}
			return _isMaximizeActive;
		}
		set
		{
			_isMaximizeActive = value;
			PlayerPrefs.SetInt("StoryboardMaximizeUI", _isMaximizeActive ? 1 : 0);
		}
	}

	public bool IsFreeCameraActive
	{
		get
		{
			if (!_isFreeCameraActiveCached)
			{
				_isFreeCameraActiveCached = true;
				_isFreeCameraActive = PlayerPrefs.GetInt("StoryboardFreeCamera", 0) == 1;
			}
			return _isFreeCameraActive;
		}
		set
		{
			_isFreeCameraActive = value;
			PlayerPrefs.SetInt("StoryboardFreeCamera", _isFreeCameraActive ? 1 : 0);
		}
	}

	public bool IsHideUIOnPlayActive
	{
		get
		{
			if (!_isHideUIOnPlayActiveCached)
			{
				_isHideUIOnPlayActiveCached = true;
				_isHideUIOnPlayActive = PlayerPrefs.GetInt("StoryboardHideUIOnPlay", 1) == 1;
			}
			return _isHideUIOnPlayActive;
		}
		set
		{
			_isHideUIOnPlayActive = value;
			PlayerPrefs.SetInt("StoryboardHideUIOnPlay", _isHideUIOnPlayActive ? 1 : 0);
		}
	}

	public void Play(ulong storyboard, float startTime = 0f)
	{
		if (Settings.Get<Storyboards>().GetStoryboardByGUID(storyboard) != null)
		{
			StoryboardPlayingData storyboardPlayingData = GetStoryboardPlayingData(storyboard);
			if (storyboardPlayingData == null)
			{
				storyboardPlayingData = new StoryboardPlayingData
				{
					StoryboardGUID = storyboard
				};
				CurrentlyPlayingStoryboards.Add(storyboardPlayingData);
			}
			storyboardPlayingData.PlaybackTime = startTime;
			storyboardPlayingData.EventsTriggeredSoFar.Clear();
		}
	}

	public void Stop(ulong storyboardGUID)
	{
		Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(storyboardGUID);
		StoryboardPlayingData storyboardPlayingData = GetStoryboardPlayingData(storyboardGUID);
		if (storyboardPlayingData == null)
		{
			return;
		}
		PostProcessingManager.Instance.AddFilter(Settings.Get<Accessibility>().DefaultPostProcessingPreset, isOnlyFilter: true);
		PostProcessingManager.Instance.RemoveMainDepthOfFieldFilter();
		if (storyboardByGUID != null && storyboardByGUID.ResetCharacterPositionWhenStoryboardEnds && storyboardPlayingData.CharactersMovedByStoryboard.Count > 0)
		{
			foreach (KeyValuePair<ulong, CharacterMovedByStoryboard> item in storyboardPlayingData.CharactersMovedByStoryboard)
			{
				CharacterMovedByStoryboard value = item.Value;
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item.Key);
				if (characterByGUID != null && (!storyboardByGUID.DoNotAnimateAndPositionCharactersOfOwnHousehold || !characterByGUID.IsInHousehold) && value.IsOriginalPositionSet)
				{
					value.IsOriginalPositionSet = false;
					characterByGUID.Data.Position = value.OriginalPosition;
					characterByGUID.Data.Rotation = value.OriginalRotation;
				}
			}
			storyboardPlayingData.CharactersMovedByStoryboard.Clear();
		}
		if (storyboardPlayingData.ItemsHiddenByStoryboard.Count > 0)
		{
			foreach (KeyValuePair<int, ItemHiddenByStoryboard> item2 in storyboardPlayingData.ItemsHiddenByStoryboard)
			{
				ItemHiddenByStoryboard value2 = item2.Value;
				value2.ItemObjectRoot.transform.localScale = value2.OriginalScale;
			}
			storyboardPlayingData.ItemsHiddenByStoryboard.Clear();
		}
		UIStoryboards uIStoryboards = UI.Get<UIStoryboards>(0);
		AnimationScale[] uIContainerBlackBarAnimations = uIStoryboards.UIContainerBlackBarAnimations;
		foreach (AnimationScale obj in uIContainerBlackBarAnimations)
		{
			obj.DurationIn = 0f;
			obj.DurationOut = 0f;
		}
		uIStoryboards.UIContainerBlackBars.Hide();
		for (int j = 0; j < CurrentlyPlayingStoryboards.Count; j++)
		{
			if (CurrentlyPlayingStoryboards[j].StoryboardGUID == storyboardGUID)
			{
				CurrentlyPlayingStoryboards.RemoveAt(j--);
				break;
			}
		}
		PrintBenmarkingData();
	}

	public void StopAllStoryboards()
	{
		for (int num = CurrentlyPlayingStoryboards.Count - 1; num >= 0; num--)
		{
			Stop(CurrentlyPlayingStoryboards[num].StoryboardGUID);
		}
	}

	public bool StopAllSkippableStoryboards()
	{
		bool result = false;
		for (int num = CurrentlyPlayingStoryboards.Count - 1; num >= 0; num--)
		{
			Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(CurrentlyPlayingStoryboards[num].StoryboardGUID);
			if (storyboardByGUID != null && storyboardByGUID.SkippableByPressingEscape)
			{
				Stop(CurrentlyPlayingStoryboards[num].StoryboardGUID);
				result = true;
			}
		}
		return result;
	}

	private void PrintBenmarkingData()
	{
		if (BenchmarkingDataPerCameraElement == null)
		{
			return;
		}
		float num = 0f;
		foreach (StoryboardBenchmarkingData item in BenchmarkingDataPerCameraElement)
		{
			num += item.GetAverageFPS();
		}
		int num2 = Mathf.FloorToInt(num / (float)BenchmarkingDataPerCameraElement.Count);
		string result = $"<color=cyan>BENCHMARKING COMPLETED WITH AVERAGE OF {num2}fps</color>";
		result += "\nBreakdown of camera angles in order of appearance (red means below 30fps): ";
		PrintListOfCameraAngles();
		result += "\n\nBreakdown of camera angles from best to worst performance (red means below 30fps): ";
		BenchmarkingDataPerCameraElement.Sort((StoryboardBenchmarkingData x, StoryboardBenchmarkingData y) => y.GetAverageFPS().CompareTo(x.GetAverageFPS()));
		PrintListOfCameraAngles();
		string text = "\n\nSpecs:\n- Resolution: " + Screen.width + "x" + Screen.height + "\n- " + SystemInfo.processorType.Replace("(R)", "").Replace("(TM)", "") + "\n- " + SystemInfo.graphicsDeviceName + " " + SystemInfo.graphicsMemorySize + "MB\n- " + SystemInfo.systemMemorySize + "MB RAM";
		result += text;
		Debug.Log(result);
		BenchmarkingDataPerCameraElement = null;
		void PrintListOfCameraAngles()
		{
			int num3 = 0;
			foreach (StoryboardBenchmarkingData item2 in BenchmarkingDataPerCameraElement)
			{
				result += string.Format("\n<color={0}>{1}. {2}   Average: {3}fps   Worst: {4}fps</color>", (item2.GetAverageFPS() >= 30f) ? "green" : "red", ++num3, item2.CameraElementDisplayName, Mathf.FloorToInt(item2.GetAverageFPS()), Mathf.FloorToInt(item2.GetWorstFPS()));
			}
		}
	}

	public StoryboardPlayingData GetStoryboardPlayingData(ulong storyboard)
	{
		foreach (StoryboardPlayingData currentlyPlayingStoryboard in CurrentlyPlayingStoryboards)
		{
			if (currentlyPlayingStoryboard.StoryboardGUID == storyboard)
			{
				return currentlyPlayingStoryboard;
			}
		}
		return null;
	}

	public bool IsStoryboardPlaying(ulong storyboard)
	{
		return GetStoryboardPlayingData(storyboard) != null;
	}

	public float GetStoryboardTotalDuration(Storyboard storyboard)
	{
		float num = 0f;
		if (storyboard.StoryboardElements != null)
		{
			StoryboardElement[] storyboardElements = storyboard.StoryboardElements;
			foreach (StoryboardElement storyboardElement in storyboardElements)
			{
				num = Mathf.Max(num, storyboardElement.Time + storyboardElement.Duration);
			}
		}
		return num;
	}

	public bool IsCharacterInStoryboardBeingEditedOrPlayed(ulong characterGUID)
	{
		if (IsCurrentlyPlayingStoryboards)
		{
			foreach (StoryboardPlayingData currentlyPlayingStoryboard in CurrentlyPlayingStoryboards)
			{
				if (IsCharacterInStoryboard(currentlyPlayingStoryboard.StoryboardGUID, characterGUID))
				{
					return true;
				}
			}
		}
		if (IsCurrentlyEditingAStoryboard && IsCharacterInStoryboard(CurrentStoryboardBeingEdited, characterGUID))
		{
			return true;
		}
		return false;
	}

	public bool IsCharacterInStoryboard(ulong storyboardGUID, ulong characterGUID)
	{
		Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(storyboardGUID);
		if (storyboardByGUID.StoryboardElements != null)
		{
			StoryboardElement[] storyboardElements = storyboardByGUID.StoryboardElements;
			foreach (StoryboardElement storyboardElement in storyboardElements)
			{
				if (storyboardElement.Characters == null)
				{
					continue;
				}
				StoryboardCharacter[] characters = storyboardElement.Characters;
				for (int j = 0; j < characters.Length; j++)
				{
					if (characters[j].Character == characterGUID)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void AssignStoryboardElementToSelectedCharacters(ulong elementGuid, bool setTheirPositionAsWell)
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(CurrentStoryboardBeingEdited);
		int index = IndexOfStoryboard(CurrentStoryboardBeingEdited);
		int index2 = IndexOfStoryboardElement(storyboardByGUID, elementGuid);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, CurrentStoryboardBeingEdited).StoryboardElements_GetArrayElement(index2, elementGuid).Characters_SetArraySize(selectedCharactersGUID.Count);
		for (int i = 0; i < selectedCharactersGUID.Count; i++)
		{
			ulong num = selectedCharactersGUID[i];
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(num);
			ulong guid = 0uL;
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, CurrentStoryboardBeingEdited).StoryboardElements_GetArrayElement(index2, elementGuid).Characters_GetArrayElement(i, guid)
				.SetCharacter(num);
			if (setTheirPositionAsWell)
			{
				Vector3 position = characterByGUID.Data.Position;
				Quaternion rotation = characterByGUID.Data.Rotation;
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, CurrentStoryboardBeingEdited).StoryboardElements_GetArrayElement(index2, elementGuid).Characters_GetArrayElement(i, guid)
					.SetCharacterPosition(position);
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, CurrentStoryboardBeingEdited).StoryboardElements_GetArrayElement(index2, elementGuid).Characters_GetArrayElement(i, guid)
					.SetCharacterRotation(rotation);
			}
		}
	}

	public void AssignStoryboardElementPositionAndRotation(ulong elementGuid, bool usePositionOfFirstSelectedCharacter)
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharactersGUID[0]);
		Vector3 position = characterByGUID.Data.Position;
		Quaternion rotation = characterByGUID.Data.Rotation;
		Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(CurrentStoryboardBeingEdited);
		int index = IndexOfStoryboard(CurrentStoryboardBeingEdited);
		int num = IndexOfStoryboardElement(storyboardByGUID, elementGuid);
		StoryboardElement storyboardElement = storyboardByGUID.StoryboardElements[num];
		for (int i = 0; i < storyboardElement.Characters.Length; i++)
		{
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(storyboardElement.Characters[i].Character);
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, CurrentStoryboardBeingEdited).StoryboardElements_GetArrayElement(num, elementGuid).Characters_GetArrayElement(i, storyboardElement.GUID)
				.SetCharacterPosition(usePositionOfFirstSelectedCharacter ? position : characterByGUID2.Data.Position);
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, CurrentStoryboardBeingEdited).StoryboardElements_GetArrayElement(num, elementGuid).Characters_GetArrayElement(i, storyboardElement.GUID)
				.SetCharacterRotation(usePositionOfFirstSelectedCharacter ? rotation : characterByGUID2.Data.Rotation);
		}
	}

	public bool IsStoryboardElementTypeAnEvent(StoryboardElementType type)
	{
		if (type != StoryboardElementType.NOTIMPLEMENTED_Logic && type != StoryboardElementType.Outcomes && type != StoryboardElementType.Audio && type != StoryboardElementType.NOTIMPLEMENTED_CharacterLogic)
		{
			return type == StoryboardElementType.CharacterOutcomes;
		}
		return true;
	}

	public bool IsStoryboardElementTypeDisplayedInToolsPanel(StoryboardElementType type)
	{
		if (type != StoryboardElementType.Camera && type != StoryboardElementType.CharacterInteraction && type != StoryboardElementType.CharacterAnimation && type != StoryboardElementType.Text && type != StoryboardElementType.Image && type != StoryboardElementType.TimeSpeed && type != StoryboardElementType.TimeOfDay)
		{
			return type == StoryboardElementType.Audio;
		}
		return true;
	}

	public bool IsStoryboardElementTiedToCharacters(StoryboardElementType type)
	{
		if (type != StoryboardElementType.CharacterAnimation && type != StoryboardElementType.CharacterInteraction && type != StoryboardElementType.CharacterPositionAndRotation)
		{
			return type == StoryboardElementType.CharacterOutcomes;
		}
		return true;
	}

	public float GetProgressRatio(float playbackTime, StoryboardElement storyboardElement)
	{
		return Mathf.InverseLerp(storyboardElement.Time, storyboardElement.Time + storyboardElement.Duration, playbackTime);
	}

	public float GetTimeElapsedInsideElement(float playbackTime, StoryboardElement storyboardElement)
	{
		return Mathf.Clamp(playbackTime - storyboardElement.Time, 0f, float.MaxValue);
	}

	public float GetRemainingTimeInsideElement(float playbackTime, StoryboardElement storyboardElement)
	{
		return Mathf.Clamp(storyboardElement.Time + storyboardElement.Duration - playbackTime, 0f, float.MaxValue);
	}

	public bool IsElementPlaying(float playbackTime, StoryboardElement storyboardElement)
	{
		if (playbackTime >= storyboardElement.Time)
		{
			return playbackTime <= storyboardElement.Time + storyboardElement.Duration;
		}
		return false;
	}

	public bool IsEventElementReadyToPlay(StoryboardPlayingData playingData, StoryboardElement storyboardElement)
	{
		bool flag = playingData.EventsTriggeredSoFar.Contains(storyboardElement.GUID);
		int num;
		if (playingData.PlaybackTime >= storyboardElement.Time)
		{
			num = ((!flag) ? 1 : 0);
			if (num != 0)
			{
				playingData.EventsTriggeredSoFar.Add(storyboardElement.GUID);
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	public bool IsCurrentyPlayingStoryboardHidingUI()
	{
		foreach (StoryboardPlayingData currentlyPlayingStoryboard in CurrentlyPlayingStoryboards)
		{
			Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(currentlyPlayingStoryboard.StoryboardGUID);
			if (storyboardByGUID != null && storyboardByGUID.HidesUIWhenPlaying)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasCurrentlyPlayingStoryboardWithCameraElements()
	{
		foreach (StoryboardPlayingData currentlyPlayingStoryboard in CurrentlyPlayingStoryboards)
		{
			Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(currentlyPlayingStoryboard.StoryboardGUID);
			if (storyboardByGUID == null)
			{
				continue;
			}
			StoryboardElement[] storyboardElements = storyboardByGUID.StoryboardElements;
			for (int i = 0; i < storyboardElements.Length; i++)
			{
				if (storyboardElements[i].Type == StoryboardElementType.Camera)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static int IndexOfStoryboard(ulong guid)
	{
		Storyboards storyboards = Settings.Get<Storyboards>();
		for (int i = 0; i < storyboards.AllStoryboards.Length; i++)
		{
			if (storyboards.AllStoryboards[i].GUID == guid)
			{
				return i;
			}
		}
		return -1;
	}

	public static int IndexOfStoryboardElement(Storyboard storyboard, ulong guid)
	{
		for (int i = 0; i < storyboard.StoryboardElements.Length; i++)
		{
			if (storyboard.StoryboardElements[i].GUID == guid)
			{
				return i;
			}
		}
		return -1;
	}

	public void SetStoryboardElementStartCameraPosition(Storyboard storyboard, StoryboardElement storyboardElement, ulong relativeToCharacterOrItemOfGUID = 0uL)
	{
		int index = IndexOfStoryboard(storyboard.GUID);
		int index2 = IndexOfStoryboardElement(storyboard, storyboardElement.GUID);
		HybridPlayer hybridPlayer = PlayerManager.Instance.HybridPlayer1;
		Vector3 position = hybridPlayer.HybridCamera.FreeCamera.CameraTransform.position;
		Quaternion rotation = hybridPlayer.HybridCamera.FreeCamera.CameraTransform.rotation;
		if (relativeToCharacterOrItemOfGUID != 0L)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(relativeToCharacterOrItemOfGUID);
			if (characterByGUID != null)
			{
				position -= characterByGUID.Data.Position;
			}
			else
			{
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID((int)relativeToCharacterOrItemOfGUID);
				if (itemByInstanceID != null)
				{
					position -= itemByInstanceID.transform.position;
				}
			}
		}
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetStartPosition(position);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetStartRotation(rotation);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetStartPositionIsRelativeToCharacterOrItemOfGUID(relativeToCharacterOrItemOfGUID);
		if (storyboardElement.EndPosition == Vector3.zero)
		{
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetEndPosition(position);
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetEndRotation(rotation);
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetEndPositionIsRelativeToACharacterOrItemOfGUID(relativeToCharacterOrItemOfGUID);
		}
		SetStoryboardElementPlayerView(storyboard, storyboardElement);
	}

	public void SetStoryboardElementPlayerView(Storyboard storyboard, StoryboardElement storyboardElement)
	{
		int index = IndexOfStoryboard(storyboard.GUID);
		int index2 = IndexOfStoryboardElement(storyboard, storyboardElement.GUID);
		HybridPlayer hybridPlayer = PlayerManager.Instance.HybridPlayer1;
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).PlayerView.SetCameraPosition(hybridPlayer.HybridCamera.FreeCamera.LookTarget.position);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).PlayerView.SetCameraRotation(hybridPlayer.HybridCamera.FreeCamera.LookTarget.localEulerAngles);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).PlayerView.SetCameraDistance(hybridPlayer.HybridCamera.FreeCamera.Distance);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).PlayerView.SetCameraXAngleRatio(hybridPlayer.HybridCamera.FreeCamera.XAngleRatio);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).PlayerView.SetCurrentSelectedFloorLayer(hybridPlayer.Player.GetLotLayer(0uL));
	}

	public void SetStoryboardElementEndCameraPosition(Storyboard storyboard, StoryboardElement storyboardElement, ulong relativeToCharacterOrItemOfGUID = 0uL)
	{
		int index = IndexOfStoryboard(storyboard.GUID);
		int index2 = IndexOfStoryboardElement(storyboard, storyboardElement.GUID);
		HybridPlayer hybridPlayer = PlayerManager.Instance.HybridPlayer1;
		Vector3 position = hybridPlayer.HybridCamera.FreeCamera.CameraTransform.position;
		Quaternion rotation = hybridPlayer.HybridCamera.FreeCamera.CameraTransform.rotation;
		if (relativeToCharacterOrItemOfGUID != 0L)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(relativeToCharacterOrItemOfGUID);
			if (characterByGUID != null)
			{
				position -= characterByGUID.Data.Position;
			}
			else
			{
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID((int)relativeToCharacterOrItemOfGUID);
				if (itemByInstanceID != null)
				{
					position -= itemByInstanceID.transform.position;
				}
			}
		}
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetEndPosition(position);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetEndRotation(rotation);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetEndPositionIsRelativeToACharacterOrItemOfGUID(relativeToCharacterOrItemOfGUID);
	}

	public void CreateNewStoryboardElementOfType(StoryboardElementType type)
	{
		Storyboards storyboards = Settings.Get<Storyboards>();
		UIStoryboards uIStoryboards = UI.Get<UIStoryboards>(0);
		Storyboard storyboardByGUID = storyboards.GetStoryboardByGUID(CurrentStoryboardBeingEdited);
		int index = IndexOfStoryboard(CurrentStoryboardBeingEdited);
		int num = ((storyboardByGUID.StoryboardElements != null) ? storyboardByGUID.StoryboardElements.Length : 0);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_SetArraySize(num + 1);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(num, newGUID).SetDisplayName(type.ToString());
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(num, newGUID).SetType(type);
		float num2 = 0f;
		List<UIStoryboardElement> allSelectedStoryboardElements = uIStoryboards.GetAllSelectedStoryboardElements();
		if (allSelectedStoryboardElements.Count == 0)
		{
			num2 = StoryboardEditorCursorTime;
		}
		else
		{
			foreach (UIStoryboardElement item in allSelectedStoryboardElements)
			{
				if (num2 < item.StoryboardElement.Time + item.StoryboardElement.Duration)
				{
					num2 = item.StoryboardElement.Time + item.StoryboardElement.Duration;
				}
			}
		}
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(num, newGUID).SetTime(num2);
		if (IsStoryboardElementTiedToCharacters(type))
		{
			AssignStoryboardElementToSelectedCharacters(newGUID, setTheirPositionAsWell: true);
		}
	}

	public void AssignStoryboardToItem(Player player)
	{
		player.ItemSelected.StoryboardGUID = CurrentStoryboardBeingEdited;
		UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileScreenshotTaken, $"Assign storyboard {CurrentStoryboardBeingEdited} to item {player.ItemSelected.InstanceID}: {player.ItemSelected.name}", player.ItemSelected.transform.position);
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(player.ItemSelected.LotPlacedOnGUID);
		if (lotByGUID != null)
		{
			lotByGUID.IsSaveDirty = true;
		}
	}

	public void CreateInteractionStoryboardElement(ulong interaction, Vector3 clickedWorldPosition, int clickedItemInstanceID, ulong clickedCharacterGUID, ulong lotGUID)
	{
		CreateNewStoryboardElementOfType(StoryboardElementType.CharacterInteraction);
		Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(CurrentStoryboardBeingEdited);
		int index = IndexOfStoryboard(CurrentStoryboardBeingEdited);
		int index2 = storyboardByGUID.StoryboardElements.Length - 1;
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, newGUID).SetGUID(newGUID);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, newGUID).SetInteraction(interaction);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, newGUID).SetInteractionPosition(clickedWorldPosition);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, newGUID).SetInteractionItemInstanceID(clickedItemInstanceID);
	}
}
