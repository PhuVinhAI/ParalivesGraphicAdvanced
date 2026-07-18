using Setting;
using UnityEngine;

public class UIThoughts : UIWindow
{
	[Header("References")]
	public UIEmotions2 UIEmotions2;

	public UINeeds UINeeds;

	public UIWants2 UIWants2;

	public RectTransform VerticalLayoutRectTransform;

	private void Update()
	{
		UIWants2.IsVisible = base.IsVisible;
		UIEmotions2.IsVisible = base.IsVisible;
		UINeeds.IsVisible = base.IsVisible;
	}

	public void ShowWantsResetBecauseOfSleep()
	{
		Vector3 vector = PlayerManager.Instance.HybridPlayer1.HybridCamera.UICamera.WorldToScreenPoint(UIWants2.Rect.position);
		UI.Get<UIFloatingText>().ShowAtScreenPosition(Settings.Get<FloatingText>().ProfileWhiteTextFloatingUp, TranslationManager.Get("UIWants_ResetSleep"), vector);
	}
}
