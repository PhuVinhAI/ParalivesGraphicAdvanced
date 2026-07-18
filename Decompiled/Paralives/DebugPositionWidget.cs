using UnityEngine;

public class DebugPositionWidget : MonoBehaviour
{
	public bool ShowWidget;

	public void SetPosition(Vector3 value)
	{
		if (!ShowWidget)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		base.gameObject.SetActive(value: true);
		base.transform.position = value;
	}

	public void Hide()
	{
		base.gameObject.SetActive(value: false);
	}
}
