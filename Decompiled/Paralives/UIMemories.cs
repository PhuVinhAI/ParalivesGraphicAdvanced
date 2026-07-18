using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UIMemories : UIWindow
{
	[Header("References")]
	public UIList UIListMemories;

	private List<ulong> _previousCharacters = new List<ulong>();

	private int _previousNumberOfMemories = -1;

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].SelectedCharactersGUID;
		bool flag = false;
		if (_previousCharacters.Count == selectedCharactersGUID.Count)
		{
			foreach (ulong previousCharacter in _previousCharacters)
			{
				bool flag2 = false;
				foreach (ulong item in selectedCharactersGUID)
				{
					if (previousCharacter == item)
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					flag = true;
					break;
				}
			}
		}
		else
		{
			flag = true;
		}
		BrainLogic brainLogic = Settings.Get<BrainLogic>();
		List<(AssetCharacter, AssetCharacterMemoryLogSaveData, bool)> list = new List<(AssetCharacter, AssetCharacterMemoryLogSaveData, bool)>();
		foreach (ulong item2 in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item2);
			foreach (AssetCharacterMemoryLogSaveData memoryLogSaveDatum in character.Data.MemoryLogSaveData)
			{
				if (!brainLogic.ShowAllMemoryTypes)
				{
					bool flag3 = false;
					EnumAndGuid<MemoryLogType>[] playerVisibleMemoryTypes = brainLogic.PlayerVisibleMemoryTypes;
					for (int i = 0; i < playerVisibleMemoryTypes.Length; i++)
					{
						if (playerVisibleMemoryTypes[i] == memoryLogSaveDatum.MemoryLogType)
						{
							flag3 = true;
						}
					}
					if (!flag3)
					{
						continue;
					}
				}
				list.Add((character, memoryLogSaveDatum, true));
				bool flag4 = ParaTime.TotalMinutes > memoryLogSaveDatum.EndTime + 1f;
				if (ShouldShowTwoMemories(memoryLogSaveDatum.MemoryLogType) && flag4)
				{
					list.Add((character, memoryLogSaveDatum, false));
				}
			}
		}
		if (!(flag | (_previousNumberOfMemories != list.Count)))
		{
			return;
		}
		list.Sort(((AssetCharacter character, AssetCharacterMemoryLogSaveData memoryData, bool isStartTime) x, (AssetCharacter character, AssetCharacterMemoryLogSaveData memoryData, bool isStartTime) y) => (y.isStartTime ? y.memoryData.StartTime : y.memoryData.EndTime).CompareTo(x.isStartTime ? x.memoryData.StartTime : x.memoryData.EndTime));
		int index = 0;
		foreach (var item3 in list)
		{
			UIListMemories.GetItemAtIndex<UIMemoriesItem>(index++).Init(this, item3.Item1, item3.Item2, item3.Item3);
		}
		UIListMemories.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		_previousCharacters.Clear();
		foreach (ulong item4 in selectedCharactersGUID)
		{
			_previousCharacters.Add(item4);
		}
		_previousNumberOfMemories = list.Count;
	}

	public override void Hide()
	{
		_previousNumberOfMemories = -1;
		_previousCharacters.Clear();
		base.Hide();
	}

	private bool ShouldShowTwoMemories(MemoryLogType memoryLogType)
	{
		if (memoryLogType != MemoryLogType.HasStatusEffect && memoryLogType != MemoryLogType.IsAtOccupation && memoryLogType != MemoryLogType.IsAtLotType)
		{
			return memoryLogType == MemoryLogType.IsInSocialGroup;
		}
		return true;
	}

	public override void Back()
	{
		Hide();
	}
}
