using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class NewspaperManager
{
	private ulong _recipeOfTheWeekSkinGUID;

	private int _recipeOfTheWeekIndex = -1;

	private static readonly Lazy<NewspaperManager> lazy = new Lazy<NewspaperManager>(() => new NewspaperManager());

	public static NewspaperManager Instance => lazy.Value;

	private NewspaperManager()
	{
	}

	public int GetNumberOfUnreadNewspaper()
	{
		int num = 0;
		foreach (AssetSavedGameNewspaperData newspaper in SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers)
		{
			if (!newspaper.MarkedAsRead)
			{
				num++;
			}
		}
		return num;
	}

	public AssetSavedGameNewspaperData GetLatestNewspaperIssue(ulong newspaperGUID)
	{
		List<AssetSavedGameNewspaperData> newspapers = SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers;
		for (int num = newspapers.Count - 1; num >= 0; num--)
		{
			AssetSavedGameNewspaperData assetSavedGameNewspaperData = newspapers[num];
			if (assetSavedGameNewspaperData.NewspaperGUID == newspaperGUID)
			{
				return assetSavedGameNewspaperData;
			}
		}
		return null;
	}

	public AssetSavedGameNewspaperData GetLatestNewspaperIssue()
	{
		List<AssetSavedGameNewspaperData> newspapers = SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers;
		if (newspapers == null || newspapers.Count == 0)
		{
			return null;
		}
		return newspapers[newspapers.Count - 1];
	}

	public AssetSavedGameNewspaperData GetLatestUnreadNewspaperIssue()
	{
		List<AssetSavedGameNewspaperData> newspapers = SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers;
		for (int num = newspapers.Count - 1; num >= 0; num--)
		{
			AssetSavedGameNewspaperData assetSavedGameNewspaperData = newspapers[num];
			if (!assetSavedGameNewspaperData.MarkedAsRead)
			{
				return assetSavedGameNewspaperData;
			}
		}
		return null;
	}

	public float GetLastTimeAnArticleWasPublished(ulong articleGUID)
	{
		foreach (AssetSavedGameNewspaperData newspaper in SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers)
		{
			foreach (AssetSavedGameNewspaperArticleData article in newspaper.Articles)
			{
				if (article.ArticleGUID == articleGUID)
				{
					return newspaper.Timestamp;
				}
			}
		}
		return 0f;
	}

	public void GenerateIfDue(ulong newspaper)
	{
		if (IsDueToGenerate(newspaper))
		{
			Generate(newspaper);
		}
	}

	public bool IsDueToGenerate(ulong newspaperGUID)
	{
		Newspaper newspaperByGUID = Settings.Get<Newspapers>().GetNewspaperByGUID(newspaperGUID);
		if (ParaTime.MinutesOfDay < newspaperByGUID.PublishingTime)
		{
			return false;
		}
		bool flag = newspaperByGUID.PublishingFrequency == NewspaperPublishingFrequency.Daily;
		if (newspaperByGUID.PublishingFrequency == NewspaperPublishingFrequency.SpecificDaysOfTheWeek)
		{
			IntAndGuid[] daysOfTheWeek = newspaperByGUID.DaysOfTheWeek;
			for (int i = 0; i < daysOfTheWeek.Length; i++)
			{
				if ((int)daysOfTheWeek[i] == ParaTime.DayOfWeek)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		bool flag2 = false;
		List<AssetSavedGameNewspaperData> newspapers = SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers;
		for (int num = newspapers.Count - 1; num >= 0; num--)
		{
			AssetSavedGameNewspaperData assetSavedGameNewspaperData = newspapers[num];
			if (assetSavedGameNewspaperData.NewspaperGUID == newspaperGUID && ParaTime.GetTotalDayIndex(assetSavedGameNewspaperData.Timestamp) == ParaTime.GetTotalDayIndex(ParaTime.TotalMinutes))
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			return false;
		}
		return true;
	}

	public void Generate(ulong newspaperGUID)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			Debug.Log("Cannot generate newspaper when not in a game.");
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
		if (!HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold || hybridPlayer.Player.IsInIntro)
		{
			return;
		}
		Newspapers newspaperSettings = Settings.Get<Newspapers>();
		Newspaper newspaperByGUID = newspaperSettings.GetNewspaperByGUID(newspaperGUID);
		if (!newspaperSettings.EnableNewspapers || !newspaperByGUID.EnableGenerationOfNewIssues)
		{
			Debug.Log("Newspaper has been disabled in the control panel.");
			return;
		}
		AssetSavedGameNewspaperData latestNewspaperIssue = GetLatestNewspaperIssue(newspaperGUID);
		int issueNumber = ((latestNewspaperIssue == null) ? 1 : (latestNewspaperIssue.IssueNumber + 1));
		AssetSavedGameNewspaperData assetSavedGameNewspaperData = new AssetSavedGameNewspaperData
		{
			NewspaperGUID = newspaperGUID,
			Timestamp = ParaTime.TotalMinutes,
			IssueNumber = issueNumber
		};
		List<AssetSavedGameNewspaperArticleData> list = new List<AssetSavedGameNewspaperArticleData>();
		List<AssetSavedGameNewspaperArticleData> list2 = new List<AssetSavedGameNewspaperArticleData>();
		List<AssetSavedGameNewspaperArticleData> list3 = new List<AssetSavedGameNewspaperArticleData>();
		Article[] allArticles = newspaperSettings.AllArticles;
		foreach (Article article in allArticles)
		{
			if (article.Newspaper != newspaperByGUID.GUID)
			{
				continue;
			}
			List<ContextData> list4 = new List<ContextData>();
			switch (article.LoopRequirements)
			{
			case NewspaperLoopContextRequirements.GenerateOneArticle:
				list4.Add(new ContextData
				{
					NewspaperArticleGUID = article.GUID,
					HouseholdGUID = HouseholdManager.Instance.CurrentHouseholdGUID
				});
				break;
			case NewspaperLoopContextRequirements.GenerateOneArticlePerCharacter:
				foreach (AssetCharacter character in CharacterManager.Instance.Characters)
				{
					if (!character.IsDummy && !character.DoNotLoadVisual)
					{
						list4.Add(new ContextData
						{
							NewspaperArticleGUID = article.GUID,
							CharacterGUID = character.GUID
						});
					}
				}
				break;
			case NewspaperLoopContextRequirements.GenerateOneArticlePerHousehold:
				foreach (AssetHousehold allHousehold in HouseholdManager.Instance.AllHouseholds)
				{
					list4.Add(new ContextData
					{
						NewspaperArticleGUID = article.GUID,
						HouseholdGUID = allHousehold.GUID
					});
				}
				break;
			}
			foreach (ContextData item2 in list4)
			{
				if (!ContextEvaluationManager.Instance.Evaluate(article.Requirements, item2))
				{
					continue;
				}
				float lastTimeAnArticleWasPublished = GetLastTimeAnArticleWasPublished(article.GUID);
				if (lastTimeAnArticleWasPublished != 0f && (ParaTime.TotalMinutes - lastTimeAnArticleWasPublished) / 1440f < (float)newspaperSettings.CooldownDaysForReceivingSameArticle)
				{
					continue;
				}
				NewspaperArticleRarity newspaperArticleRarityByGUID = newspaperSettings.GetNewspaperArticleRarityByGUID(article.Rarity);
				if (newspaperArticleRarityByGUID == null)
				{
					continue;
				}
				Sprite sprite = null;
				switch (article.ImageType)
				{
				case NewspaperArticleImage.Texture:
					sprite = AssetManager.Instance.GetSprite(article.Image);
					break;
				case NewspaperArticleImage.CharacterThumbnail:
				{
					AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item2.CharacterGUID);
					if (characterByGUID != null)
					{
						sprite = characterByGUID.ThumbnailSprite;
					}
					break;
				}
				case NewspaperArticleImage.RecipeThumbnail:
				{
					Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(GetRecipeOfTheWeekSkinGUID());
					sprite = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetSkinThumbnailPath(skinByGUID.GUID));
					break;
				}
				}
				AssetSavedGameNewspaperArticleData item = new AssetSavedGameNewspaperArticleData
				{
					ArticleGUID = article.GUID,
					ArticleParameters = GetTranslationParametersOfArticle(article.GUID, item2),
					Sprite = sprite
				};
				if (newspaperArticleRarityByGUID.IsForced)
				{
					list.Add(item);
					continue;
				}
				if (newspaperArticleRarityByGUID.IsFallbackIfNoOtherArticles)
				{
					list3.Add(item);
					continue;
				}
				for (int j = 0; j < newspaperArticleRarityByGUID.Weight; j++)
				{
					list2.Add(item);
				}
			}
		}
		foreach (AssetSavedGameNewspaperArticleData item3 in list)
		{
			assetSavedGameNewspaperData.Articles.Add(item3);
		}
		if (list2.Count > 0 && list.Count < newspaperSettings.MaxNumberOfForcedArticlesPerDay)
		{
			int index = UnityEngine.Random.Range(0, list2.Count);
			assetSavedGameNewspaperData.Articles.Add(list2[index]);
		}
		if (list2.Count == 0 && list.Count == 0)
		{
			foreach (AssetSavedGameNewspaperArticleData item4 in list3)
			{
				assetSavedGameNewspaperData.Articles.Add(item4);
			}
		}
		assetSavedGameNewspaperData.Articles = assetSavedGameNewspaperData.Articles.OrderByDescending((AssetSavedGameNewspaperArticleData assetSavedGameNewspaperArticleData) => newspaperSettings.GetArticleByGUID(assetSavedGameNewspaperArticleData.ArticleGUID).DisplayDimensions).ToList();
		SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers.Add(assetSavedGameNewspaperData);
		SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
	}

	public ulong GetRecipeOfTheWeekSkinGUID()
	{
		int totalWeekIndex = ParaTime.GetTotalWeekIndex(ParaTime.TotalMinutes);
		if (totalWeekIndex == _recipeOfTheWeekIndex)
		{
			return _recipeOfTheWeekSkinGUID;
		}
		Skins skins = Settings.Get<Skins>();
		Newspapers newspapers = Settings.Get<Newspapers>();
		ulong result = (_recipeOfTheWeekSkinGUID = skins.GetRandomSkinByType(newspapers.SkinTypeForRecipeOfTheWeek));
		_recipeOfTheWeekIndex = totalWeekIndex;
		return result;
	}

	public string[] GetTranslationParametersOfArticle(ulong articleGUID, ContextData data)
	{
		Article articleByGUID = Settings.Get<Newspapers>().GetArticleByGUID(articleGUID);
		if (articleByGUID == null || articleByGUID.CustomTranslationParameters == null || articleByGUID.CustomTranslationParameters.Length == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		EnumAndGuid<NewspaperLocalizationProperty>[] customTranslationParameters = articleByGUID.CustomTranslationParameters;
		for (int i = 0; i < customTranslationParameters.Length; i++)
		{
			switch (customTranslationParameters[i].Value)
			{
			case NewspaperLocalizationProperty.CharacterName:
			{
				AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
				if (character != null)
				{
					list.Add(character.Data.FullName);
				}
				else
				{
					list.Add("Unknown character");
				}
				break;
			}
			case NewspaperLocalizationProperty.HouseholdName:
				if (AssetManager.Instance.GetAsset(data.HouseholdGUID) is AssetHousehold assetHousehold)
				{
					list.Add(assetHousehold.Data.GetHouseholdName());
				}
				else
				{
					list.Add("Unknown household");
				}
				break;
			case NewspaperLocalizationProperty.RecipeOfTheWeek:
			{
				ulong recipeOfTheWeekSkinGUID = GetRecipeOfTheWeekSkinGUID();
				Skins skins = Settings.Get<Skins>();
				string text = "";
				Skin skinByGUID = skins.GetSkinByGUID(recipeOfTheWeekSkinGUID);
				if (skinByGUID != null)
				{
					SkinProperty property = skinByGUID.GetProperty(skins.SkinSelectionUITitlePropertyTag);
					if (property != null)
					{
						text = property.StringValue;
					}
				}
				list.Add(TranslationManager.Get("Skin_" + text));
				break;
			}
			}
		}
		return list.ToArray();
	}
}
