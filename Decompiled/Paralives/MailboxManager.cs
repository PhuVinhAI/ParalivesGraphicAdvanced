using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class MailboxManager
{
	private static readonly Lazy<MailboxManager> lazy = new Lazy<MailboxManager>(() => new MailboxManager());

	public static MailboxManager Instance => lazy.Value;

	private MailboxManager()
	{
	}

	public Letter GetLetterByGUID(ulong letterGUID)
	{
		Letter[] letters = Settings.Get<Mailbox>().Letters;
		foreach (Letter letter in letters)
		{
			if (letter.GUID == letterGUID)
			{
				return letter;
			}
		}
		return null;
	}

	public void ResetMailboxes()
	{
		foreach (AssetLot lot in LotManager.Instance.Lots)
		{
			if (lot != null && lot.Data != null)
			{
				if (lot.Data.MailboxLetters != null && lot.Data.MailboxLetters.Count > 0)
				{
					lot.Data.MailboxLetters.Clear();
				}
				if (lot.Data.Bills != null && lot.Data.Bills.Count > 0)
				{
					lot.Data.Bills.Clear();
				}
				lot.IsSaveDirty = true;
			}
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.Data.MailboxLetters != null && character.Data.MailboxLetters.Count > 0)
			{
				character.Data.MailboxLetters.Clear();
			}
		}
		SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers.Clear();
	}

	public List<MailboxLetterData> GetAllSavedLetters()
	{
		List<MailboxLetterData> list = new List<MailboxLetterData>();
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return list;
		}
		if (HouseholdManager.Instance.HasAtLeastOneLot)
		{
			foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
			{
				if (!(AssetManager.Instance.GetAsset(ownedLot) is AssetLot assetLot))
				{
					continue;
				}
				foreach (MailboxLetterData mailboxLetter in assetLot.Data.MailboxLetters)
				{
					list.Add(mailboxLetter);
				}
			}
		}
		foreach (ulong character2 in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(character2);
			if (character != null)
			{
				list.AddRange(character.Data.MailboxLetters);
			}
		}
		return list.OrderBy((MailboxLetterData l) => l.Timestamp).ToList();
	}

	public int GetNumberOfUnreadLetters()
	{
		int num = 0;
		List<MailboxLetterData> allSavedLetters = GetAllSavedLetters();
		for (int i = 0; i < allSavedLetters.Count; i++)
		{
			if (!allSavedLetters[i].MarkedAsRead)
			{
				num++;
			}
		}
		return num;
	}

	public void GenerateIfDue()
	{
		if (IsDueToGenerate())
		{
			Generate();
		}
	}

	public bool IsDueToGenerate()
	{
		Mailbox mailbox = Settings.Get<Mailbox>();
		if (ParaTime.MinutesOfDay < mailbox.DeliveryTime)
		{
			return false;
		}
		int totalDayIndex = ParaTime.GetTotalDayIndex(ParaTime.TotalMinutes);
		if (SavedGameManager.Instance.CurrentSavedGame.Data.IndexOfDayOnWhichLettersWereLastGenerated >= totalDayIndex)
		{
			return false;
		}
		return true;
	}

	public void AddMailToQueue(ulong letterGUID, AssetCharacter character)
	{
		if (Settings.Get<Mailbox>().GetLetterByGUID(letterGUID).Enabled)
		{
			MailboxLetterData item = new MailboxLetterData
			{
				LetterGUID = letterGUID,
				ReceiverCharacter = character.GUID,
				Timestamp = ParaTime.TotalMinutes
			};
			SavedGameManager.Instance.CurrentSavedGame.Data.MailboxQueue.Add(item);
			SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
		}
	}

	public void Generate()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame || !HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		Mailbox mailbox = Settings.Get<Mailbox>();
		if (!mailbox.EnableMailbox)
		{
			return;
		}
		if (SavedGameManager.Instance.CurrentSavedGame.Data.IndexOfDayOnWhichLettersWereLastGenerated == -1)
		{
			List<ulong> charactersInCurrentHousehold = HouseholdManager.Instance.GetCharactersInCurrentHousehold();
			if (charactersInCurrentHousehold.Count > 0)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(charactersInCurrentHousehold[0]);
				MailboxLetterData mailboxLetterData = new MailboxLetterData
				{
					LetterGUID = mailbox.WelcomeLetter,
					Timestamp = ParaTime.TotalMinutes,
					ReceiverCharacter = characterByGUID.GUID
				};
				SetStringParameters(mailboxLetterData);
				characterByGUID.Data.MailboxLetters.Add(mailboxLetterData);
				characterByGUID.IsSaveDirty = true;
			}
			else
			{
				List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
				if (currentPlayerHouseholdLots.Count <= 0)
				{
					return;
				}
				AssetLot assetLot = currentPlayerHouseholdLots[0];
				MailboxLetterData mailboxLetterData2 = new MailboxLetterData
				{
					LetterGUID = mailbox.WelcomeLetter,
					Timestamp = ParaTime.TotalMinutes,
					LotGUID = assetLot.GUID
				};
				SetStringParameters(mailboxLetterData2);
				assetLot.Data.MailboxLetters.Add(mailboxLetterData2);
				assetLot.IsSaveDirty = true;
			}
		}
		List<MailboxLetterData> mailboxQueue = SavedGameManager.Instance.CurrentSavedGame.Data.MailboxQueue;
		foreach (MailboxLetterData item in mailboxQueue)
		{
			item.Timestamp = ParaTime.TotalMinutes;
			Letter letterByGUID = mailbox.GetLetterByGUID(item.LetterGUID);
			if (letterByGUID.AddressedTo == LetterAddressedTo.SpecificCharacter)
			{
				AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(item.ReceiverCharacter);
				if (characterByGUID2 != null)
				{
					SetStringParameters(item);
					characterByGUID2.Data.MailboxLetters.Add(item);
					characterByGUID2.IsSaveDirty = true;
				}
				continue;
			}
			foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
			{
				if (currentPlayerHouseholdLot != null)
				{
					SetStringParameters(item);
					currentPlayerHouseholdLot.Data.MailboxLetters.Add(item);
					currentPlayerHouseholdLot.IsSaveDirty = true;
					if (letterByGUID.AddressedTo == LetterAddressedTo.AnyLotOwnedByThePlayer)
					{
						break;
					}
				}
			}
		}
		mailboxQueue.Clear();
		Letter letterByGUID2 = mailbox.GetLetterByGUID(mailbox.BillLetter);
		if (letterByGUID2 != null && letterByGUID2.DisplayFormat == LetterDisplayFormat.Bill)
		{
			foreach (AssetLot currentPlayerHouseholdLot2 in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
			{
				if (currentPlayerHouseholdLot2 == null)
				{
					continue;
				}
				AssetBillData invoicedNonSentBill = BillManager.Instance.GetInvoicedNonSentBill(currentPlayerHouseholdLot2);
				if (invoicedNonSentBill != null)
				{
					invoicedNonSentBill.WasSent = true;
					invoicedNonSentBill.PaymentDueTimestamp = ParaTime.TotalMinutes + Settings.Get<Bills>().TimeToPayBill;
					MailboxLetterData mailboxLetterData3 = new MailboxLetterData
					{
						LetterGUID = letterByGUID2.GUID,
						Timestamp = ParaTime.TotalMinutes,
						BillGUID = invoicedNonSentBill.GUID,
						LotGUID = currentPlayerHouseholdLot2.GUID
					};
					SetStringParameters(mailboxLetterData3);
					currentPlayerHouseholdLot2.Data.MailboxLetters.Add(mailboxLetterData3);
					if (!SavedGameManager.Instance.CurrentSavedGame.Data.HasReceivedFirstBill)
					{
						UI.Get<UISkillsInProgressAndUpcomingEvents>(0).ShowTutorialFirstBillOverlay(show: true);
					}
					currentPlayerHouseholdLot2.IsSaveDirty = true;
				}
			}
		}
		int totalDayIndex = ParaTime.GetTotalDayIndex(ParaTime.TotalMinutes);
		SavedGameManager.Instance.CurrentSavedGame.Data.IndexOfDayOnWhichLettersWereLastGenerated = totalDayIndex;
		SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
	}

	public void SetStringParameters(MailboxLetterData mailData)
	{
		Letter letterByGUID = Settings.Get<Mailbox>().GetLetterByGUID(mailData.LetterGUID);
		List<string> list = new List<string>();
		AssetCharacter character = AssetManager.Instance.GetCharacter(mailData.SenderCharacter);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(mailData.ReceiverCharacter);
		if (!letterByGUID.CustomLocalizationParameterOrder)
		{
			return;
		}
		EnumAndGuid<MailLocalizationProperty>[] localizationParametersOrder = letterByGUID.LocalizationParametersOrder;
		for (int i = 0; i < localizationParametersOrder.Length; i++)
		{
			switch (localizationParametersOrder[i].Value)
			{
			case MailLocalizationProperty.ReceiverFirstName:
				if (character2 != null)
				{
					list.Add(character2.Data.FirstName);
				}
				else
				{
					list.Add(" ");
				}
				break;
			case MailLocalizationProperty.ReceiverFullName:
				if (character2 != null)
				{
					list.Add(character2.Data.FullName);
				}
				else
				{
					list.Add(" ");
				}
				break;
			case MailLocalizationProperty.SenderFirstName:
				if (character != null)
				{
					list.Add(character.Data.FirstName);
				}
				else
				{
					list.Add(" ");
				}
				break;
			case MailLocalizationProperty.SenderFullName:
				if (character != null)
				{
					list.Add(character.Data.FullName);
				}
				else
				{
					list.Add(" ");
				}
				break;
			case MailLocalizationProperty.TimeElapsedBill:
			{
				AssetBillData billByGUID = BillManager.Instance.GetBillByGUID(mailData.BillGUID);
				if (billByGUID != null)
				{
					list.Add(FormatService.GetElapsedTimeFromMinutes(Mathf.Ceil(billByGUID.InvoicedTimestamp - billByGUID.CreatedTimestamp)));
				}
				else
				{
					list.Add(" ");
				}
				break;
			}
			}
		}
		mailData.StringParameters = list;
	}

	public CollectibleElement GetRandomStamp()
	{
		Collectibles collectibles = Settings.Get<Collectibles>();
		Mailbox mailbox = Settings.Get<Mailbox>();
		List<CollectibleElement> list = new List<CollectibleElement>();
		CollectibleElement collectibleElement = null;
		CollectibleElement[] allCollectibleElements = collectibles.AllCollectibleElements;
		foreach (CollectibleElement collectibleElement2 in allCollectibleElements)
		{
			if (collectibleElement2.CollectibleCategory == mailbox.StampCategory)
			{
				if (collectibleElement2.ForceThisStamp)
				{
					collectibleElement = collectibleElement2;
				}
				for (int j = 0; j < Settings.Get<ItemSpawnerGroups>().GetSpawnerWeightByGUID(collectibleElement2.Rarity); j++)
				{
					list.Add(collectibleElement2);
				}
			}
		}
		if (collectibleElement != null)
		{
			return collectibleElement;
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}
}
