using Paralives.UIAnimations;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UITownMapCharacterIcon : UIContainer
{
	[Header("References")]
	public RectTransform RectTransform;

	public Image Border;

	public Image Icon;

	public Image Arrow;

	public TooltipOpenerSimple Tooltip;

	public GameObject QuestTurnIcon;

	public Image QuestTurnIconImage;

	public AnimationPulseScale PulseScale;

	public Image BackgroundImage;

	[Header("Sizes")]
	public Vector2 HouseholdIconSize;

	public Vector2 NPCIconSize;

	private UITownMap _uiTownMap;

	private AssetCharacter _character;

	private ulong _lastHousehold;

	private TownMap _setting;

	private bool _isTemporaryCharacterToDisplay;

	private bool _hasPulseScalePlayed;

	public void Init(UITownMap uiTownMap, AssetCharacter character, bool isTemporaryCharacterToDisplay, bool hasRequestToTurnIn = false)
	{
		_uiTownMap = uiTownMap;
		_character = character;
		_setting = Settings.Get<TownMap>();
		_isTemporaryCharacterToDisplay = isTemporaryCharacterToDisplay;
		QuestTurnIcon.SetActive(hasRequestToTurnIn);
		RectTransform.anchoredPosition = Vector2.zero;
	}

	private void Update()
	{
		if (_character == null || _character.Data == null)
		{
			return;
		}
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
			if (currentHousehold.GUID != _lastHousehold)
			{
				_lastHousehold = currentHousehold.GUID;
				bool flag = currentHousehold.Data.Characters.Contains(_character.GUID) || _isTemporaryCharacterToDisplay;
				RectTransform.sizeDelta = (flag ? HouseholdIconSize : NPCIconSize);
			}
		}
		Icon.sprite = _character.ThumbnailSprite;
		Vector3 position = _character.Data.Position;
		SetWorldPosition(position);
		if (_setting.EnableDisplayingTowniesInTownMapUI)
		{
			Tooltip.TextToShow = CharacterManager.Instance.GetLiveModeDebugCharacterTooltip(_character);
		}
		else
		{
			Tooltip.TextToShow = _character.Data.FullName;
		}
		BackgroundImage.color = CharacterManager.Instance.GetColorToDisplayOnCharacterThumbnail(_character);
		if (_isTemporaryCharacterToDisplay && !_hasPulseScalePlayed)
		{
			PulseScale.Play();
			_hasPulseScalePlayed = true;
		}
	}

	public void SetWorldPosition(Vector3 worldPosition)
	{
		Vector3 vector = _uiTownMap.PlayerOwnerOrDefault.HybridCamera.Camera.WorldToViewportPoint(worldPosition);
		base.transform.localPosition = Vector3.zero;
		RectTransform.anchoredPosition = Vector2.zero;
		RectTransform.anchorMin = vector;
		RectTransform.anchorMax = vector;
	}

	public void Clicked()
	{
		if (_character != null)
		{
			PlayerManager.Instance.GetHybridPlayer(_uiTownMap.PlayerOwnerIndex).HybridCamera.FreeCamera.ZoomTo(_character.Data.Position);
		}
	}
}
