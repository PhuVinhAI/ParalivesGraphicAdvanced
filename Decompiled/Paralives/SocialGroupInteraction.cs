using System;

[Serializable]
public class SocialGroupInteraction
{
	public InteractionManager.NewInteractionValues NewInteractionValues;

	public SocialGroupActivity CurrentActivity;

	public ulong SocialClusterGUID;

	public SocialGroupInteraction(InteractionManager.NewInteractionValues newInteractionValues)
	{
		NewInteractionValues = newInteractionValues;
	}
}
