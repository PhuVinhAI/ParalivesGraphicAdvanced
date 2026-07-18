using UnityEngine;

public class DisableInIntro : MonoBehaviour
{
	private void LateUpdate()
	{
		if (PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
