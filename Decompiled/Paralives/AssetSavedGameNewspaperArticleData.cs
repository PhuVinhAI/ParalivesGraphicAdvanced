using System;
using UnityEngine;

[Serializable]
public class AssetSavedGameNewspaperArticleData
{
	public ulong ArticleGUID;

	public float Score;

	public ulong CharacterGUID;

	public string CustomMessage;

	public float[] TimestampsClaimed;

	public string[] ArticleParameters;

	public Sprite Sprite;

	public int NumberOfTimeActionWasClaimed
	{
		get
		{
			if (TimestampsClaimed != null)
			{
				return TimestampsClaimed.Length;
			}
			return 0;
		}
	}
}
