using System;

[Serializable]
public class ActiveEquipment
{
	public ulong GeneticsTag;

	public ulong Parent0EquipmentGUID;

	public ulong Parent1EquipmentGUID;

	public ulong ActiveEquipmentGUID;

	public void SetParentValues(int parentIndex, ulong equipment)
	{
		switch (parentIndex)
		{
		case 0:
			Parent0EquipmentGUID = equipment;
			break;
		case 1:
			Parent1EquipmentGUID = equipment;
			break;
		}
	}
}
