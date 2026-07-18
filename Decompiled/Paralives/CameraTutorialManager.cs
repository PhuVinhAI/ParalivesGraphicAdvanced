using System;
using UnityEngine;

public class CameraTutorialManager
{
	private static readonly Lazy<CameraTutorialManager> lazy = new Lazy<CameraTutorialManager>(() => new CameraTutorialManager());

	private const int _playerIndex = 0;

	public float Progress;

	public int MoveCameraTime = 2;

	public int RotateCameraTime = 2;

	public float ZoomCameraTime = 0.25f;

	public TutorialSteps CurrentTutorialStep;

	private HybridCamera _hybridCamera;

	private HybridPlayer _hybridPlayer;

	private UICameraTutorial _uiCameraTutorial;

	private int _firstWagonRoof = 8449;

	public static CameraTutorialManager Instance => lazy.Value;

	private CameraTutorialManager()
	{
		CurrentTutorialStep = TutorialSteps.None;
		_hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
		_hybridCamera = _hybridPlayer.HybridCamera;
	}

	public void StartTutorial()
	{
		NeedsTutorialManager.Instance.InitSandwich();
		ItemManager.Instance.GetItemByInstanceID(_firstWagonRoof).gameObject.SetActive(value: false);
		Progress = 0f;
		CurrentTutorialStep = TutorialSteps.Move;
		_uiCameraTutorial = UI.GetOrNull<UICameraTutorial>(0, createIfNotExists: true);
		if (_uiCameraTutorial != null)
		{
			_uiCameraTutorial.IsVisible = true;
			_uiCameraTutorial.Init();
		}
	}

	public void StopTutorial()
	{
		_uiCameraTutorial = UI.GetOrNull<UICameraTutorial>(0, createIfNotExists: true);
		if (_uiCameraTutorial != null)
		{
			_uiCameraTutorial.Hide();
		}
		CurrentTutorialStep = TutorialSteps.None;
	}

	public float UpdateProgress()
	{
		switch (CurrentTutorialStep)
		{
		case TutorialSteps.Move:
			if (CheckCameraMovement())
			{
				Progress += Time.deltaTime;
			}
			return Progress / (float)MoveCameraTime;
		case TutorialSteps.Rotate:
			if (CheckCameraRotation())
			{
				Progress += Time.deltaTime;
			}
			return Progress / (float)RotateCameraTime;
		case TutorialSteps.Zoom:
			if (CheckCameraZoom())
			{
				Progress += Time.deltaTime;
			}
			return Progress / ZoomCameraTime;
		default:
			return 0f;
		}
	}

	public void OnComplete()
	{
		Progress = 0f;
		if (CurrentTutorialStep == TutorialSteps.Zoom)
		{
			_uiCameraTutorial.Hide();
			GoHereTutorialManager.Instance.NextTutorialStep();
		}
		CurrentTutorialStep++;
	}

	private bool CheckCameraMovement()
	{
		bool result = false;
		if (_hybridPlayer.CameraMovement.SmoothValue != Vector2.zero)
		{
			result = true;
		}
		return result;
	}

	private bool CheckCameraRotation()
	{
		bool result = false;
		if (_hybridPlayer.Pivot.SmoothValue != 0f)
		{
			result = true;
		}
		if (_hybridCamera.FreeCamera.IsMouseDraggingView && _hybridPlayer.MouseDelta != Vector2.zero)
		{
			result = true;
		}
		return result;
	}

	private bool CheckCameraZoom()
	{
		return _hybridPlayer.Zoom.Value != 0f;
	}
}
