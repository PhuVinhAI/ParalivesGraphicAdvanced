using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIVariantItemSelection : UIWindow
{
	public UIList VariantList;

	public RectTransformPlacement Placement;

	public RectTransform PanelToRebuildLayout;

	public GridLayoutGroup GridLayout;

	public int MaxNumberOfElementsInARow;

	public void ShowSizeVariants(UIBuildModeCatalog uiParent, CatalogueItem itemData, Vector3[] sizeVariants, RectTransform buttonPosition)
	{
		int index = 0;
		bool displayItemNamesInCatalogue = Settings.Get<BuildModeCatalogTags>().DisplayItemNamesInCatalogue;
		for (int i = 0; i < sizeVariants.Length; i++)
		{
			VariantList.GetOrReplaceItemAtIndex<UIBuildModeItem>(index++).InitItem(uiParent, itemData, displayItemNamesInCatalogue, isVariant: true, i, isItemVariant: false, 0uL, 0uL);
		}
		VariantList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		ResizePanel(sizeVariants.Length);
		LayoutRebuilder.ForceRebuildLayoutImmediate(PanelToRebuildLayout);
		Placement.Place(buttonPosition);
		Show();
	}

	public void ShowItemVariants(UIBuildModeCatalog uiParent, ItemVariant[] itemVariants, RectTransform buttonPosition)
	{
		int index = 0;
		bool displayItemNamesInCatalogue = Settings.Get<BuildModeCatalogTags>().DisplayItemNamesInCatalogue;
		for (int i = 0; i < itemVariants.Length; i++)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemVariants[i].ItemVariantGUID);
			ulong variantSurfaceGUID = (itemVariants[i].UseSurfaceThumbnailTexture ? itemVariants[i].VariantSurface : 0);
			VariantList.GetOrReplaceItemAtIndex<UIBuildModeItem>(index++).InitItem(uiParent, itemByGUID, displayItemNamesInCatalogue, isVariant: true, i, isItemVariant: true, variantSurfaceGUID, 0uL);
		}
		VariantList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		ResizePanel(itemVariants.Length);
		LayoutRebuilder.ForceRebuildLayoutImmediate(PanelToRebuildLayout);
		Placement.Place(buttonPosition);
		Show();
	}

	public void ResizePanel(int numberOfItems)
	{
		int num = ((numberOfItems < MaxNumberOfElementsInARow) ? numberOfItems : MaxNumberOfElementsInARow);
		int num2 = Mathf.CeilToInt((float)numberOfItems / 4f);
		float x = (float)(GridLayout.padding.left + GridLayout.padding.right) + (float)num * GridLayout.cellSize.x + (float)(num - 1) * GridLayout.spacing.x;
		float y = (float)(GridLayout.padding.top + GridLayout.padding.bottom) + (float)num2 * GridLayout.cellSize.y + (float)(num2 - 1) * GridLayout.spacing.y;
		GridLayout.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(x, y);
	}

	public override void Back()
	{
		Hide();
	}

	protected override void OnHide()
	{
		Settings.Get<Audio>().General.AudioCatalogueSecondaryClose.Play();
		for (int i = 0; i < VariantList.CurrentItems.Count; i++)
		{
			VariantList.GetOrReplaceItemAtIndex<UIBuildModeItem>(i).ClearThumbnail();
		}
	}
}
