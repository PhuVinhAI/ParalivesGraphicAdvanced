using UnityEngine;

public class ItemFading
{
	public enum States
	{
		Idle,
		WaitingAFrameForDirtyHover,
		FadeIn,
		Invisible,
		FadeOut
	}

	public ItemObjectRoot ItemObjectRoot;

	public float LastHitTime;

	public States State;

	public ItemFadeMonobehaviour[] FadeCopies;

	public MeshRenderer[] OriginalRenderers;

	public float AnimationStartTime;

	public float FadeTime { get; private set; }

	public float FadeDelay { get; private set; }

	public float FadeDuration { get; private set; }

	public float FadeAlpha { get; private set; }

	public bool FadeIn { get; private set; }

	public bool FadeOut { get; private set; }
}
