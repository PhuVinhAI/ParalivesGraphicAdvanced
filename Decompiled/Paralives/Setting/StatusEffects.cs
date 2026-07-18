using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class StatusEffects : SettingBase
{
	[GenerateDuplicationAPI("")]
	public StatusEffect[] AllStatusEffects;

	[Header("Misc Settings")]
	public StatusEffectEffectTypes StatusEffectNeededForEmotionBar;

	public float TogetherCardIntervalMultiplier = 2.66f;

	public StatusEffect GetStatusEffectByGUID(ulong GUID)
	{
		StatusEffect[] allStatusEffects = AllStatusEffects;
		foreach (StatusEffect statusEffect in allStatusEffects)
		{
			if (statusEffect.GUID == GUID)
			{
				return statusEffect;
			}
		}
		return null;
	}

	private void FillManagerDictionary()
	{
		StatusEffectManager instance = StatusEffectManager.Instance;
		instance.StatusEffects.Clear();
		instance.StatusEffectsByEffectTypes.Clear();
		if (AllStatusEffects == null)
		{
			return;
		}
		instance.TogetherCardsSetting = Settings.Get<Together>();
		instance.TogetherCardMultiplier = TogetherCardIntervalMultiplier;
		StatusEffect[] allStatusEffects = AllStatusEffects;
		foreach (StatusEffect statusEffect in allStatusEffects)
		{
			instance.StatusEffects.Add(statusEffect.GUID, statusEffect);
			if (statusEffect.Effects == null)
			{
				continue;
			}
			StatusEffectEffect[] effects = statusEffect.Effects;
			foreach (StatusEffectEffect statusEffectEffect in effects)
			{
				if (!instance.StatusEffectsByEffectTypes.ContainsKey(statusEffectEffect.EffectType))
				{
					instance.StatusEffectsByEffectTypes.Add(statusEffectEffect.EffectType, new Dictionary<ulong, StatusEffect>());
				}
				if (!instance.StatusEffectsByEffectTypes[statusEffectEffect.EffectType].ContainsKey(statusEffect.GUID))
				{
					instance.StatusEffectsByEffectTypes[statusEffectEffect.EffectType].Add(statusEffect.GUID, statusEffect);
				}
			}
		}
	}

	public override void Start()
	{
		SetInjectStatusEffectAction();
		FillManagerDictionary();
	}

	public override void UpdateWhenDirty()
	{
		SetInjectStatusEffectAction();
		FillManagerDictionary();
	}

	private void SetInjectStatusEffectAction()
	{
		if (AllStatusEffects == null)
		{
			return;
		}
		StatusEffect[] allStatusEffects = AllStatusEffects;
		foreach (StatusEffect statusEffect in allStatusEffects)
		{
			statusEffect.ActionInjectToSelectedCharacter = delegate
			{
				ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
				if (selectedCharacterGUID != 0L)
				{
					AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
					StatusEffectManager.Instance.AddStatusEffectToCharacter(character, statusEffect.GUID, new AddStatusEffectData
					{
						OverrideDuration = 1440f
					});
				}
			};
			statusEffect.ActionDuplicate = delegate
			{
				StatusEffectDuplicator.Duplicate(statusEffect);
				UIInspector[] array = Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
			};
		}
	}
}
