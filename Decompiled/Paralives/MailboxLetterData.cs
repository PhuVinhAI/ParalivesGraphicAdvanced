using System;
using System.Collections.Generic;

[Serializable]
public class MailboxLetterData
{
	public ulong LetterGUID;

	public float Timestamp;

	public ulong SenderCharacter;

	public bool MarkedAsRead;

	public ulong BillGUID;

	public ulong LotGUID;

	public ulong ReceiverCharacter;

	public List<ulong> OpenedGifts = new List<ulong>();

	public ulong Stamp;

	public bool StampHasCollected;

	public List<string> StringParameters = new List<string>();
}
