using Setting;
using UnityEngine;

public class UICollectibles : MonoBehaviour
{
	public UIList ListCategories;

	public UIList ListCollectibleItems;

	public int SelectedCategoryIndex { get; set; } = -1;

	public void Refresh()
	{
		if (SelectedCategoryIndex == -1)
		{
			SelectedCategoryIndex = 0;
		}
		Collectibles collectibles = Settings.Get<Collectibles>();
		int num = 0;
		CollectibleCategory[] categories = collectibles.Categories;
		foreach (CollectibleCategory category in categories)
		{
			ListCategories.GetItemAtIndex<UICollectiblesCategoryItem>(num).InitCategory(this, category, num);
			num++;
		}
		ListCategories.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		CollectibleCategory collectibleCategory = collectibles.Categories[SelectedCategoryIndex];
		int index = 0;
		CollectibleElement[] allCollectibleElements = collectibles.AllCollectibleElements;
		foreach (CollectibleElement collectibleElement in allCollectibleElements)
		{
			if (collectibleElement.CollectibleCategory == collectibleCategory.GUID)
			{
				ListCollectibleItems.GetItemAtIndex<UICollectibleItem>(index++).InitElement(collectibleElement);
			}
		}
		ListCollectibleItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	public void OnClickClose()
	{
		base.gameObject.SetActive(value: false);
	}
}
