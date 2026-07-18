using System.Collections.Generic;
using Paralives.UIAnimations;
using UnityEngine;
using UnityEngine.UI;

public class UILoadingScreen : UIWindow
{
	[Header("References")]
	public Image ProgressBar;

	public List<LoadingAnimation> Animations;

	public AnimationSpriteSequence Animation;

	public override void Show()
	{
		List<SpriteListItem> list = new List<SpriteListItem>();
		LoadingAnimation loadingAnimation = Animations[Random.Range(0, Animations.Count)];
		for (int i = 0; i < loadingAnimation.Sprites.Count; i++)
		{
			list.Add(new SpriteListItem(loadingAnimation.Sprites[i]));
		}
		Animation.Sprites = list;
		Animation.RefreshSprites();
		ProgressBar.fillAmount = 0f;
		base.Show();
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (base.IsVisible)
		{
			base.transform.SetAsLastSibling();
		}
	}
}
