using System.Collections.Generic;
using UnityEngine;

public class UIGenericCategories : MonoBehaviour
{
	[Header("References")]
	public CategoryList[] CategoryLists;

	[Header("Resize")]
	public bool HasBiggerVariant;

	public float DefaultSizeY;

	public float DefaultItemScale;

	public float DefaultHorizontalLayoutSpacing;

	public float BiggerSizeY;

	public float BiggerItemScale;

	public float BiggerHorizontalLayoutSpacing;

	private float _defaultHeight;

	public void FillList(int level, List<UIGenericCategoriesData> data, bool showWithBiggerSize = false)
	{
		CategoryList categoryList = CategoryLists[level];
		if (CategoryLists.Length <= level)
		{
			return;
		}
		if (HasBiggerVariant && categoryList.RectTransformToResizeWhenBiggerSize != null)
		{
			categoryList.RectTransformToResizeWhenBiggerSize.sizeDelta = new Vector2(categoryList.RectTransformToResizeWhenBiggerSize.sizeDelta.x, showWithBiggerSize ? BiggerSizeY : DefaultSizeY);
			categoryList.HorizontalLayoutGroup.spacing = (showWithBiggerSize ? BiggerHorizontalLayoutSpacing : DefaultHorizontalLayoutSpacing);
		}
		int num = 0;
		if (data != null)
		{
			foreach (UIGenericCategoriesData datum in data)
			{
				UIGenericCategoriesButton itemAtIndex = categoryList.UIList.GetItemAtIndex<UIGenericCategoriesButton>(num);
				itemAtIndex.Init(datum);
				if (HasBiggerVariant)
				{
					itemAtIndex.transform.localScale = Vector3.one * (showWithBiggerSize ? BiggerItemScale : DefaultItemScale);
				}
				num++;
			}
		}
		categoryList.UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		categoryList.GameObjectToShow.SetActive(data != null && data.Count > 0);
	}

	public void CleanupChildLists(int level, int max)
	{
		for (int i = level; i < max; i++)
		{
			FillList(i, null);
		}
	}
}
