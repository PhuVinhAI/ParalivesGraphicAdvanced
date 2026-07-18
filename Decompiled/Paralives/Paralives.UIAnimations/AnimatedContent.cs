using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimatedContent : MonoBehaviour
{
	[Header("AnimatedContent")]
	[Tooltip("Animation to be played when the window becomes visible (in transition) and when it becomes not visible (out transition)")]
	public GameObject Content;

	public AnimationUnit TransitionAnimation;

	private bool _isVisible;

	private bool _inited;

	public bool IsVisibleOrAnimating
	{
		get
		{
			if (!IsVisible)
			{
				return IsAnimating;
			}
			return true;
		}
	}

	public bool IsAnimating
	{
		get
		{
			if (TransitionAnimation != null)
			{
				return TransitionAnimation.IsPlaying();
			}
			return false;
		}
	}

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			if (value == IsVisible && _inited)
			{
				return;
			}
			_inited = true;
			_isVisible = value;
			if (value)
			{
				OnShow();
				Content.SetActive(value: true);
				if (TransitionAnimation != null)
				{
					TransitionAnimation.Play();
				}
			}
			else
			{
				OnHide();
				if (TransitionAnimation != null)
				{
					TransitionAnimation.Play(isIn: false);
				}
			}
		}
	}

	private void LateUpdate()
	{
		Content.SetActive(IsVisibleOrAnimating);
	}

	public virtual void Show()
	{
		IsVisible = true;
	}

	public virtual void Hide()
	{
		IsVisible = false;
	}

	public virtual void Toggle()
	{
		IsVisible = !IsVisible;
	}

	protected virtual void OnShow()
	{
	}

	protected virtual void OnHide()
	{
	}
}
