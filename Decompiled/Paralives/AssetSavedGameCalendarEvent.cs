using System;

[Serializable]
public class AssetSavedGameCalendarEvent
{
	public int InstanceID;

	public ulong CalendarEventGUID;

	public float StartParaTime;

	public float Duration;

	public ulong Lot;

	public int ClaimedTickets;
}
