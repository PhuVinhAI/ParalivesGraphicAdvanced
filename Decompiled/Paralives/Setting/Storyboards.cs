using System;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Storyboards : SettingBase
{
	[GenerateDuplicationAPI("")]
	public Storyboard[] AllStoryboards;

	[Header("Reference to Storyboards")]
	[SettingItemReference(typeof(Storyboards), "AllStoryboards", true)]
	public ulong TrainIntroFocusCamStorytellers;

	[SettingItemReference(typeof(Storyboards), "AllStoryboards", true)]
	public ulong TrainIntoArriveToTown;

	[SettingItemReference(typeof(Storyboards), "AllStoryboards", true)]
	public ulong TrainIntroWagon2Unlocked;

	[SettingItemReference(typeof(Storyboards), "AllStoryboards", true)]
	public ulong TrainIntroWagon3Unlocked;

	[Header("Test")]
	public Action ActionStopAllStoryboards;

	[SettingItemReference(typeof(Storyboards), "AllStoryboards", true)]
	[Tooltip("Pressing F7 will launch this storyboard")]
	public ulong ExpressKeyboardShortcutStoryboard;

	public Storyboard GetStoryboardByGUID(ulong GUID)
	{
		Storyboard[] allStoryboards = AllStoryboards;
		foreach (Storyboard storyboard in allStoryboards)
		{
			if (storyboard.GUID == GUID)
			{
				return storyboard;
			}
		}
		return null;
	}

	public int GetStoryboardIndex(ulong GUID)
	{
		for (int i = 0; i < AllStoryboards.Length; i++)
		{
			if (AllStoryboards[i].GUID == GUID)
			{
				return i;
			}
		}
		return -1;
	}

	public override void Start()
	{
		SetPlayStoryboardAction();
		SetSetCameraPositionAndRotation();
		SetDuplicateAction();
	}

	public override void UpdateWhenDirty()
	{
		SetPlayStoryboardAction();
		SetSetCameraPositionAndRotation();
		SetDuplicateAction();
	}

	private void SetDuplicateAction()
	{
		if (AllStoryboards == null)
		{
			return;
		}
		for (int i = 0; i < AllStoryboards.Length; i++)
		{
			if (AllStoryboards[i] == null || AllStoryboards[i].StoryboardElements == null)
			{
				continue;
			}
			int storyboardIndex = i;
			AllStoryboards[i].ActionDuplicate = delegate
			{
				StoryboardDuplicator.Duplicate(AllStoryboards[storyboardIndex]);
				UIInspector[] array = UnityEngine.Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
			};
			StoryboardElement[] storyboardElements = AllStoryboards[i].StoryboardElements;
			foreach (StoryboardElement element in storyboardElements)
			{
				int index = i;
				element.ActionDuplicate = delegate
				{
					StoryboardElementDuplicator.Duplicate(element, index);
					UIInspector[] array = UnityEngine.Object.FindObjectsOfType<UIInspector>();
					for (int j = 0; j < array.Length; j++)
					{
						array[j].SetLayoutDirty();
					}
				};
			}
		}
	}

	private void SetPlayStoryboardAction()
	{
		if (AllStoryboards == null)
		{
			return;
		}
		ActionStopAllStoryboards = delegate
		{
			StoryboardManager.Instance.StopAllStoryboards();
		};
		Storyboard[] allStoryboards = AllStoryboards;
		foreach (Storyboard storyboard in allStoryboards)
		{
			storyboard.ActionPlayStoryboard = delegate
			{
				if (StoryboardManager.Instance.IsStoryboardPlaying(storyboard.GUID))
				{
					StoryboardManager.Instance.Stop(storyboard.GUID);
				}
				else
				{
					StoryboardManager.Instance.Play(storyboard.GUID);
				}
			};
		}
	}

	private void SetSetCameraPositionAndRotation()
	{
		if (AllStoryboards == null)
		{
			return;
		}
		Storyboard[] allStoryboards = AllStoryboards;
		foreach (Storyboard storyboard in allStoryboards)
		{
			if (storyboard == null || storyboard.StoryboardElements == null)
			{
				continue;
			}
			StoryboardElement[] storyboardElements = storyboard.StoryboardElements;
			foreach (StoryboardElement storyboardElement in storyboardElements)
			{
				if (storyboardElement != null)
				{
					storyboardElement.ActionSetStartCameraPositionAndRotation = delegate
					{
						StoryboardManager.Instance.SetStoryboardElementStartCameraPosition(storyboard, storyboardElement, 0uL);
					};
					storyboardElement.ActionSetEndCameraPositionAndRotation = delegate
					{
						StoryboardManager.Instance.SetStoryboardElementEndCameraPosition(storyboard, storyboardElement, 0uL);
					};
				}
			}
		}
	}
}
