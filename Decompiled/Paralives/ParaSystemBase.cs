using System;

public class ParaSystemBase
{
	public State ElligibleStates;

	public bool IsPlayerSystem;

	public virtual bool IsMessageSystem => false;

	public virtual bool HasMessages => false;

	public virtual bool IsMessageSystemOfType(Type messageType)
	{
		return false;
	}

	public virtual void AddMessage(MessageBase message)
	{
	}

	public virtual void Update()
	{
	}

	public virtual void UpdateForPlayer(Player player)
	{
	}

	public virtual void UpdateForMessage()
	{
	}

	public virtual void LateUpdate()
	{
	}

	public virtual void LateUpdateForPlayer(Player player)
	{
	}

	public virtual void LateUpdateForMessage()
	{
	}
}
