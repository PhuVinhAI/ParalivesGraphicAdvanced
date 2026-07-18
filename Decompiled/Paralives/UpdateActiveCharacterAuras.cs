using System.Collections.Generic;
using Setting;

public class UpdateActiveCharacterAuras : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		List<AssetCharacter> characters = CharacterManager.Instance.Characters;
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		Dictionary<AssetCharacter, List<ulong>> charactersWithActiveAuras = AuraManager.Instance.CharactersWithActiveAuras;
		charactersWithActiveAuras.Clear();
		foreach (AssetCharacter item in characters)
		{
			if (!item.IsLoaded || !item.IsVisibleInWorld || !item.IsVisualLoaded)
			{
				continue;
			}
			foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in item.Data.StatusEffectSaveData)
			{
				if (statusEffectSaveDatum == null)
				{
					continue;
				}
				StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
				if (statusEffectByGUID == null || statusEffectByGUID.Effects == null || statusEffectByGUID.Effects.Length == 0)
				{
					continue;
				}
				StatusEffectEffect[] effects = statusEffectByGUID.Effects;
				foreach (StatusEffectEffect statusEffectEffect in effects)
				{
					if (statusEffectEffect.EffectType == StatusEffectEffectTypes.Aura)
					{
						if (!charactersWithActiveAuras.ContainsKey(item))
						{
							charactersWithActiveAuras[item] = new List<ulong> { statusEffectEffect.Aura };
						}
						if (!charactersWithActiveAuras[item].Contains(statusEffectEffect.Aura))
						{
							charactersWithActiveAuras[item].Add(statusEffectEffect.Aura);
						}
					}
				}
			}
		}
	}
}
