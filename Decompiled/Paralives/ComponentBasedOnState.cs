using System.Collections.Generic;

public abstract class ComponentBasedOnState<T, T2> : ItemObjectComponent where T : ItemStateRule<T2> where T2 : ItemStateSubRule
{
	public List<T> ItemStateRules = new List<T>();

	public void Process(ulong stateGUID, float value, ItemStateEvent stateEvent, bool fromLoad, bool dirtyLot)
	{
		foreach (T itemStateRule in ItemStateRules)
		{
			if (itemStateRule != null && itemStateRule.State == stateGUID)
			{
				itemStateRule.Process(base.Item.Root, stateGUID, value, stateEvent, fromLoad, dirtyLot);
			}
		}
	}

	public override bool HasSkinProperty(ulong skinTag)
	{
		if (Skinnable)
		{
			return SkinTagGUID == skinTag;
		}
		foreach (T itemStateRule in ItemStateRules)
		{
			foreach (T2 itemSubRule in itemStateRule.ItemSubRules)
			{
				if (itemSubRule.Skinnable && itemSubRule.SkinTagGUID == skinTag)
				{
					return true;
				}
			}
		}
		return false;
	}
}
