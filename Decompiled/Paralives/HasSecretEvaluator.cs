using System.Collections.Generic;

public class HasSecretEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		List<AssetCharacterSecretData> secrets = _assetManager.GetCharacter(data.CharacterGUID).Data.Secrets;
		if (requirement.Secret == 0L)
		{
			return secrets.Count > 0;
		}
		foreach (AssetCharacterSecretData item in secrets)
		{
			if (item.SecretGUID == requirement.Secret)
			{
				return true;
			}
		}
		return false;
	}
}
