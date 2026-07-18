using System;
using Setting;
using UnityEngine;

public class ParaToggle : ParaButton
{
	public AudioContainerReference ToggleOnAudio;

	public AudioContainerReference ToggleOffAudio;

	private bool _isOn;

	private bool _isParaToggleGroupSet;

	private ParaToggleGroup _paraToggleGroup;

	public float IsOnStartTime { get; private set; }

	public Action OnTurnedOnCallback { get; set; }

	public Action OnTurnedOffCallback { get; set; }

	public bool IsOn
	{
		get
		{
			return _isOn;
		}
		set
		{
			if (value != _isOn)
			{
				_isOn = value;
				if (_isOn)
				{
					IsOnStartTime = Time.realtimeSinceStartup;
					OnTurnedOnCallback?.Invoke();
					OnTurnedOn();
				}
				else
				{
					OnTurnedOffCallback?.Invoke();
					OnTurnedOff();
				}
			}
		}
	}

	public ParaToggleGroup ParaToggleGroup
	{
		get
		{
			if (!_isParaToggleGroupSet)
			{
				_isParaToggleGroupSet = true;
				_paraToggleGroup = GetComponentInParent<ParaToggleGroup>();
			}
			return _paraToggleGroup;
		}
	}

	public void SetIsOnNoCallback(bool value)
	{
		_isOn = value;
	}

	protected override void OnClick()
	{
		base.OnClick();
		if (!(ParaToggleGroup != null) || !IsOn)
		{
			IsOn = !IsOn;
			if (IsOn)
			{
				ToggleOnAudio.PlayAudioContainer();
			}
			else
			{
				ToggleOffAudio.PlayAudioContainer();
			}
		}
	}

	protected virtual void OnTurnedOn()
	{
	}

	protected virtual void OnTurnedOff()
	{
	}
}
