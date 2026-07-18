public class HasReceivedLetterEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character != null)
		{
			foreach (MailboxLetterData mailboxLetter in character.Data.MailboxLetters)
			{
				if (mailboxLetter.LetterGUID == requirement.Letter && mailboxLetter.SenderCharacter == data.OtherCharacterGUID)
				{
					return true;
				}
			}
		}
		foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
		{
			if (!(_assetManager.GetAsset(ownedLot) is AssetLot { Data: not null } assetLot) || assetLot.Data.MailboxLetters == null)
			{
				continue;
			}
			foreach (MailboxLetterData mailboxLetter2 in assetLot.Data.MailboxLetters)
			{
				if (mailboxLetter2.LetterGUID == requirement.Letter && mailboxLetter2.SenderCharacter == data.OtherCharacterGUID)
				{
					return true;
				}
			}
		}
		return false;
	}
}
