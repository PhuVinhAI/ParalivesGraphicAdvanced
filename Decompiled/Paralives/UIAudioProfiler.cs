using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIAudioProfiler : UIContainer
{
	[Header("References")]
	public UIDeveloperTools UIDeveloperTools;

	public ScrollRect ScrollRect;

	public WidgetTimeline WidgetTimeline;

	public Gradient GradientItemBackgroundColor;

	public Gradient GradientItemBackgroundColorIfHasParent;

	public Color InactiveBackgroundColor;

	public Color InactiveBackgroundColorIfHasParent;

	public float ColorFadeInDuration;

	private List<AudioProfilerChannel> _channels = new List<AudioProfilerChannel>();

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		WidgetTimeline.IsVisible = true;
		WidgetTimeline.PixelsPerUnit = 20f;
		WidgetTimeline.TimeFrameStart = 0f;
		WidgetTimeline.TimeFrameEnd = Time.unscaledTime;
		_channels.Clear();
		foreach (AudioUnitLog audioUnitLog in AudioManager.Instance.AudioUnitLogs)
		{
			int num = ClaimChannelIndex(audioUnitLog.StartTime, audioUnitLog.EndTime);
			WidgetTimeline.Push((ulong)num, (ulong)audioUnitLog.InstanceID, audioUnitLog.StartTime, audioUnitLog.EndTime, AudioManager.Instance.GetAudioUnitByGUID(audioUnitLog.AudioUnitGUID).DisplayName, GetColor(audioUnitLog.StartTime, audioUnitLog.EndTime), 50f);
			foreach (AudioSoundLog sound in audioUnitLog.Sounds)
			{
				AssetData asset = AssetManager.Instance.GetAsset(sound.AudioAssetGUID);
				string text = ((asset == null) ? $"      NO AUDIO ASSET WITH GUID {sound.AudioAssetGUID}" : ("      " + asset.FileNameNoExtension));
				WidgetTimeline.Push((ulong)ClaimChannelIndex(sound.StartTime, sound.EndTime, num), sound.UniqueID, sound.StartTime, sound.EndTime, text, GetColor(sound.StartTime, sound.EndTime, hasParent: true), 28f);
			}
		}
		ScrollRect.normalizedPosition = new Vector2(1f, ScrollRect.normalizedPosition.y);
	}

	private int ClaimChannelIndex(float itemStartTime, float itemEndTime, int parentChannelIndex = -1)
	{
		for (int i = 0; i < _channels.Count; i++)
		{
			AudioProfilerChannel audioProfilerChannel = _channels[i];
			if (itemStartTime >= audioProfilerChannel.BecomesAvailableAtTime && (audioProfilerChannel.ParentChannelIndex == -1 || audioProfilerChannel.ParentChannelIndex == parentChannelIndex || itemStartTime >= _channels[audioProfilerChannel.ParentChannelIndex].BecomesAvailableAtTime))
			{
				audioProfilerChannel.BecomesAvailableAtTime = itemEndTime;
				return i;
			}
		}
		_channels.Add(new AudioProfilerChannel
		{
			BecomesAvailableAtTime = itemEndTime,
			ParentChannelIndex = parentChannelIndex
		});
		return _channels.Count - 1;
	}

	private Color GetColor(float startTime, float endTime, bool hasParent = false)
	{
		if (Time.unscaledTime > endTime)
		{
			if (hasParent)
			{
				return InactiveBackgroundColorIfHasParent;
			}
			return InactiveBackgroundColor;
		}
		float time = Mathf.Clamp(Time.unscaledTime - startTime, 0f, ColorFadeInDuration) / ColorFadeInDuration;
		return (hasParent ? GradientItemBackgroundColorIfHasParent : GradientItemBackgroundColor).Evaluate(time);
	}
}
