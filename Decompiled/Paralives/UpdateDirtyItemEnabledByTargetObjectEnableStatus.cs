public class UpdateDirtyItemEnabledByTargetObjectEnableStatus : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemEnabledByTargetObjectEnableStatus enabledByTargetObjectEnableStatus in ItemManager.Instance.EnabledByTargetObjectEnableStatuses)
		{
			if (enabledByTargetObjectEnableStatus == null)
			{
				continue;
			}
			ItemObject childItemObject = enabledByTargetObjectEnableStatus.Item.Root.GetChildItemObject(enabledByTargetObjectEnableStatus.TargetObject);
			if (!(childItemObject == null))
			{
				bool flag = childItemObject.gameObject.activeSelf;
				if (enabledByTargetObjectEnableStatus.InverseFromTargetEnableStatus)
				{
					flag = !flag;
				}
				enabledByTargetObjectEnableStatus.gameObject.SetActive(flag);
			}
		}
	}
}
