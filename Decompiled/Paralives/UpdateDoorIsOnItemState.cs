using System.Collections.Generic;
using Setting;

public class UpdateDoorIsOnItemState : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused || !HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		ItemManager instance = ItemManager.Instance;
		PathfindingManager instance2 = PathfindingManager.Instance;
		ulong itemIsOn = Settings.Get<ItemStates>().ItemIsOn;
		List<ItemObjectDoor> list = new List<ItemObjectDoor>();
		foreach (KeyValuePair<ItemObjectDoor, List<AssetCharacter>> item in instance2.CharactersAtDoor)
		{
			ItemObjectRoot root = item.Key.Item.Root;
			if (!root.StateValues.TryGetValue(itemIsOn, out var value))
			{
				continue;
			}
			bool flag = value >= 1f;
			if (item.Value.Count > 0)
			{
				if (!flag)
				{
					instance.ProcessStateEffectRule(root, new ItemEffects
					{
						Duration = 0f,
						State = itemIsOn,
						StateEffect = StateRuleEffect.SetValue,
						Value = 1f
					}, dirtyLot: false);
					int num = instance2.CloseWaitABitBeforeClosing.IndexOf(item.Key);
					if (num != -1)
					{
						instance2.CloseWaitABitBeforeClosing.RemoveAt(num);
					}
				}
			}
			else if (flag)
			{
				instance2.CloseWaitABitBeforeClosing.Add(item.Key);
				item.Key.ClosingTime = ParaTime.TotalMinutes + characterLocomotion.DoorCloseWaitTime;
				list.Add(item.Key);
			}
		}
		foreach (ItemObjectDoor item2 in list)
		{
			instance2.CharactersAtDoor.Remove(item2);
		}
		for (int num2 = instance2.CloseWaitABitBeforeClosing.Count - 1; num2 >= 0; num2--)
		{
			if (ParaTime.TotalMinutes >= instance2.CloseWaitABitBeforeClosing[num2].ClosingTime)
			{
				instance.ProcessStateEffectRule(instance2.CloseWaitABitBeforeClosing[num2].Item.Root, new ItemEffects
				{
					Duration = 0f,
					State = itemIsOn,
					StateEffect = StateRuleEffect.SetValue,
					Value = 0f
				}, dirtyLot: false);
				instance2.CloseWaitABitBeforeClosing.RemoveAt(num2);
			}
		}
	}
}
