using Paralives.UIAnimations;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICameraTutorial : UIWindow
{
	public Image MouseImages;

	public GameObject MouseLabel;

	public TranslatedText MouseText;

	public Slider ProgressBar;

	public Sprite ZoomImage;

	public Sprite MoveCameraImage;

	public Sprite RotateCameraImage;

	public AnimationFade ImageFadeAnimation;

	private bool _skip;

	public void Init()
	{
		MouseImages.gameObject.SetActive(value: true);
		MouseLabel.gameObject.SetActive(value: true);
		ProgressBar.gameObject.SetActive(value: true);
		NewGame newGame = Settings.Get<NewGame>();
		_skip = newGame.SkipCameraTutorial;
		UpdateUI();
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			UpdateBar(CameraTutorialManager.Instance.UpdateProgress());
		}
	}

	public void UpdateBar(float progress)
	{
		ProgressBar.value = progress;
		if (_skip)
		{
			progress = 1f;
		}
		if (progress >= 1f)
		{
			OnComplete();
		}
	}

	private void OnComplete()
	{
		ImageFadeAnimation.Play();
		CameraTutorialManager.Instance.OnComplete();
		UpdateUI();
	}

	private void UpdateUI()
	{
		switch (CameraTutorialManager.Instance.CurrentTutorialStep)
		{
		case TutorialSteps.Move:
			MouseImages.sprite = MoveCameraImage;
			MouseText.Key = "UITutorial_MouseMoveCamera";
			ProgressBar.value = 0f;
			break;
		case TutorialSteps.Rotate:
			MouseImages.sprite = RotateCameraImage;
			MouseText.Key = "UITutorial_MouseRotateCamera";
			ProgressBar.value = 0f;
			break;
		case TutorialSteps.Zoom:
			MouseImages.sprite = ZoomImage;
			MouseText.Key = "UITutorial_MouseZoomCamera";
			ProgressBar.value = 0f;
			break;
		}
	}
}
