using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIFloatingTextItem : UIContainer
{
	[Header("References")]
	public RectTransform RectTransform;

	public TextMeshProUGUI LabelText;

	public Image HighlightColorImage;

	public Image Icon;

	[Header("Animations")]
	public AnimationFade AnimationFade;

	public Paralives.UIAnimations.AnimationUnit AnimationJumpPosition;

	public Paralives.UIAnimations.AnimationUnit AnimationPunchScale;

	[Header("Materials")]
	public Material DefaultMaterial;

	public Material UnderlayMaterial;

	[Header("Backplate Image")]
	public Image ImageBackplate;

	public RectTransform RectTransformBackplate;

	private UIFloatingText _uiFloatingText;

	private float _durationTimer;

	private float _timeSinceInit;

	public int ItemID { get; set; }

	public int ProvidedID { get; set; }

	public bool IsActive => base.gameObject.activeInHierarchy;

	public FloatingTextProfile Profile { get; private set; }

	public void Init(UIFloatingText uiFloatingText, FloatingTextProfile profile, string text, Vector3 position)
	{
		_uiFloatingText = uiFloatingText;
		Profile = profile;
		_durationTimer = profile.Duration;
		LabelText.text = text;
		LabelText.color = profile.TextColor;
		LabelText.fontSize = profile.TextSize;
		LabelText.fontSizeMax = profile.TextSize;
		LabelText.fontStyle = (profile.IsBold ? FontStyles.Bold : FontStyles.Normal);
		LabelText.fontSharedMaterial = (profile.HasUnderlay ? UnderlayMaterial : DefaultMaterial);
		RectTransform.anchoredPosition = Vector2.zero;
		base.transform.localPosition = position;
		base.transform.localEulerAngles = Vector3.zero;
		ImageBackplate.gameObject.SetActive(value: false);
		Sprite sprite = AssetManager.Instance.GetSprite(profile.IconSprite);
		if (sprite != null)
		{
			Icon.sprite = sprite;
		}
		Icon.gameObject.SetActive(sprite != null);
		if (profile.HasHighlightColor)
		{
			HighlightColorImage.color = profile.HighlightColor;
		}
		HighlightColorImage.GetComponent<Image>().enabled = profile.HasHighlightColor;
		AnimationFade.DurationIn = Profile.FadeInDuration;
		AnimationFade.DurationOut = Profile.FadeOutDuration;
		Show();
		if (_timeSinceInit == 0f)
		{
			if (profile.JumpPosition)
			{
				AnimationJumpPosition.Play();
			}
			if (profile.PunchScale)
			{
				AnimationPunchScale.Play();
			}
		}
	}

	public void SetWorldPosition(Vector3 worldPosition)
	{
		Vector3 vector = _uiFloatingText.PlayerOwnerOrDefault.HybridCamera.Camera.WorldToViewportPoint(worldPosition);
		RectTransform.anchoredPosition = Vector2.zero;
		RectTransform.anchorMin = vector;
		RectTransform.anchorMax = vector;
	}

	public void SetScreenPosition(Vector2 screenPosition)
	{
		RectTransform.anchoredPosition = Vector2.zero;
		Vector3 vector = _uiFloatingText.PlayerOwnerOrDefault.HybridCamera.Camera.ScreenToViewportPoint(screenPosition);
		RectTransform.anchorMin = vector;
		RectTransform.anchorMax = vector;
	}

	public void SetZRotation(float rotationZ)
	{
		RectTransform.localEulerAngles = new Vector3(0f, 0f, rotationZ);
	}

	public void SetBackplateImage(Sprite sprite, Color color, Vector2 size)
	{
		ImageBackplate.sprite = sprite;
		ImageBackplate.color = color;
		RectTransformBackplate.sizeDelta = size;
		ImageBackplate.gameObject.SetActive(value: true);
	}

	private void Update()
	{
		UpdateMove();
		UpdateDurationTimer();
	}

	private void UpdateMove()
	{
		base.transform.localPosition += new Vector3(0f, Time.unscaledDeltaTime * Profile.MoveSpeedY);
	}

	private void UpdateDurationTimer()
	{
		if (Profile.Duration <= 0f)
		{
			return;
		}
		_timeSinceInit += Time.unscaledDeltaTime;
		if (!(_durationTimer <= 0f))
		{
			_durationTimer -= Time.unscaledDeltaTime;
			if (_durationTimer <= 0f)
			{
				base.IsVisible = false;
			}
		}
	}

	public void ResetDurationTimer()
	{
		_durationTimer = Profile.Duration;
	}

	protected override void OnHidden()
	{
		PoolToBeReused();
	}

	public void PoolToBeReused()
	{
		base.gameObject.SetActive(value: false);
		RectTransform.localEulerAngles = Vector3.zero;
		ImageBackplate.gameObject.SetActive(value: false);
		_timeSinceInit = 0f;
		ProvidedID = 0;
	}
}
