using UnityEngine;

namespace Setting;

public class SpecialLots : SettingBase
{
	public SpecialLot[] Lots;

	public Vector3 LotPosition;

	public float LotCameraPadding;

	public override void Start()
	{
		SetCallbacks();
	}

	public override void UpdateWhenDirty()
	{
		SetCallbacks();
	}

	private void SetCallbacks()
	{
		SpecialLot[] lots = Lots;
		foreach (SpecialLot lot in lots)
		{
			lot.ActionSpawn = delegate
			{
				SystemManager.Instance.RegisterMessage(new MessageLoadSpecialLot
				{
					LotGUID = lot.AssetLot,
					PlayerIndex = 0
				});
			};
		}
	}

	public SpecialLot GetSpecialLotByGUID(ulong guid)
	{
		SpecialLot[] lots = Lots;
		foreach (SpecialLot specialLot in lots)
		{
			if (specialLot.GUID == guid)
			{
				return specialLot;
			}
		}
		return null;
	}
}
