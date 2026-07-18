using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharactersTogetherBar : UIListItemBase
{
	public Image TogetherBarFill;

	public GameObject ButtonBarFull;

	public GameObject ButtonBarNotFull;

	private SocialGroup _socialGroup;

	private UICharacters _uiCharacters;

	private bool _isFull;

	private bool _playedSound;

	public void Init(SocialGroup socialGroup)
	{
		_socialGroup = socialGroup;
		_uiCharacters = UI.Get<UICharacters>(0);
	}

	public void OpenTogetherChoices()
	{
		if (!(_socialGroup.TogetherEnergy < 1f) && !_uiCharacters.IsTogetherCardsMode)
		{
			if (PlayerManager.Instance.Players[0].State != GameStates.LiveMode)
			{
				SystemManager.Instance.RegisterMessage(new MessageSetPlayerLiveMode
				{
					PlayerIndex = 0
				});
			}
			Settings.Get<Audio>().LiveMode.AudioTogetherCardsMenuOpen.Play();
			_socialGroup.NPCInitiative = TogetherManager.Instance.PickNPCInitiative(_socialGroup);
			_socialGroup.CharacterChoices = TogetherManager.Instance.PickCharacterCards(_socialGroup);
			_socialGroup.StorytellerChoices = TogetherManager.Instance.PickStorytellerCards(_socialGroup);
			_uiCharacters.SetTogetherCardsMode(_socialGroup);
		}
	}

	public void SelectAllCharactersInGroup()
	{
		PlayerManager.Instance.Players[0].SelectedCharactersGUID = _socialGroup.CharactersInGroup;
	}

	private void Update()
	{
		TogetherBarFill.fillAmount = _socialGroup.TogetherEnergy;
		_isFull = _socialGroup.TogetherEnergy >= 1f;
		ButtonBarFull.SetActive(_isFull);
		ButtonBarNotFull.SetActive(!_isFull);
		if (_isFull && !_playedSound)
		{
			_playedSound = true;
			Settings.Get<Audio>().LiveMode.AudioTogetherCardsBarMaxed.Play();
		}
		else if (!_isFull)
		{
			_playedSound = false;
		}
	}
}
