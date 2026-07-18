using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITownMapFastTravelButton : MonoBehaviour
{
	[Header("References")]
	public RectTransform RectTransform;

	public Image Icon;

	public TextMeshProUGUI FastTravelIDLabel;

	private UITownMap _uiTownMap;

	private FastTravelMethod _fastTravelMethod;

	private Vector3 _worldPosition;

	public void Init(UITownMap uiTownMap, FastTravelMethod fastTravelMethod, string ID, Vector3 worldPosition)
	{
		FastTravelIDLabel.text = ID;
		_uiTownMap = uiTownMap;
		_fastTravelMethod = fastTravelMethod;
		Icon.sprite = AssetManager.Instance.GetSprite(_fastTravelMethod.Icon);
		_worldPosition = worldPosition;
		Update();
	}

	private void Update()
	{
		Vector3 vector = _uiTownMap.PlayerOwnerOrDefault.HybridCamera.Camera.WorldToViewportPoint(_worldPosition);
		base.transform.localPosition = Vector3.zero;
		RectTransform.anchoredPosition = Vector2.zero;
		RectTransform.anchorMin = vector;
		RectTransform.anchorMax = vector;
	}

	public void Clicked()
	{
		Player player = PlayerManager.Instance.Players[0];
		ulong characterForFastTravel = player.CharacterForFastTravel;
		FastTravelMethods setting = Settings.Get<FastTravelMethods>();
		List<ulong> characters = new List<ulong>();
		SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(characterForFastTravel);
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(0);
		uITransitionFade.StayDuration = 2f;
		uITransitionFade.PauseTimeWhenShown = true;
		if (characterCurrentSocialGroup == null)
		{
			characters.Add(characterForFastTravel);
		}
		else
		{
			characters.AddRange(characterCurrentSocialGroup.CharactersInGroup);
		}
		uITransitionFade.ActionFadedIn = delegate
		{
			setting.DoFastTravel(characters.ToArray(), _worldPosition, moveCamera: true, zoomCamera: true, _fastTravelMethod.AudioContainer);
			player.TownMapForFastTravelMethod = 0uL;
			player.CharacterForFastTravel = 0uL;
		};
		uITransitionFade.ActionFadedOut = delegate
		{
			setting.EndFastTravel(characters.ToArray(), _fastTravelMethod.Cost);
		};
		uITransitionFade.Show();
	}
}
