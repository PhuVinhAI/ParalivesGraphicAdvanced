using System.Collections.Generic;
using Paralives.UIAnimations;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIFloatingText : UIWindow
{
	[Header("References")]
	public UIFloatingTextItem UIFloatingTextItemModel;

	public AnimatedContent Background;

	public Image BackgroundImage;

	public Transform ItemParentNoBackground;

	public Transform ItemParentHasBackground;

	public CanvasGroup CanvasGroupIsInteractable;

	private List<UIFloatingTextItem> _items = new List<UIFloatingTextItem>();

	private int _lastNewItemID;

	public UIFloatingTextItem ShowAtWorldPosition(ulong profileID, string text, Vector3 worldPosition)
	{
		UIFloatingTextItem uIFloatingTextItem = ShowAtCenterOfScreen(profileID, text);
		uIFloatingTextItem.SetWorldPosition(worldPosition);
		return uIFloatingTextItem;
	}

	public UIFloatingTextItem ShowAtScreenPosition(ulong profileID, string text, Vector2 screenPosition)
	{
		UIFloatingTextItem uIFloatingTextItem = ShowAtCenterOfScreen(profileID, text);
		uIFloatingTextItem.SetScreenPosition(screenPosition);
		return uIFloatingTextItem;
	}

	public UIFloatingTextItem ShowAtCenterOfScreen(ulong profileID, string text)
	{
		return Show(profileID, text, Vector3.zero);
	}

	private UIFloatingTextItem Show(ulong profileID, string text, Vector3 position)
	{
		FloatingTextProfile profile = Settings.Get<FloatingText>().GetProfile(profileID);
		if (Settings.Get<FloatingText>().ProfileError == profileID)
		{
			Settings.Get<Audio>().General.AudioNotificationError.Play();
		}
		base.transform.SetAsLastSibling();
		base.IsVisible = true;
		UIFloatingTextItemModel.gameObject.SetActive(value: false);
		UIFloatingTextItem uIFloatingTextItem = null;
		foreach (UIFloatingTextItem item in _items)
		{
			if (!item.IsActive || (profile.ReuseExistingActiveText && item.Profile.GUID == profileID))
			{
				uIFloatingTextItem = item;
				uIFloatingTextItem.gameObject.SetActive(value: true);
				break;
			}
		}
		if (uIFloatingTextItem == null)
		{
			uIFloatingTextItem = Object.Instantiate(UIFloatingTextItemModel);
			uIFloatingTextItem.gameObject.SetActive(value: true);
			_items.Add(uIFloatingTextItem);
		}
		uIFloatingTextItem.ItemID = ++_lastNewItemID;
		uIFloatingTextItem.transform.SetParent(profile.HasBackground ? ItemParentHasBackground : ItemParentNoBackground, worldPositionStays: false);
		uIFloatingTextItem.Init(this, profile, text, position);
		return uIFloatingTextItem;
	}

	public UIFloatingTextItem GetItemByID(int itemID)
	{
		foreach (UIFloatingTextItem item in _items)
		{
			if (item.ItemID == itemID)
			{
				return item;
			}
		}
		return null;
	}

	public UIFloatingTextItem GetItemByProvidedID(int providedID)
	{
		foreach (UIFloatingTextItem item in _items)
		{
			if (item.ProvidedID == providedID)
			{
				return item;
			}
		}
		return null;
	}

	public void HideAllItemsWithProfile(ulong profileGUID)
	{
		foreach (UIFloatingTextItem item in _items)
		{
			if (item.Profile.GUID == profileGUID)
			{
				item.Hide();
			}
		}
	}

	public void HideAllItems()
	{
		foreach (UIFloatingTextItem item in _items)
		{
			item.Hide();
		}
	}

	public void HideItemByID(int itemInstanceID)
	{
		foreach (UIFloatingTextItem item in _items)
		{
			if (item.ItemID == itemInstanceID)
			{
				item.Hide();
			}
		}
	}

	private void Update()
	{
		bool flag = false;
		Color color = Color.white;
		bool flag2 = false;
		foreach (UIFloatingTextItem item in _items)
		{
			if (item.IsAnimating || item.IsVisible)
			{
				flag2 = true;
			}
			if (item.IsActive && item.Profile.HasBackground)
			{
				flag = true;
				color = item.Profile.BackgroundColor;
			}
		}
		Background.IsVisible = flag;
		if (flag)
		{
			BackgroundImage.color = color;
		}
		CanvasGroupIsInteractable.interactable = flag;
		CanvasGroupIsInteractable.blocksRaycasts = flag;
		base.IsVisible = flag2 || Background.IsAnimating;
	}
}
