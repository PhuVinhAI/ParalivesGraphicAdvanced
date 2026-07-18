using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public sealed class SuccessRateManager
{
	private static readonly Lazy<SuccessRateManager> lazy = new Lazy<SuccessRateManager>(() => new SuccessRateManager());

	public static SuccessRateManager Instance => lazy.Value;

	public bool IsSuccess(float successRateBaseLevel, ulong[] successRateModifiers, SuccessRateData data, bool ignoreGlobalModifiers = false)
	{
		Logger<SuccessRateManager>.GetLogger()?.LogMsg("New Success Rate", "IsSuccess", 16, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SuccessRateManager.cs");
		int num = UnityEngine.Random.Range(0, 100);
		float totalEffect = GetTotalEffect(successRateBaseLevel, successRateModifiers, data, ignoreGlobalModifiers);
		Logger<SuccessRateManager>.GetLogger()?.LogMsg($"Random value {num} to hit success chance {totalEffect}", "IsSuccess", 19, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SuccessRateManager.cs");
		return (float)num <= totalEffect;
	}

	public (bool isSuccess, float value, float target) GetIsSuccessAndValues(float successRateBaseLevel, ulong[] successRateModifiers, SuccessRateData data, bool ignoreGlobalModifiers = false)
	{
		Logger<SuccessRateManager>.GetLogger()?.LogMsg("New Success Rate", "GetIsSuccessAndValues", 25, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SuccessRateManager.cs");
		int num = UnityEngine.Random.Range(0, 100);
		float totalEffect = GetTotalEffect(successRateBaseLevel, successRateModifiers, data, ignoreGlobalModifiers);
		Logger<SuccessRateManager>.GetLogger()?.LogMsg($"Random value {num} to hit success chance {totalEffect}", "GetIsSuccessAndValues", 28, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SuccessRateManager.cs");
		return (isSuccess: (float)num <= totalEffect, value: num, target: totalEffect);
	}

	public float GetTotalEffect(float successRateBaseLevel, ulong[] successRateModifiers, SuccessRateData data, bool ignoreGlobalModifiers = false)
	{
		return GetTotalEffect(successRateBaseLevel, GetEffectsAndReasons(successRateModifiers, data, ignoreGlobalModifiers));
	}

	public float GetTotalEffect(float successRateBaseLevel, (float effect, string reason)[] effectsAndReasons)
	{
		float num = successRateBaseLevel;
		Logger<SuccessRateManager>.GetLogger()?.LogMsg($"Base level {successRateBaseLevel}", "GetTotalEffect", 40, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SuccessRateManager.cs");
		float num2 = 0f;
		for (int i = 0; i < effectsAndReasons.Length; i++)
		{
			(float, string) tuple = effectsAndReasons[i];
			num2 += tuple.Item1;
			Logger<SuccessRateManager>.GetLogger()?.LogMsg($"{tuple.Item2}: {tuple.Item1}", "GetTotalEffect", 45, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SuccessRateManager.cs");
		}
		num += num2;
		num = Mathf.Clamp(num, 0f, 100f);
		return Mathf.RoundToInt(num);
	}

	public string GetSuccessDetailsToString(float successRateBaseLevel, ulong[] successRateModifiers, SuccessRateData data)
	{
		return GetSuccessDetailsToString(successRateBaseLevel, GetEffectsAndReasons(successRateModifiers, data));
	}

	public string GetSuccessDetailsToString(float successRateBaseLevel, (float effect, string reason)[] effectsAndReasons)
	{
		string text = "Base rate " + successRateBaseLevel + "\n";
		for (int i = 0; i < effectsAndReasons.Length; i++)
		{
			(float, string) tuple = effectsAndReasons[i];
			text = text + tuple.Item2 + "\n";
		}
		return text;
	}

	public (float effect, string reason)[] GetEffectsAndReasons(ulong[] successRateModifiers, SuccessRateData data, bool ignoreGlobalModifiers = false)
	{
		List<(float, string)> list = new List<(float, string)>();
		SuccessRates successRates = Settings.Get<SuccessRates>();
		if (!ignoreGlobalModifiers)
		{
			SuccessModifierNamedRequirement[] globalSuccessRateModifiers = successRates.GlobalSuccessRateModifiers;
			foreach (SuccessModifierNamedRequirement successModifierNamedRequirement in globalSuccessRateModifiers)
			{
				float num = ContextEvaluationManager.Instance.EvaluateFloat(successModifierNamedRequirement.Requirement, new ContextData
				{
					CharacterGUID = data.CharacterGUID,
					OtherCharacterGUID = data.OtherCharacterGUID,
					SocialGroupGUID = data.SocialGroupGUID,
					SkinGUID = data.SkinGUID
				});
				if (num != 0f)
				{
					string item = TranslationManager.Get("SuccessModifier_" + successModifierNamedRequirement.DisplayName);
					list.Add((num, item));
				}
			}
		}
		if (successRateModifiers == null)
		{
			return list.ToArray();
		}
		foreach (ulong num2 in successRateModifiers)
		{
			if (num2 == 0L)
			{
				continue;
			}
			SuccessModifierGroup successModifierGroupByGUID = successRates.GetSuccessModifierGroupByGUID(num2);
			if (successModifierGroupByGUID.NamedRequirements == null)
			{
				continue;
			}
			SuccessModifierNamedRequirement[] globalSuccessRateModifiers = successModifierGroupByGUID.NamedRequirements;
			foreach (SuccessModifierNamedRequirement successModifierNamedRequirement2 in globalSuccessRateModifiers)
			{
				float num3 = ContextEvaluationManager.Instance.EvaluateFloat(successModifierNamedRequirement2.Requirement, new ContextData
				{
					CharacterGUID = data.CharacterGUID,
					OtherCharacterGUID = data.OtherCharacterGUID,
					SocialGroupGUID = data.SocialGroupGUID,
					SkinGUID = data.SkinGUID
				});
				if (num3 != 0f)
				{
					string item2 = TranslationManager.Get("SuccessModifier_" + successModifierNamedRequirement2.DisplayName);
					list.Add((num3, item2));
				}
			}
		}
		return list.ToArray();
	}

	private string Plus(float number)
	{
		return $"{number:+#;-#;0}";
	}
}
