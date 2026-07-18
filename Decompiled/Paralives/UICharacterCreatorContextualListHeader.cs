using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterCreatorContextualListHeader : UIListItemBase
{
	public TextMeshProUGUI Label;

	public TranslatedText translationText;

	[Header("Assymetric management")]
	public GameObject ButtonAssymetric;

	public Image ButtonAssymetricImage;

	public ParaToggle ButtonBoth;

	public ParaToggle ButtonLeft;

	public ParaToggle ButtonRight;

	public GameObject ButtonRandom;

	public Sprite IconBoth;

	public Sprite IconLeft;

	public Sprite IconRight;

	public UIContainer PanelSideSelection;

	private bool _supportsAssymetry;

	public int PlayerOwnerIndex { get; set; }

	public ulong CharacterCreatorTag { get; set; }

	public CharacterCreatorRandomizerManager.RandomizerType CurrentHeaderType { get; set; }

	public bool SupportsAssymetry
	{
		get
		{
			return _supportsAssymetry;
		}
		set
		{
			_supportsAssymetry = value;
			Update();
		}
	}

	public bool IsBoth
	{
		get
		{
			if (!IsLeftLimb || !IsRightLimb)
			{
				if (!IsLeftLimb)
				{
					return !IsRightLimb;
				}
				return false;
			}
			return true;
		}
	}

	public bool IsLeftLimb { get; set; }

	public bool IsRightLimb { get; set; }

	public bool IsPreviousLeft { get; set; }

	public void InitAssymetry(bool isLeft, bool isRight)
	{
		if (isLeft && isRight)
		{
			SetBoth();
		}
		else if (isRight)
		{
			SetRight();
		}
		else
		{
			SetLeft();
		}
	}

	public void Init(int playerOwnerIndex, ulong characterCreatorTag, CharacterCreatorRandomizerManager.RandomizerType headerType)
	{
		PlayerOwnerIndex = playerOwnerIndex;
		CharacterCreatorTag = characterCreatorTag;
		CurrentHeaderType = headerType;
		IsLeftLimb = false;
		IsRightLimb = false;
		ButtonRandom.SetActive(Settings.Get<CharacterCreatorTags>().GetTagByGUID(characterCreatorTag).AllowRandomization);
	}

	private void Update()
	{
		RefreshVisual();
	}

	private void RefreshVisual()
	{
		ButtonAssymetric.gameObject.SetActive(_supportsAssymetry);
		PanelSideSelection.gameObject.SetActive(_supportsAssymetry);
		if (_supportsAssymetry)
		{
			ButtonBoth.IsOn = IsBoth;
			ButtonLeft.IsOn = IsLeftLimb && !IsRightLimb;
			ButtonRight.IsOn = !IsLeftLimb && IsRightLimb;
			if (IsBoth)
			{
				ButtonAssymetricImage.sprite = IconBoth;
			}
			else if (IsLeftLimb)
			{
				ButtonAssymetricImage.sprite = IconLeft;
			}
			else if (IsRightLimb)
			{
				ButtonAssymetricImage.sprite = IconRight;
			}
		}
	}

	public void OnClickButtonBoth()
	{
		SetBoth();
		Settings.Get<Audio>().CharacterCreator.AudioItemAsymmetricBoth.Play();
		PanelSideSelection.Hide();
	}

	public void OnClickOpenAsymmetry()
	{
		Settings.Get<Audio>().CharacterCreator.AudioItemAsymmetricOpen.Play();
	}

	public void OnClickButtonLeft()
	{
		SetLeft();
		Settings.Get<Audio>().CharacterCreator.AudioItemAsymmetricLeft.Play();
		PanelSideSelection.Hide();
	}

	public void OnClickButtonRight()
	{
		SetRight();
		Settings.Get<Audio>().CharacterCreator.AudioItemAsymmetricRight.Play();
		PanelSideSelection.Hide();
	}

	private void SetRight()
	{
		IsLeftLimb = false;
		IsRightLimb = true;
		IsPreviousLeft = false;
	}

	private void SetLeft()
	{
		IsLeftLimb = true;
		IsRightLimb = false;
		IsPreviousLeft = true;
	}

	private void SetBoth()
	{
		IsLeftLimb = true;
		IsRightLimb = true;
	}

	public void OnClickRandomize()
	{
		Settings.Get<Audio>().CharacterCreator.AudioRandomizeEquipment.Play();
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(PlayerOwnerIndex).Player.GetSelectedCharacterGUID();
		BodySides side = BodySides.Unspecified;
		if (IsLeftLimb && !IsRightLimb)
		{
			side = BodySides.Left;
		}
		else if (!IsLeftLimb && IsRightLimb)
		{
			side = BodySides.Right;
		}
		CharacterCreatorRandomizerManager.Instance.RandomizeCreatorTagForCharacter(AssetManager.Instance.GetCharacter(selectedCharacterGUID), CharacterCreatorTag, CurrentHeaderType, PlayerOwnerIndex, side);
	}
}
