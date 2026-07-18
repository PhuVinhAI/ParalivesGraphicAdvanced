using TMPro;
using UnityEngine.UI;

public class UIItemInfo : UIContainer
{
	public TextMeshProUGUI ButtonLabel;

	public TextMeshProUGUI ItemNameLabel;

	public TextMeshProUGUI ItemPriceLabel;

	public Image ItemThumbnailImage;

	private ulong _currentItemCatalogueGUID;

	public void SetCurrentItem(ulong catalogueGUID)
	{
	}
}
