using Setting;
using UnityEngine;
using UnityEngine.Events;

public class ParaButton : Focusable
{
	[Header("Audio")]
	public AudioContainerReference ClickedAudio;

	public AudioContainerReference FocusedAudio;

	public AudioContainerReference HoveredAudio;

	[Header("Button Events")]
	public UnityEvent ButtonClick;

	public UnityEvent ButtonFocused;

	protected override void OnClick()
	{
		PerformClickActions();
	}

	protected void PerformClickActions()
	{
		ClickedAudio.PlayAudioContainer();
		ButtonClick?.Invoke();
	}

	protected override void OnFocusGained()
	{
		FocusedAudio.PlayAudioContainer();
		ButtonFocused?.Invoke();
	}

	protected override void OnFocusLost()
	{
	}

	protected override void OnHoverGained()
	{
		HoveredAudio.PlayAudioContainer();
	}

	protected override void OnHoverLost()
	{
	}
}
