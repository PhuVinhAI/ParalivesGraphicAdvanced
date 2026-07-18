using Setting;

public class GenerateNewspaper : ParaSystemBase
{
	public override void Update()
	{
		Newspapers newspapers = Settings.Get<Newspapers>();
		if (!newspapers.EnableNewspapers)
		{
			return;
		}
		Newspaper[] allNewspapers = newspapers.AllNewspapers;
		foreach (Newspaper newspaper in allNewspapers)
		{
			if (newspaper.EnableGenerationOfNewIssues)
			{
				NewspaperManager.Instance.GenerateIfDue(newspaper.GUID);
			}
		}
	}
}
