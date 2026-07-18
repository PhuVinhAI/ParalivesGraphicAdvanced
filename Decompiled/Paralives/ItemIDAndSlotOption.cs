using System;
using UnityEngine;

[Serializable]
public struct ItemIDAndSlotOption
{
	[SerializeField]
	private bool _isSome;

	[SerializeField]
	private ItemIDAndSlot _value;

	public static ItemIDAndSlotOption None => default(ItemIDAndSlotOption);

	public bool IsSomeValue => _isSome;

	public bool IsNone => !_isSome;

	public static ItemIDAndSlotOption Some(ItemIDAndSlot value)
	{
		return new ItemIDAndSlotOption(value);
	}

	private ItemIDAndSlotOption(ItemIDAndSlot value)
	{
		_value = value;
		_isSome = true;
	}

	public bool IsSome(out ItemIDAndSlot value)
	{
		value = _value;
		return _isSome;
	}

	public override string ToString()
	{
		if (_isSome)
		{
			return $"ItemIDAndSlotOption({_value})";
		}
		return "ItemIDAndSlotOption.None";
	}

	public static explicit operator ItemIDAndSlotOption(ItemIDAndSlot value)
	{
		return new ItemIDAndSlotOption(value);
	}
}
