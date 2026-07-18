using System.Collections;
using TMPro;
using UnityEngine;

public class CameraPan : MonoBehaviour
{
	public Camera Camera;

	private Transform _point1;

	private Transform _point2;

	private float _time;

	private float _totalTime;

	private float _cameraHang;

	private float _uiTime;

	private UIContainer _currentUI;

	private int _currentDirectionalLightIndex;

	private Vector3[] _directionalLightRotations = new Vector3[2]
	{
		new Vector3(28.5f, 91.12f, 0f),
		new Vector3(77.6f, 262.4f, 0f)
	};

	private void Start()
	{
		Camera.enabled = false;
	}

	private IEnumerator MoveCamera()
	{
		while (_time <= _totalTime)
		{
			Camera.transform.position = Vector3.Lerp(_point1.position, _point2.position, _time / _totalTime);
			Camera.transform.localEulerAngles = Vector3.Lerp(_point1.localEulerAngles, _point2.localEulerAngles, _time / _totalTime);
			_time += Time.deltaTime;
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForSeconds(_cameraHang);
		if (_uiTime == 0f && _currentUI != null)
		{
			_currentUI.Hide();
		}
		Camera.enabled = false;
	}

	private IEnumerator TimeUI()
	{
		yield return new WaitForSeconds(_uiTime);
		_currentUI.Hide();
	}

	private void LateUpdate()
	{
		for (int i = 0; i < 9; i++)
		{
			if (Input.GetKeyUp((KeyCode)(257 + i)))
			{
				_currentUI = null;
				_time = 0f;
				Camera.enabled = true;
				Transform child = base.transform.GetChild(i);
				_point1 = child.GetChild(0);
				_point2 = child.GetChild(1);
				CameraPanPoint component = child.GetComponent<CameraPanPoint>();
				_totalTime = component.Duration;
				_cameraHang = component.CameraHang;
				_uiTime = component.UIDuration;
				if (component.UI != null)
				{
					_currentUI = component.UI;
					_currentUI.Show();
					_currentUI.transform.FindGrandChild(component.LabelNameForTextToInject).GetComponent<TextMeshProUGUI>().text = component.TextToInject;
				}
				if (_uiTime != 0f && _currentUI != null)
				{
					StartCoroutine(TimeUI());
				}
				StartCoroutine(MoveCamera());
			}
		}
		if (Input.GetKeyDown(KeyCode.KeypadPlus))
		{
			Vector3 localEulerAngles = _directionalLightRotations[++_currentDirectionalLightIndex % _directionalLightRotations.Length];
			GameObject gameObject = GameObject.Find("DirectionalLight");
			if (gameObject != null)
			{
				gameObject.transform.localEulerAngles = localEulerAngles;
			}
		}
	}
}
