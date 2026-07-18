using System.Collections.Generic;
using Setting;

public class NewspapersSetter : SetterBase
{
	public NewspapersSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Newspapers>();
		Type = typeof(Newspapers);
	}

	public void SetEnableNewspapers(bool enableNewspapers)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableNewspapers", typeof(bool), -1, 0uL));
		SetFieldValue(enableNewspapers);
	}

	public NewspaperSetter AllNewspapers_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNewspapers", typeof(Newspaper[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNewspapers", typeof(Newspaper), index, guid));
		return new NewspaperSetter
		{
			Setter = this
		};
	}

	public void AllNewspapers_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNewspapers", typeof(Newspaper[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllNewspapers_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNewspapers", typeof(Newspaper[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ArticleSetter AllArticles_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllArticles", typeof(Article[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllArticles", typeof(Article), index, guid));
		return new ArticleSetter
		{
			Setter = this
		};
	}

	public void AllArticles_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllArticles", typeof(Article[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllArticles_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllArticles", typeof(Article[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public NewspaperArticleRaritySetter AllNewspaperRarities_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNewspaperRarities", typeof(NewspaperArticleRarity[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNewspaperRarities", typeof(NewspaperArticleRarity), index, guid));
		return new NewspaperArticleRaritySetter
		{
			Setter = this
		};
	}

	public void AllNewspaperRarities_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNewspaperRarities", typeof(NewspaperArticleRarity[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllNewspaperRarities_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllNewspaperRarities", typeof(NewspaperArticleRarity[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetTextSizeStandard(float textSizeStandard)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TextSizeStandard", typeof(float), -1, 0uL));
		SetFieldValue(textSizeStandard);
	}

	public void SetTextSizeBig(float textSizeBig)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TextSizeBig", typeof(float), -1, 0uL));
		SetFieldValue(textSizeBig);
	}

	public void SetHeightFakeTextStandard(float heightFakeTextStandard)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("HeightFakeTextStandard", typeof(float), -1, 0uL));
		SetFieldValue(heightFakeTextStandard);
	}

	public void SetHeightFakeTextBig(float heightFakeTextBig)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("HeightFakeTextBig", typeof(float), -1, 0uL));
		SetFieldValue(heightFakeTextBig);
	}

	public void SetMaxNumberOfForcedArticlesPerDay(int maxNumberOfForcedArticlesPerDay)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaxNumberOfForcedArticlesPerDay", typeof(int), -1, 0uL));
		SetFieldValue(maxNumberOfForcedArticlesPerDay);
	}

	public void SetCooldownDaysForReceivingSameArticle(int cooldownDaysForReceivingSameArticle)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CooldownDaysForReceivingSameArticle", typeof(int), -1, 0uL));
		SetFieldValue(cooldownDaysForReceivingSameArticle);
	}

	public void SetExpirationDaysForClaimButtons(int expirationDaysForClaimButtons)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExpirationDaysForClaimButtons", typeof(int), -1, 0uL));
		SetFieldValue(expirationDaysForClaimButtons);
	}

	public void SetSkinTypeForRecipeOfTheWeek(ulong skinTypeForRecipeOfTheWeek)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SkinTypeForRecipeOfTheWeek", typeof(ulong), -1, 0uL));
		SetFieldValue(skinTypeForRecipeOfTheWeek);
	}

	public NewspapersSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
