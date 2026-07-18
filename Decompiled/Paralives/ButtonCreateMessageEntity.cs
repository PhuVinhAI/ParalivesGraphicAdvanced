using System;
using UnityEngine;

public class ButtonCreateMessageEntity : ButtonAction
{
	[Header("Message Component")]
	public string MessageComponentName;

	public bool FadeToBlackTransition;

	private int _playerIndex;

	private void Start()
	{
		_playerIndex = GetComponentInParent<UIWindow>().PlayerOwnerIndex;
	}

	protected override void OnButtonPressed()
	{
		DoAction();
	}

	public void DoAction()
	{
		if (FadeToBlackTransition)
		{
			UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(_playerIndex);
			uITransitionFade.ActionFadedIn = SendMessage;
			uITransitionFade.Show();
		}
		else
		{
			SendMessage();
		}
	}

	private void SendMessage()
	{
		Type type = Type.GetType(MessageComponentName + ", Paralives");
		if (typeof(MessageBase).IsAssignableFrom(type))
		{
			((MessageBase)Activator.CreateInstance(type)).PlayerIndex = _playerIndex;
			MessageBase messageBase = (MessageBase)Activator.CreateInstance(type);
			messageBase.PlayerIndex = _playerIndex;
			SystemManager.Instance.RegisterMessage(messageBase);
		}
		else
		{
			Debug.LogWarning("Trying to send message of type " + type);
		}
	}
}
