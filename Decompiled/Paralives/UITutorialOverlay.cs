using UnityEngine;

public class UITutorialOverlay : MonoBehaviour
{
	public UIContainer Container;

	private void Update()
	{
		if (Container.IsVisible)
		{
			PlayerManager.Instance.Players[0].HasOverlayOpen = true;
		}
	}
}
