using Setting;

public class NewspaperArticleWasClaimedInPreviousIssueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		Newspapers newspapers = Settings.Get<Newspapers>();
		foreach (AssetSavedGameNewspaperData newspaper in SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers)
		{
			foreach (AssetSavedGameNewspaperArticleData article in newspaper.Articles)
			{
				int expirationDays = newspapers.GetArticleByGUID(article.ArticleGUID).GetExpirationDays();
				if ((expirationDays == 0 || !(ParaTime.TotalMinutes > newspaper.Timestamp + (float)(expirationDays * 1440))) && article.ArticleGUID == requirement.NewspaperArticle && article.NumberOfTimeActionWasClaimed > 0)
				{
					return true;
				}
			}
		}
		return false;
	}
}
