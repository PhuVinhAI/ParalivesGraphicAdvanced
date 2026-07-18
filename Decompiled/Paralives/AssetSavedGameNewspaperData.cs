using System;
using System.Collections.Generic;

[Serializable]
public class AssetSavedGameNewspaperData
{
	public ulong NewspaperGUID;

	public float Timestamp;

	public int IssueNumber;

	public bool MarkedAsRead;

	public List<AssetSavedGameNewspaperArticleData> Articles = new List<AssetSavedGameNewspaperArticleData>();
}
