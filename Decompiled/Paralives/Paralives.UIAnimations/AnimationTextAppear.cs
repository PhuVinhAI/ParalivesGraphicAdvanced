using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimationTextAppear : AnimationPulse
{
	public enum TextSound
	{
		None,
		CharacterAppear,
		Interval
	}

	private static char[] _heavyCharacters = new char[4] { ',', '.', '?', '!' };

	private List<float> _characterProgress;

	private List<float> _characterWeights = new List<float>();

	private int _invisibleCharacterCount;

	private int _lastVisibleCharacterCount;

	private float _lastTimeSoundPlayed;

	[HideInInspector]
	public int PunctuationWaitTimeFactor = 10;

	[HideInInspector]
	public TextSound Sound;

	[HideInInspector]
	public float SpeechSoundInterval = 0.2f;

	public override bool CanEase => false;

	public int CharacterCount
	{
		get
		{
			TextTargetTypes targetType = (TextTargetTypes)TargetType;
			if (targetType == TextTargetTypes.TextMeshProUI || targetType == TextTargetTypes.TextMeshPro)
			{
				return GetTarget<TMP_Text>().text.Length;
			}
			return 0;
		}
	}

	public override void OnStart()
	{
		_lastVisibleCharacterCount = 0;
		TextTargetTypes targetType = (TextTargetTypes)TargetType;
		if (targetType != TextTargetTypes.TextMeshProUI && targetType != TextTargetTypes.TextMeshPro)
		{
			return;
		}
		TMP_Text target = GetTarget<TMP_Text>();
		target.maxVisibleCharacters = 0;
		int num = 0;
		List<char> list = new List<char>();
		list.AddRange(_heavyCharacters);
		_characterWeights.Clear();
		bool flag = false;
		for (int i = 0; i < CharacterCount; i++)
		{
			char c = target.text[i];
			int num2 = ((!list.Contains(c)) ? 1 : PunctuationWaitTimeFactor);
			if (c == '<')
			{
				flag = true;
			}
			if (flag)
			{
				num2 = 0;
				_invisibleCharacterCount++;
			}
			num += num2;
			_characterWeights.Add(num2);
			if (c == '>')
			{
				flag = false;
			}
		}
		_characterProgress = new List<float>();
		float num3 = 1f / (float)num;
		float num4 = 0f;
		for (int j = 0; j < CharacterCount; j++)
		{
			float num5 = _characterWeights[j] * num3;
			num4 += num5;
			_characterProgress.Add(num4);
		}
	}

	public override void ResetToDefaultState()
	{
		base.ResetToDefaultState();
		TextTargetTypes targetType = (TextTargetTypes)TargetType;
		if (targetType == TextTargetTypes.TextMeshProUI || targetType == TextTargetTypes.TextMeshPro)
		{
			GetTarget<TMP_Text>().maxVisibleCharacters = 99999;
		}
	}

	protected override void UpdateAnimation()
	{
		TextTargetTypes targetType = (TextTargetTypes)TargetType;
		if (targetType == TextTargetTypes.TextMeshProUI || targetType == TextTargetTypes.TextMeshPro)
		{
			TMP_Text target = GetTarget<TMP_Text>();
			if (base.AnimationProgress == 0f)
			{
				target.maxVisibleCharacters = 0;
				return;
			}
			if (base.AnimationProgress == 1f)
			{
				target.maxVisibleCharacters = 99999;
				return;
			}
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < CharacterCount; i++)
			{
				if (_characterWeights[i] == 0f)
				{
					num2++;
				}
				if (_characterProgress[i] > base.AnimationProgress)
				{
					num = i + 1;
					break;
				}
			}
			int num3 = (target.maxVisibleCharacters = num - num2);
			if (Sound == TextSound.CharacterAppear && num3 != _lastVisibleCharacterCount)
			{
				PlayTextSound();
			}
			_lastVisibleCharacterCount = num3;
		}
		if (Sound == TextSound.Interval && base.GameTime - _lastTimeSoundPlayed > SpeechSoundInterval)
		{
			PlayTextSound();
		}
	}

	private void PlayTextSound()
	{
		_lastTimeSoundPlayed = base.GameTime;
	}
}
