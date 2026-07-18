using System;
using UnityEngine;

public class UIFieldButtonPlayStop : UIFieldULong
{
	private ulong _guid;

	public override void SetValue(object fieldObject)
	{
		base.SetValue(fieldObject);
		_guid = (ulong)fieldObject;
		float num = -1f;
		foreach (ActiveAudioUnit activeAudioUnit in AudioManager.Instance.ActiveAudioUnits)
		{
			if (activeAudioUnit.RootBranch.AudioUnit.GUID == _guid)
			{
				float num2 = Time.unscaledTime - activeAudioUnit.StartTime;
				if (num == -1f || num2 < num)
				{
					num = num2;
				}
			}
		}
		if (num == -1f && UIFieldGameObject.ButtonActionLabel.text.Length > 0)
		{
			UIFieldGameObject.ButtonActionLabel.text = "";
		}
		else if (num >= 0f)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(num);
			string text = $"{timeSpan.Minutes:D2}m{timeSpan.Seconds:D2}s";
			UIFieldGameObject.ButtonActionLabel.text = text;
		}
		string text2 = "Test audio";
		if (UIFieldGameObject.LabelFieldName.Key != text2)
		{
			UIFieldGameObject.LabelFieldName.Key = text2;
		}
	}

	public override void OnButtonPressedAtIndex(int index)
	{
		switch (index)
		{
		case 0:
			AudioManager.Instance.Play(AudioManager.Instance.GetAudioUnitByGUID(_guid, searchChildren: true));
			break;
		case 1:
			_guid.Stop();
			break;
		}
	}
}
