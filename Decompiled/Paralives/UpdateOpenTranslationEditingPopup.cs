using Setting;
using TMPro;
using UnityEngine;

public class UpdateOpenTranslationEditingPopup : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		int playerIndex = player.PlayerIndex;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		if (hybridPlayer.IsUsingGamePad)
		{
			return;
		}
		bool flag = InputManager.ControlOrCommand && Input.GetKeyDown(KeyCode.T);
		bool flag2 = InputManager.ControlOrCommand && Input.GetKey(KeyCode.T);
		if (!flag && !flag2)
		{
			return;
		}
		TranslatedText[] array = Object.FindObjectsOfType<TranslatedText>(includeInactive: false);
		TranslatedText[] array2;
		if (flag)
		{
			array2 = array;
			foreach (TranslatedText translatedText in array2)
			{
				if (RectTransformUtility.RectangleContainsScreenPoint(translatedText.GetComponent<RectTransform>(), Input.mousePosition, hybridPlayer.UIManager.GetComponent<Canvas>().worldCamera))
				{
					TranslationManager.OpenEditTranslationPopup(playerIndex, translatedText.Key, delegate
					{
						translatedText.Refresh();
					});
					return;
				}
			}
		}
		if (flag)
		{
			UIListItemBase[] array3 = Object.FindObjectsOfType<UIListItemBase>(includeInactive: false);
			foreach (UIListItemBase uIListItemBase in array3)
			{
				if (RectTransformUtility.RectangleContainsScreenPoint(uIListItemBase.GetComponent<RectTransform>(), Input.mousePosition, hybridPlayer.UIManager.GetComponent<Canvas>().worldCamera))
				{
					uIListItemBase.OnCtrlTTranslate();
				}
			}
		}
		if (!flag2)
		{
			return;
		}
		FloatingText floatingText = Settings.Get<FloatingText>();
		UIFloatingText uIFloatingText = UI.Get<UIFloatingText>(playerIndex);
		Camera worldCamera = uIFloatingText.GetComponentInParent<Canvas>().worldCamera;
		uIFloatingText.HideAllItemsWithProfile(floatingText.ProfileTranslationOK);
		uIFloatingText.HideAllItemsWithProfile(floatingText.ProfileTranslationMissing);
		uIFloatingText.HideAllItemsWithProfile(floatingText.ProfileTranslationNoComponent);
		array2 = array;
		foreach (TranslatedText translatedText2 in array2)
		{
			uIFloatingText.ShowAtScreenPosition(TranslationManager.Has(translatedText2.Key) ? floatingText.ProfileTranslationOK : floatingText.ProfileTranslationMissing, translatedText2.Key, worldCamera.WorldToScreenPoint(translatedText2.transform.position));
		}
		TextMeshProUGUI[] array4 = Object.FindObjectsOfType<TextMeshProUGUI>(includeInactive: false);
		foreach (TextMeshProUGUI textMeshProUGUI in array4)
		{
			if (!(textMeshProUGUI.GetComponent<TranslatedText>() != null) && !(textMeshProUGUI.GetComponentInParent<UIFloatingText>() != null) && !(textMeshProUGUI.GetComponentInParent<TMP_InputField>() != null))
			{
				uIFloatingText.ShowAtScreenPosition(floatingText.ProfileTranslationNoComponent, "No TranslatedText component:\n" + textMeshProUGUI.gameObject.name, worldCamera.WorldToScreenPoint(textMeshProUGUI.transform.position));
			}
		}
	}
}
