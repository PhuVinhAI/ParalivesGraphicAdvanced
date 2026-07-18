using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class UIGenericCategoriesButton : UIListItemBase
{
	[Header("References")]
	public Transform IconContainer;

	public Image ImageBackgroundPanel;

	public Image ImageIcon;

	public Image ImageIconShadow;

	public TooltipOpenerSimple Tooltip;

	public TooltipOpenerWithVideo VideoTooltip;

	public UIUnequipAll UIUnequipAll;

	[Header("Random icon angle")]
	public float MinAngle;

	public float MaxAngle;

	public bool CanRotateBothSide = true;

	private Action _onClick;

	public UIGenericCategoriesData Data { get; private set; }

	public void Init(UIGenericCategoriesData data)
	{
		Data = data;
		Sprite sprite = AssetManager.Instance.GetSprite(data.Icon);
		ImageIcon.sprite = sprite;
		ImageIconShadow.sprite = sprite;
		string displayName = data.DisplayName;
		displayName = ((!data.IsCharacterCreatorTag) ? ("ItemTag_" + data.DisplayName) : ("CharacterCreatorTag_" + data.DisplayName));
		VideoClip videoClip = null;
		if (data.VideoRef != VideosRef.None)
		{
			videoClip = VideoReferences.Instance.GetVideo(data.VideoRef);
		}
		Tooltip.enabled = videoClip == null;
		if (VideoTooltip != null)
		{
			VideoTooltip.enabled = videoClip != null;
		}
		if (videoClip != null)
		{
			VideoTooltip.Video = VideoReferences.Instance.GetVideo(data.VideoRef);
			VideoTooltip.TranslationKeyOfTextToShow = displayName;
		}
		else
		{
			Tooltip.TranslationKeyOfTextToShow = displayName;
		}
		float num = (float)new System.Random((int)data.Icon).NextDouble() * (MaxAngle - MinAngle) + MinAngle;
		if (CanRotateBothSide && data.Icon % 2 == 0L)
		{
			num *= -1f;
		}
		IconContainer.localEulerAngles = new Vector3(0f, 0f, num);
		if (ImageBackgroundPanel != null)
		{
			ImageBackgroundPanel.color = data.BackgroundColor;
		}
		ClickedAudio.Override = data.AudioOnClick;
		HoveredAudio.Override = data.AudioOnHover;
		FocusedAudio.Override = data.AudioOnFocus;
		_onClick = data.Action;
		base.IsOn = data.IsOn;
		if (UIUnequipAll != null)
		{
			UIUnequipAll.Init(data);
		}
	}

	protected override void OnClick()
	{
		base.OnClick();
		_onClick?.Invoke();
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(Data.Tag, Data.IsCharacterCreatorTag ? "Character Creator Tag" : "Build Mode Tag");
	}
}
