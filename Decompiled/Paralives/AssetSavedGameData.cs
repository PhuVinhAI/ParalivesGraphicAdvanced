using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

[Serializable]
public class AssetSavedGameData
{
	public float TotalMinutes;

	public float LastTotalMinutes;

	public int LatestInstanceID;

	public ulong CurrentTownGUID;

	public ulong CurrentHouseholdGUID;

	public ulong Storyteller;

	public Storyteller CustomStoryteller;

	public bool UsesCustomStoryteller;

	public int DayOfLastStoryCardGiven = -1;

	public Vector3 PlayerCameraPos;

	public float PlayerCameraDistance;

	public Vector3 PlayerCameraRotation;

	public float PlayerCameraXAngleRatio;

	public int PlayerCurrentSelectedFloorLayer;

	public List<AssetSavedGameNewspaperData> Newspapers = new List<AssetSavedGameNewspaperData>();

	public int IndexOfDayOnWhichLettersWereLastGenerated = -1;

	public List<AssetKnownInformationOnCharacterData> KnownInformationOnCharacters = new List<AssetKnownInformationOnCharacterData>();

	public SocialGroupData SocialGroupData = new SocialGroupData();

	public List<AssetSavedGameCalendarEvent> CalendarEvents = new List<AssetSavedGameCalendarEvent>();

	public List<MailboxLetterData> MailboxQueue = new List<MailboxLetterData>();

	public ulong SpecialLotSpawned;

	public float NPCInitiativeCooldown;

	public List<int> SpawnersCollectedToday = new List<int>();

	public List<AssetSavedGameMuseumDonationData> MuseumDonationData = new List<AssetSavedGameMuseumDonationData>();

	public List<ulong> MuseumRewardsClaimed = new List<ulong>();

	public List<AssetSavedGameMuseumDonationData> CommunityCenterDonations = new List<AssetSavedGameMuseumDonationData>();

	public List<ulong> CommunityCenterRewardsClaimed = new List<ulong>();

	public List<AssetSavedGameTakenRequests> TakenRequests = new List<AssetSavedGameTakenRequests>();

	public bool HasReceivedFirstBill;

	public List<float> TimesToSpawnPatrons = new List<float>();

	public List<ulong> VisitedLots = new List<ulong>();
}
