using System;
using System.Collections.Generic;

public class ParaMessageSystem<T> : ParaSystemBase where T : MessageBase
{
	protected List<T> _pendingMessages = new List<T>();

	public override bool IsMessageSystem => true;

	public virtual bool ClearMessagesWhenExecutingThem => true;

	public override bool HasMessages => _pendingMessages.Count > 0;

	public override bool IsMessageSystemOfType(Type messageType)
	{
		return messageType == typeof(T);
	}

	public override void UpdateForMessage()
	{
		if (!HasMessages)
		{
			return;
		}
		for (int i = 0; i < _pendingMessages.Count; i++)
		{
			T message = _pendingMessages[i];
			if (ClearMessagesWhenExecutingThem)
			{
				_pendingMessages.RemoveAt(i);
				i--;
			}
			UpdateMessage(message);
		}
	}

	public virtual void UpdateMessage(T message)
	{
	}

	public override void AddMessage(MessageBase message)
	{
		_pendingMessages.Add((T)message);
	}

	public void ClearPendingMessages()
	{
		_pendingMessages.Clear();
	}
}
