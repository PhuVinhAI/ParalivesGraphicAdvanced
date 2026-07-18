using UnityEngine;

public class TeleportToTargetLocatorProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		data.Interaction.TargetItem.IsSome(out var value);
		int num = ((!outcome.InvertRotation) ? 1 : (-1));
		character.Data.Position = value.LocatorPosition;
		character.Data.Rotation = Quaternion.Euler(0f, value.LocatorRotation * (float)num, 0f);
		return _normalResult;
	}
}
