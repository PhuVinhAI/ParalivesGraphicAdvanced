using System;
using Paralives.UIAnimations;
using Setting;
using UnityEngine;

public class UIContainer : FocusableGroup
{
	[Tooltip("Animation to be played when the window becomes visible (in transition) and when it becomes not visible (out transition)")]
	public Paralives.UIAnimations.AnimationUnit TransitionAnimation;

	[Header("Audio")]
	public AudioContainerReference OnShowAudio;

	public AudioContainerReference OnHideAudio;

	private bool _isVisible;

	private bool _inited;

	private float _timeVisible;

	private int _frameVisible;

	private GameObject _content;

	private bool _contentIsSet;

	private UIManager _uiManager;

	private bool _uiManagerIsSet;

	public Action HideAction;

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

	public float TimeVisible => _timeVisible;

	public float FrameVisible => _frameVisible;

	public virtual GameObject Content
	{
		get
		{
			if (!_contentIsSet)
			{
				_contentIsSet = true;
				_content = base.transform.GetChild(0).gameObject;
			}
			return _content;
		}
	}

	public UIManager UIManager
	{
		get
		{
			if (!_uiManagerIsSet)
			{
				_uiManagerIsSet = true;
				_uiManager = GetComponentInParent<UIManager>();
			}
			return _uiManager;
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
				InternalOnShow();
				OnShow();
				Content.SetActive(value: true);
				if (TransitionAnimation != null)
				{
					TransitionAnimation.Play();
				}
				OnShowAudio.PlayAudioContainer();
			}
			else
			{
				InternalOnHide();
				OnHide();
				if (TransitionAnimation != null)
				{
					TransitionAnimation.Play(isIn: false);
				}
				OnHideAudio.PlayAudioContainer();
			}
		}
	}

	protected virtual void LateUpdate()
	{
		bool activeInHierarchy = Content.activeInHierarchy;
		bool flag = _isVisible || IsAnimating;
		Content.SetActive(flag);
		if (flag)
		{
			_timeVisible += Time.unscaledDeltaTime;
			_frameVisible++;
			if (_frameVisible == 2)
			{
				InternalOnShowOneFrameLater();
			}
		}
		if (activeInHierarchy && !Content.activeInHierarchy)
		{
			_timeVisible = 0f;
			_frameVisible = 0;
			OnHidden();
		}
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

	public virtual void Back()
	{
	}

	protected virtual void InternalOnShow()
	{
	}

	protected virtual void InternalOnShowOneFrameLater()
	{
	}

	protected virtual void InternalOnHide()
	{
	}

	protected virtual void OnShow()
	{
	}

	protected virtual void OnHide()
	{
		HideAction?.Invoke();
	}

	protected virtual void OnHidden()
	{
	}
}
