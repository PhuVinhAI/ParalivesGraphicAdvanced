public class SetScheduledOccupationEvent : ParaMessageSystem<MessageSetScheduledOccupation>
{
	public override void UpdateMessage(MessageSetScheduledOccupation message)
	{
		ulong characterGUID = message.CharacterGUID;
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character != null)
		{
			character.Data.CurrentOccupationIndex = character.Data.OccupationIndexToGoTo;
			if (character.Data.OccupationIndexToGoTo != -1)
			{
				character.Data.CurrentlyAffectedOccupationIndex = character.Data.OccupationIndexToGoTo;
			}
		}
	}
}
