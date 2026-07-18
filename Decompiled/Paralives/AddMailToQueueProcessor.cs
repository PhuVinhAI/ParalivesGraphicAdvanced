using Setting;
using UnityEngine;

public class AddMailToQueueProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		MailboxManager.Instance.AddMailToQueue(outcome.Letter, characterByGUID);
		Debug.Log("Add mail to queue");
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		Letter letterByGUID = Settings.Get<Mailbox>().GetLetterByGUID(outcome.Letter);
		string text = ((letterByGUID == null) ? "[Unknown]" : letterByGUID.DisplayName);
		return "Add mail " + text + " to queue";
	}
}
