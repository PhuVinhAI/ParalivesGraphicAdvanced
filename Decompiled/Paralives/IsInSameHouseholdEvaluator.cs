using System.Collections.Generic;

public class IsInSameHouseholdEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		(AssetData[], int) assetsOfType = _assetManager.GetAssetsOfType<AssetHousehold>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			List<ulong> characters = ((AssetHousehold)assetsOfType.Item1[i]).Data.Characters;
			if (characters.Contains(data.CharacterGUID) && characters.Contains(data.OtherCharacterGUID))
			{
				return true;
			}
		}
		return false;
	}
}
