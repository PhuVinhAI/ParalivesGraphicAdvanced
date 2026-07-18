using Paralives.UIAnimations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIInteractionQueueMessageItem : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransform;

	public TooltipOpenerSimple TooltipInteractionName;

	public AnimationUnit AnimationAppear;

	public TMP_Text Text;

	private bool _wasAppearAnimationPlayed;

	public UIInteractionQueue UIInteractionQueue { get; private set; }

	public ulong SocialGroupGuid { get; private set; }

	public void UpdateVisual(UIInteractionQueue uiInteractionQueue, ulong socialGroupGuid, string message)
	{
		UIInteractionQueue = uiInteractionQueue;
		SocialGroupGuid = socialGroupGuid;
		Text.text = message;
		LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransform);
		if (!_wasAppearAnimationPlayed)
		{
			AnimationAppear.Play();
			_wasAppearAnimationPlayed = true;
		}
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
	}

	protected override void OnRightClick()
	{
		base.OnRightClick();
	}

	public override void OnDeactivateForPool()
	{
		base.OnDeactivateForPool();
		_wasAppearAnimationPlayed = false;
	}
}
