using UnityEngine;

public class CameraPanPoint : MonoBehaviour
{
	public float Duration;

	public float CameraHang;

	[Header("UI")]
	public UIContainer UI;

	public float UIDuration;

	[Multiline]
	public string TextToInject;

	public string LabelNameForTextToInject;
}
