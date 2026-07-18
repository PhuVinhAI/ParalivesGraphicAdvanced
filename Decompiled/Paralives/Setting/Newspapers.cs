using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Newspapers : SettingBase
{
	public bool EnableNewspapers;

	public Newspaper[] AllNewspapers;

	public Article[] AllArticles;

	public NewspaperArticleRarity[] AllNewspaperRarities;

	[Header("Dimensions")]
	public float TextSizeStandard;

	public float TextSizeBig;

	public float HeightFakeTextStandard;

	public float HeightFakeTextBig;

	[Header("Extra Settings")]
	public int MaxNumberOfForcedArticlesPerDay = 2;

	public int CooldownDaysForReceivingSameArticle = 10;

	public int ExpirationDaysForClaimButtons = 3;

	[Header("Special article setting")]
	[SettingItemReference(typeof(Skins), "SkinTypes", true)]
	public ulong SkinTypeForRecipeOfTheWeek;

	public override void Start()
	{
		SetCallbacks();
	}

	public override void UpdateWhenDirty()
	{
		SetCallbacks();
	}

	private void SetCallbacks()
	{
		Newspaper[] allNewspapers = AllNewspapers;
		foreach (Newspaper newspaper in allNewspapers)
		{
			newspaper.ActionGenerateNewspaperIssue = delegate
			{
				NewspaperManager.Instance.Generate(newspaper.GUID);
			};
		}
	}

	public Newspaper GetNewspaperByGUID(ulong guid)
	{
		Newspaper[] allNewspapers = AllNewspapers;
		foreach (Newspaper newspaper in allNewspapers)
		{
			if (newspaper.GUID == guid)
			{
				return newspaper;
			}
		}
		return null;
	}

	public Article GetArticleByGUID(ulong guid)
	{
		Article[] allArticles = AllArticles;
		foreach (Article article in allArticles)
		{
			if (article.GUID == guid)
			{
				return article;
			}
		}
		return null;
	}

	public NewspaperArticleRarity GetNewspaperArticleRarityByGUID(ulong guid)
	{
		NewspaperArticleRarity[] allNewspaperRarities = AllNewspaperRarities;
		foreach (NewspaperArticleRarity newspaperArticleRarity in allNewspaperRarities)
		{
			if (newspaperArticleRarity.GUID == guid)
			{
				return newspaperArticleRarity;
			}
		}
		return null;
	}
}
