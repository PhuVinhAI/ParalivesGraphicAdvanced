using UnityEngine;

public class UICharacterGenome : UIWindow
{
	[Header("References")]
	public UIGenome UIGenome;

	private void Update()
	{
		_ = base.IsVisible;
	}

	public override void Back()
	{
		Hide();
	}
}
