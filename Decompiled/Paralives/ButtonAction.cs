using UnityEngine;
using UnityEngine.UI;

public class ButtonAction : MonoBehaviour
{
	private Button _button;

	private ParaButton _paraButton;

	private void Awake()
	{
		if (_button == null)
		{
			_button = GetComponent<Button>();
		}
		if (_paraButton == null)
		{
			_paraButton = GetComponent<ParaButton>();
		}
	}

	private void OnEnable()
	{
		if (_button != null)
		{
			_button.onClick.AddListener(OnButtonPressed);
		}
		if (_paraButton != null)
		{
			_paraButton.ButtonClick.AddListener(OnButtonPressed);
		}
	}

	private void OnDisable()
	{
		if (_button != null)
		{
			_button.onClick.RemoveListener(OnButtonPressed);
		}
		if (_paraButton != null)
		{
			_paraButton.ButtonClick.RemoveListener(OnButtonPressed);
		}
	}

	protected virtual void OnButtonPressed()
	{
	}
}
