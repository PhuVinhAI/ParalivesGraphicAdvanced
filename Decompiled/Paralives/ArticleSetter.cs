using Setting;

public class ArticleSetter : SetterAdHoc
{
	public ArticleSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public NewspaperLocalizationPropertySetter CustomTranslationParameters_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CustomTranslationParameters", typeof(EnumAndGuid<NewspaperLocalizationProperty>[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CustomTranslationParameters", typeof(EnumAndGuid<NewspaperLocalizationProperty>), index, guid));
		return new NewspaperLocalizationPropertySetter
		{
			Setter = Setter
		};
	}

	public void CustomTranslationParameters_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CustomTranslationParameters", typeof(EnumAndGuid<NewspaperLocalizationProperty>[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void CustomTranslationParameters_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CustomTranslationParameters", typeof(EnumAndGuid<NewspaperLocalizationProperty>[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetImageType(NewspaperArticleImage imageType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ImageType", typeof(NewspaperArticleImage), -1, 0uL));
		Setter.SetFieldValue(imageType);
	}

	public void SetImage(ulong image)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Image", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(image);
	}

	public void SetNewspaper(ulong newspaper)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Newspaper", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(newspaper);
	}

	public ContextRequirementSetter Requirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void Requirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Requirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Requirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetLoopRequirements(NewspaperLoopContextRequirements loopRequirements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LoopRequirements", typeof(NewspaperLoopContextRequirements), -1, 0uL));
		Setter.SetFieldValue(loopRequirements);
	}

	public void SetDisplayDimensions(NewspaperArticleDisplayDimensions displayDimensions)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayDimensions", typeof(NewspaperArticleDisplayDimensions), -1, 0uL));
		Setter.SetFieldValue(displayDimensions);
	}

	public void SetRarity(ulong rarity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Rarity", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(rarity);
	}

	public void SetHasActionButton(bool hasActionButton)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasActionButton", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasActionButton);
	}

	public void SetOverrideClaimButtonText(bool overrideClaimButtonText)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideClaimButtonText", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideClaimButtonText);
	}

	public void SetArticleButtonText(string articleButtonText)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ArticleButtonText", typeof(string), -1, 0uL));
		Setter.SetFieldValue(articleButtonText);
	}

	public OutcomeSetter OnClickOutcomes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnClickOutcomes", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnClickOutcomes", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void OnClickOutcomes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnClickOutcomes", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OnClickOutcomes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnClickOutcomes", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetApplyOnCharactersThatMeetRequirements(bool applyOnCharactersThatMeetRequirements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplyOnCharactersThatMeetRequirements", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(applyOnCharactersThatMeetRequirements);
	}

	public ContextRequirementSetter ApplyOutcomeToCharacterWithRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplyOutcomeToCharacterWithRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplyOutcomeToCharacterWithRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void ApplyOutcomeToCharacterWithRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplyOutcomeToCharacterWithRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ApplyOutcomeToCharacterWithRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplyOutcomeToCharacterWithRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public ContextRequirementSetter ExpirationRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExpirationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExpirationRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void ExpirationRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExpirationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ExpirationRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExpirationRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCanOnlyClaimOnce(bool canOnlyClaimOnce)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanOnlyClaimOnce", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canOnlyClaimOnce);
	}

	public void SetOverrideExpiration(bool overrideExpiration)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideExpiration", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideExpiration);
	}

	public void SetOverrideExpirationDays(int overrideExpirationDays)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideExpirationDays", typeof(int), -1, 0uL));
		Setter.SetFieldValue(overrideExpirationDays);
	}
}
