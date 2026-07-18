using Setting;
using UnityEngine;

public class RefreshItemStateProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacterDataInteraction interaction = data.Interaction;
		ulong num = interaction.SkinGUID;
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(num);
		if (skinByGUID == null)
		{
			return _errorResult;
		}
		SkinProperty property = skinByGUID.GetProperty(outcome.CatalogueItemSkinnedByTag);
		if (property == null)
		{
			return _errorResult;
		}
		if (!outcome.CatalogueItemSkinnedByTagHasSteps)
		{
			return _errorResult;
		}
		ulong catalogueItemSkinnedByTagStepState = outcome.CatalogueItemSkinnedByTagStepState;
		ulong catalogueItemFurtherSkinnedByTagStepState = outcome.CatalogueItemFurtherSkinnedByTagStepState;
		int num2 = 0;
		int num3 = 0;
		foreach (var copiedItemState in interaction.CopiedItemStates)
		{
			if (copiedItemState.Item1 == catalogueItemSkinnedByTagStepState)
			{
				num2 = Mathf.RoundToInt(copiedItemState.Item2);
			}
			if (copiedItemState.Item1 == catalogueItemFurtherSkinnedByTagStepState)
			{
				num3 = Mathf.RoundToInt(copiedItemState.Item2);
			}
		}
		if (property.SkinnedSteps != null && property.SkinnedSteps.Length > num2)
		{
			SkinProperty skinProperty = property.SkinnedSteps[num2];
			if (outcome.CatalogueItemFurtherSkinned)
			{
				num = ((outcome.CatalogueItemFurtherSkinnedByTagStepState == 0L || skinProperty.SkinReferences == null || skinProperty.SkinReferences.Length <= num3) ? skinProperty.SkinReference : ((ulong)skinProperty.SkinReferences[num3]));
			}
		}
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		itemRoot.SetupSkin(num);
		return _normalResult;
	}
}
