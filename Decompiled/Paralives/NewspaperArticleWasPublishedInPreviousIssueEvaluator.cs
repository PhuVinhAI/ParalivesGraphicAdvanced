public class NewspaperArticleWasPublishedInPreviousIssueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		int num = -1;
		bool flag = false;
		foreach (AssetSavedGameNewspaperData newspaper in SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers)
		{
			foreach (AssetSavedGameNewspaperArticleData article in newspaper.Articles)
			{
				if (article.ArticleGUID == requirement.NewspaperArticle)
				{
					flag = true;
					num = NewspaperManager.Instance.GetLatestNewspaperIssue(newspaper.NewspaperGUID).IssueNumber + 1 - newspaper.IssueNumber;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (flag && requirement.NumberOfIssuesSinceLastPublished != -1)
		{
			return ComparaisonService.Compare(requirement.Rule, num, requirement.NumberOfIssuesSinceLastPublished);
		}
		if (flag && requirement.NumberOfIssuesSinceLastPublished == -1)
		{
			return true;
		}
		return false;
	}
}
