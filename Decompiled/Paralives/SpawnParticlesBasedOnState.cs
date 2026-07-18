using System.Collections.Generic;
using System.Text;

public class SpawnParticlesBasedOnState : ComponentBasedOnState<SpawnParticlesStateRule, SpawnParticlesStateSubRule>
{
	public Dictionary<(ulong, ParticleEffectTypes), ParticleEffectInstance> ParticlesPlaying { get; set; } = new Dictionary<(ulong, ParticleEffectTypes), ParticleEffectInstance>();

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("SpawnParticlesBasedOnState:");
		if (ItemStateRules.Count <= 0)
		{
			return;
		}
		yaml.AppendLine(" ItemStateRules:");
		foreach (SpawnParticlesStateRule itemStateRule in ItemStateRules)
		{
			yaml.AppendLine("  StateGUID:" + itemStateRule.State);
			if (itemStateRule.ItemSubRules.Count <= 0)
			{
				continue;
			}
			yaml.AppendLine("  ItemStateSubRules:");
			foreach (SpawnParticlesStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				int particleEffectToPlay = (int)itemSubRule.ParticleEffectToPlay;
				yaml.AppendLine("   ParticleType:" + particleEffectToPlay);
				yaml.AppendLine("   TargetObject:" + itemSubRule.TargetObject);
				if (itemSubRule.StateEvent != ItemStateEvent.OnEnter)
				{
					yaml.AppendLine("   StateEvent:" + itemSubRule.StateEvent);
				}
				yaml.AppendLine("   ComparaisonThreshold:" + itemSubRule.ComparaisonThreshold);
				yaml.AppendLine("   Value:" + itemSubRule.Value);
			}
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		SpawnParticlesStateRule spawnParticlesStateRule = null;
		SpawnParticlesStateSubRule spawnParticlesStateSubRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "  StateGUID")
			{
				spawnParticlesStateRule = new SpawnParticlesStateRule();
				ItemStateRules.Add(spawnParticlesStateRule);
				Put(ref spawnParticlesStateRule.State);
			}
			if (!(text == "  ItemStateSubRules"))
			{
				continue;
			}
			do
			{
				i++;
				(text, base.Value) = lines[i];
				if (text == "   ParticleType")
				{
					spawnParticlesStateSubRule = new SpawnParticlesStateSubRule();
					int result2;
					if (EnumService.TryParse<ParticleEffectTypes>(base.Value, out var result))
					{
						spawnParticlesStateSubRule.ParticleEffectToPlay = result;
					}
					else if (int.TryParse(base.Value, out result2))
					{
						spawnParticlesStateSubRule.ParticleEffectToPlay = (ParticleEffectTypes)result2;
					}
				}
				if (text == "   StateEvent")
				{
					spawnParticlesStateSubRule.StateEvent = EnumService.Parse<ItemStateEvent>(base.Value);
				}
				if (text == "   TargetObject")
				{
					Put(ref spawnParticlesStateSubRule.TargetObject);
				}
				if (text == "   ComparaisonThreshold")
				{
					spawnParticlesStateSubRule.ComparaisonThreshold = EnumService.Parse<ComparaisonOperator>(base.Value);
				}
				if (text == "   Value")
				{
					spawnParticlesStateRule.ItemSubRules.Add(spawnParticlesStateSubRule);
					Put(ref spawnParticlesStateSubRule.Value);
				}
			}
			while (text[2] == ' ' && i < lines.Count - 1);
			i--;
		}
	}
}
