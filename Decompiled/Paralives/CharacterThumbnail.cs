using UnityEngine;
using UnityEngine.UI;

public class CharacterThumbnail : MonoBehaviour
{
	[Header("Values")]
	public bool ZoomOnFace;

	public float ZoomedOnFaceRatio = 1.2f;

	public bool ShowCharacterNameTooltip = true;

	public bool ChangeBackgroundColor;

	[Header("References")]
	public Transform ThumbnailTransform;

	public Image ThumbnailImage;

	public Image BackgroundImage;

	private AssetCharacter _character;

	private ulong _characterGUID;

	private TooltipOpenerSimple _tooltip;

	private Focusable _focusable;

	private void Start()
	{
		if (ZoomOnFace)
		{
			ThumbnailTransform.localScale = Vector2.one * ZoomedOnFaceRatio;
		}
	}

	public void InitCharacter(AssetCharacter character)
	{
		if (character == null)
		{
			ThumbnailImage.sprite = null;
			return;
		}
		_character = character;
		_characterGUID = character.GUID;
		if (ShowCharacterNameTooltip)
		{
			if (_tooltip == null)
			{
				if (_focusable == null)
				{
					_focusable = GetComponentInParent<Focusable>();
				}
				if (_focusable != null)
				{
					TooltipOpenerSimple component = _focusable.GetComponent<TooltipOpenerSimple>();
					if (component != null)
					{
						_tooltip = component;
					}
					else
					{
						_tooltip = _focusable.gameObject.AddComponent<TooltipOpenerSimple>();
					}
					_tooltip.enabled = true;
				}
				else
				{
					Debug.LogWarning("Character Thumbnail does not have focusable parent, tooltip will not work properly");
				}
			}
			if (_tooltip != null)
			{
				_tooltip.TextToShow = _character.Data.FullName;
			}
		}
		Sprite thumbnailSprite = _character.ThumbnailSprite;
		if (ThumbnailImage.sprite != thumbnailSprite)
		{
			ThumbnailImage.sprite = thumbnailSprite;
		}
	}

	public void InitCharacter(ulong characterGUID)
	{
		if (_characterGUID != characterGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
			InitCharacter(character);
		}
	}

	private void Update()
	{
		if (GameLoadingManager.State == State.Game && ChangeBackgroundColor && _character != null && _character.Data != null)
		{
			BackgroundImage.color = CharacterManager.Instance.GetColorToDisplayOnCharacterThumbnail(_character);
		}
	}
}
