using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIGenericImageSelection : UIWindow, IPointerClickHandler, IEventSystemHandler
{
	public delegate void UserSelectedImage(UIGenericImageSelectionItemData itemData);

	public delegate void UserImportedImage(string path);

	public delegate void UserHoveredImage(UIGenericImageSelectionItemData itemData);

	public delegate void UserUnhoveredImage();

	[Header("References")]
	public RectTransform Container;

	public UIList ImageList;

	public UIElementHovered PanelToCheckForFocus;

	public GameObject AddButton;

	public RectTransformPlacement Placement;

	public RectTransform PanelPositionWhenNotPlacedLikeATooltip;

	public TranslatedText HeaderText;

	private bool _hideOnSelect;

	private ulong _hideSound;

	public event UserSelectedImage ActionUserSelectedImage;

	public event UserImportedImage ActionUserImportedImage;

	public event UserHoveredImage ActionUserHoveredImage;

	public event UserUnhoveredImage ActionUserUnhoveredImage;

	public void Show(string titleKey, UIGenericImageSelectionItemData[] items, RectTransform buttonPosition, UserSelectedImage userSelectedImageCallback, bool hideOnSelect = true, int selectedImageIndex = -1, bool useAutoRectTransformPlacement = true, ulong onHideSound = 0uL, ulong onOpenSound = 0uL, UserHoveredImage userHoveredImageCallback = null, UserUnhoveredImage userUnhoveredImageCallback = null)
	{
		HeaderText.Key = titleKey;
		_hideOnSelect = hideOnSelect;
		this.ActionUserSelectedImage = userSelectedImageCallback;
		this.ActionUserHoveredImage = userHoveredImageCallback;
		this.ActionUserUnhoveredImage = userUnhoveredImageCallback;
		AddButton.SetActive(value: false);
		ImageList.DeactivateAndPoolAllItems();
		for (int i = 0; i < items.Length; i++)
		{
			UIGenericImageSelectionItem uIGenericImageSelectionItem = ImageList.CreateItem<UIGenericImageSelectionItem>();
			uIGenericImageSelectionItem.Init(this, items[i]);
			if (i == selectedImageIndex)
			{
				StartCoroutine(SetImageOn(uIGenericImageSelectionItem));
			}
		}
		if (useAutoRectTransformPlacement)
		{
			int num = Mathf.Min(5, Mathf.CeilToInt(items.Length / 3) + 1);
			Container.sizeDelta = new Vector2(Container.sizeDelta.x, 100f + 165f * (float)num);
			RectTransform container = Container;
			RectTransform container2 = Container;
			Vector2 vector = (Container.pivot = Vector2.one * 0.5f);
			Vector2 anchorMin = (container2.anchorMax = vector);
			container.anchorMin = anchorMin;
			Placement.Place(buttonPosition, 0f, 0f, 15f, placeVertically: true);
		}
		else
		{
			Container.pivot = PanelPositionWhenNotPlacedLikeATooltip.pivot;
			Container.anchorMin = PanelPositionWhenNotPlacedLikeATooltip.anchorMin;
			Container.anchorMax = PanelPositionWhenNotPlacedLikeATooltip.anchorMax;
			Container.anchoredPosition = PanelPositionWhenNotPlacedLikeATooltip.anchoredPosition;
			Container.sizeDelta = PanelPositionWhenNotPlacedLikeATooltip.sizeDelta;
		}
		onOpenSound.Play();
		_hideSound = onHideSound;
		Show();
	}

	private IEnumerator SetImageOn(UIGenericImageSelectionItem item)
	{
		yield return new WaitForEndOfFrame();
		item.SetIsOnNoCallback(value: true);
	}

	public void AllowAddImage(UserImportedImage importedImageCallback)
	{
		this.ActionUserImportedImage = importedImageCallback;
		AddButton.SetActive(value: true);
		AddButton.transform.SetAsLastSibling();
	}

	public void ClearSelections()
	{
		foreach (UIGenericImageSelectionItem currentItem in ImageList.CurrentItems)
		{
			currentItem.IsOn = false;
		}
	}

	public void OnAddButtonClicked()
	{
		UI.Get<UIFileSelection>(base.PlayerOwnerIndex).Show(OnValidatePictureToImport);
	}

	private void OnValidatePictureToImport(string path)
	{
		this.ActionUserImportedImage(path);
		ClearSelections();
	}

	public void OnItemSelected(UIGenericImageSelectionItemData itemData)
	{
		this.ActionUserSelectedImage(itemData);
		if (_hideOnSelect)
		{
			ClearSelections();
			Hide();
		}
	}

	public UIGenericImageSelectionItem GetItemByData(UIGenericImageSelectionItemData itemData)
	{
		for (int i = 0; i < ImageList.CurrentItems.Count; i++)
		{
			UIGenericImageSelectionItem uIGenericImageSelectionItem = ImageList.CurrentItems[i] as UIGenericImageSelectionItem;
			if (uIGenericImageSelectionItem.ItemData == itemData)
			{
				return uIGenericImageSelectionItem;
			}
		}
		return null;
	}

	public int GetIndexIsOn()
	{
		for (int i = 0; i < ImageList.CurrentItems.Count; i++)
		{
			if ((ImageList.CurrentItems[i] as UIGenericImageSelectionItem).IsOn)
			{
				return i;
			}
		}
		return -1;
	}

	public void OnItemHovered(UIGenericImageSelectionItemData itemData)
	{
		this.ActionUserHoveredImage?.Invoke(itemData);
	}

	public void OnItemUnhovered()
	{
		this.ActionUserUnhoveredImage?.Invoke();
	}

	public override void Hide()
	{
		_hideSound.Play();
		base.Hide();
	}

	public override void Back()
	{
		this.ActionUserSelectedImage = null;
		ClearSelections();
		Hide();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!PanelToCheckForFocus.IsHovered)
		{
			Hide();
		}
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData, list);
		if (list.Count > 1)
		{
			ExecuteEvents.Execute(list[1].gameObject, eventData, ExecuteEvents.pointerClickHandler);
		}
	}

	public void SelectImageWithSpecificGUID(ulong GUID)
	{
		foreach (UIListItemBase currentItem in ImageList.CurrentItems)
		{
			currentItem.SetIsOnNoCallback(((UIGenericImageSelectionItem)currentItem).ItemData.GUID == GUID);
		}
	}

	protected override void OnHide()
	{
		_hideSound = 0uL;
	}
}
