using UnityEngine;

public class CallMessageProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.MessageToCall == null || outcome.MessageToCall.Length == 0 || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		MessageBase messageBase = SystemManager.Instance.RegisterMessage(outcome.MessageToCall);
		if (messageBase == null)
		{
			Debug.LogError("Tried to call a message named \"" + outcome.MessageToCall + "\" but there is no message class with that name.");
			return _errorResult;
		}
		messageBase.CharacterGUID = data.CharacterGUID;
		messageBase.PlayerIndex = 0;
		for (int i = 0; i < PlayerManager.Instance.PlayerCount; i++)
		{
			Player player = PlayerManager.Instance.GetHybridPlayer(i).Player;
			if (player.HasCharacterSelected(data.CharacterGUID))
			{
				messageBase.PlayerIndex = player.PlayerIndex;
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Call message " + outcome.MessageToCall;
	}
}
