using UnityEngine;

namespace Paralives.UIAnimations;

public abstract class AnimationAbstract : AnimationUnit
{
	public enum TimeTypes
	{
		Unscaled,
		Scaled
	}

	public enum AlphaTargetTypes
	{
		CanvasGroup,
		Image,
		SpriteRenderer,
		Text,
		TextMesh,
		TextMeshProUI,
		TextMeshPro
	}

	public enum ColorTargetTypes
	{
		Image,
		SpriteRenderer,
		MeshRenderer,
		Text,
		TextMesh,
		TextMeshProUI,
		TextMeshPro
	}

	public enum TextureTargetTypes
	{
		Image,
		SpriteRenderer,
		MeshRenderer
	}

	public enum TextTargetTypes
	{
		Text,
		TextMesh,
		TextMeshProUI,
		TextMeshPro
	}

	[HideInInspector]
	public int TargetType;

	[HideInInspector]
	public bool UseCustomTarget;

	[HideInInspector]
	public GameObject CustomTarget;

	[HideInInspector]
	public bool Loop;

	[HideInInspector]
	public float LoopDelay;

	[HideInInspector]
	public bool StartOnEnable;

	[HideInInspector]
	public bool StopOnDisable;

	[HideInInspector]
	public TimeTypes TimeChannel;

	protected bool _isPlaying;

	protected float _runningTimer;

	protected float _delayTimer;

	protected float _loopDelayTimer;

	private bool _cachedTargetSet;

	private Component _cachedTarget;

	public bool HasInitiated { get; private set; }

	public virtual float CurrentDuration => 0f;

	public virtual float Delay => 0f;

	public virtual bool CanEase => true;

	public virtual bool HasDuration => true;

	public virtual bool CanStop => true;

	public float RuningTimer => _runningTimer;

	public float DelayTimer => _delayTimer;

	public GameObject TargetObject
	{
		get
		{
			if (!UseCustomTarget || !(CustomTarget != null))
			{
				return base.gameObject;
			}
			return CustomTarget;
		}
	}

	public bool EditorShowEaseGraph { get; set; }

	public float DeltaTime
	{
		get
		{
			if (TimeChannel != TimeTypes.Unscaled)
			{
				return Time.deltaTime;
			}
			return Time.unscaledDeltaTime;
		}
	}

	public float GameTime
	{
		get
		{
			if (TimeChannel != TimeTypes.Unscaled)
			{
				return Time.time;
			}
			return Time.unscaledTime;
		}
	}

	public T GetTarget<T>() where T : Component
	{
		if (!_cachedTargetSet)
		{
			_cachedTargetSet = Application.isPlaying;
			_cachedTarget = TargetObject.GetComponent<T>();
		}
		return (T)_cachedTarget;
	}

	private void Update()
	{
		if (!_isPlaying)
		{
			return;
		}
		if (_delayTimer < Delay)
		{
			_delayTimer += DeltaTime;
		}
		else if (_loopDelayTimer > 0f)
		{
			_loopDelayTimer -= DeltaTime;
		}
		else
		{
			_runningTimer += DeltaTime;
		}
		if (_runningTimer > CurrentDuration)
		{
			_runningTimer = CurrentDuration;
			UpdateAnimation();
			if (Loop)
			{
				_loopDelayTimer = LoopDelay;
				_runningTimer = 0f;
				OnLoop();
			}
			else
			{
				_isPlaying = false;
				OnEnd();
			}
		}
		else
		{
			UpdateAnimation();
		}
	}

	public virtual void Init()
	{
	}

	public virtual void OnStart()
	{
	}

	public virtual void OnEnd()
	{
	}

	public virtual void OnLoop()
	{
	}

	public virtual void ResetToDefaultState()
	{
	}

	protected void StartAnimation()
	{
		_runningTimer = 0f;
		_delayTimer = 0f;
		_isPlaying = true;
		if (!HasInitiated)
		{
			HasInitiated = true;
			Init();
		}
		OnStart();
		UpdateAnimation();
	}

	protected abstract void UpdateAnimation();

	public override void Play(bool isInTransition = true)
	{
	}

	public override void Stop()
	{
		_isPlaying = false;
		if (HasInitiated)
		{
			ResetToDefaultState();
		}
	}

	public override bool IsPlaying()
	{
		if (_isPlaying)
		{
			return base.gameObject.activeInHierarchy;
		}
		return false;
	}

	private void OnEnable()
	{
		if (StartOnEnable)
		{
			Play();
		}
	}

	private void OnDisable()
	{
		if (StopOnDisable)
		{
			Stop();
		}
	}
}
