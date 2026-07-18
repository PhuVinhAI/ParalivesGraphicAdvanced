namespace Setting;

public class VoiceOvers : SettingBase
{
	public Actor[] Actors;

	[SettingItemReference(typeof(VoiceOvers), "Actors", true)]
	public ulong DefaultActor;

	[SettingItemReference(typeof(VoiceOvers), "Actors", true)]
	public ulong ChildActor;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong DemoVoiceOverContainer;

	public Actor GetActorByGUID(ulong GUID)
	{
		Actor[] actors = Actors;
		foreach (Actor actor in actors)
		{
			if (actor.GUID == GUID)
			{
				return actor;
			}
		}
		return null;
	}
}
