using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICollectibleItem : UIListItemBase
{
	public Image ThumbnailImageDiscovered;

	public Image ThumbnailImageNotDiscovered;

	public GameObject MuseumImage;

	public void InitElement(CollectibleElement collectibleElement)
	{
		bool flag = HouseholdManager.Instance.CurrentHousehold.Data.Collectibles.Contains(collectibleElement.GUID);
		ThumbnailImageDiscovered.gameObject.SetActive(flag);
		ThumbnailImageNotDiscovered.gameObject.SetActive(!flag);
		Sprite sprite = AssetManager.Instance.GetSprite(collectibleElement.Texture);
		ThumbnailImageDiscovered.sprite = sprite;
		ThumbnailImageNotDiscovered.sprite = sprite;
		MuseumImage.SetActive(value: false);
	}

	public void OnDiscoveredHovered()
	{
		Settings.Get<Audio>().CharacterCreator.AudioItemTagHover.Play();
	}
}
