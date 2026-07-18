using Paralives.UIAnimations;
using UnityEngine;
using UnityEngine.UI;

public class UICheatCommandsImageItem : UIListItemBase
{
	[Header("References")]
	public Image Image;

	public ContentSizeFitter ContentSizeFitter;

	public AnimationUnit AnimationImageAppear;

	private UICheatCommands _uiCheatCommands;

	private Sprite _sprite;

	public void Init(UICheatCommands uiCheatCommands, Texture2D texture)
	{
		_uiCheatCommands = uiCheatCommands;
		if (_sprite != null)
		{
			Object.Destroy(_sprite);
		}
		_sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
		Image.sprite = _sprite;
		Image.preserveAspect = true;
		ContentSizeFitter.SetLayoutVertical();
		AnimationImageAppear.Stop();
		AnimationImageAppear.Play();
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
	}

	public override void OnDeactivateForPool()
	{
		base.OnDeactivateForPool();
		if (_sprite != null)
		{
			Object.Destroy(_sprite);
		}
	}
}
