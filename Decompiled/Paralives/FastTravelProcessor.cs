using Setting;
using UnityEngine;

public class FastTravelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		FastTravelMethods setting = Settings.Get<FastTravelMethods>();
		FastTravelMethod fastTravelMethod = setting.GetFastTravelMethodByGUID(outcome.FastTravelMethod);
		if (fastTravelMethod == null)
		{
			return _errorResult;
		}
		if (fastTravelMethod.NeedsMapSelectionBasedOnItem)
		{
			HybridPlayer hybridPlayer = PlayerManager.Instance.HybridPlayer1;
			HybridCameraFree freeCamera = hybridPlayer.HybridCamera.FreeCamera;
			Player player = hybridPlayer.Player;
			player.CachedCameraTownMapZoom = freeCamera.TargetDistance;
			freeCamera.TargetDistance = 80f;
			player.TownMapForFastTravelMethod = outcome.FastTravelMethod;
			player.CachedCameraFastTravelLookTarget = freeCamera.LookTarget.position;
			player.CharacterForFastTravel = data.CharacterGUID;
		}
		else
		{
			Vector3 destination = Vector3.zero;
			if (fastTravelMethod.HasHardcodedDestination)
			{
				destination = fastTravelMethod.HardcodedDestination;
			}
			else
			{
				ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
				if (itemRoot == null)
				{
					return _errorResult;
				}
				destination = itemRoot.FastTravelDestination;
			}
			SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(data.CharacterGUID);
			bool flag = false;
			foreach (ulong item in characterCurrentSocialGroup.CharactersInGroup)
			{
				if (PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID.Contains(item))
				{
					flag = true;
					break;
				}
			}
			ulong[] characters = characterCurrentSocialGroup.CharactersInGroup.ToArray();
			if (flag)
			{
				UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(0);
				uITransitionFade.StayDuration = 2f;
				uITransitionFade.PauseTimeWhenShown = true;
				uITransitionFade.ActionFadedIn = delegate
				{
					setting.DoFastTravel(characters, destination, moveCamera: true, zoomCamera: false, fastTravelMethod.AudioContainer);
				};
				uITransitionFade.ActionFadedOut = delegate
				{
					setting.EndFastTravel(characters, fastTravelMethod.Cost);
				};
				uITransitionFade.Show();
			}
			else
			{
				setting.DoFastTravel(characters, destination, moveCamera: true, zoomCamera: false, fastTravelMethod.AudioContainer);
				setting.EndFastTravel(characters, fastTravelMethod.Cost);
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "not set";
		string text2 = "";
		if (outcome.FastTravelMethod != 0L)
		{
			FastTravelMethod fastTravelMethodByGUID = Settings.Get<FastTravelMethods>().GetFastTravelMethodByGUID(outcome.FastTravelMethod);
			if (fastTravelMethodByGUID == null)
			{
				text = "NULL";
			}
			else
			{
				text = fastTravelMethodByGUID.DisplayName;
				text2 = (fastTravelMethodByGUID.NeedsMapSelectionBasedOnItem ? " using items from the catalogue" : ((!fastTravelMethodByGUID.HasHardcodedDestination) ? " using destination from item" : $" to hardcoded destination {fastTravelMethodByGUID.HardcodedDestination}"));
			}
		}
		return "Fast travel using method [" + text + "]" + text2;
	}
}
