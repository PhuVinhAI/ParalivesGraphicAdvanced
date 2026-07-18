using System.Collections.Generic;
using System.Text;

public class ItemEnabledByTargetObjectEnableStatus : ItemObjectComponent
{
	[ItemObjectInspector(false, null)]
	[Tooltip("Leaving it empty will take the root of the object as the target object")]
	public ulong TargetObject;

	[Tooltip("If true, the item will be enabled when the target object is disabled, and vice versa.")]
	public bool InverseFromTargetEnableStatus;

	private void Start()
	{
		ItemManager.Instance.EnabledByTargetObjectEnableStatuses.Add(this);
	}

	private void OnDestroy()
	{
		ItemManager.Instance.EnabledByTargetObjectEnableStatuses.Remove(this);
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemEnabledByTargetObjectEnableStatus:");
		yaml.AppendLine(" TargetObject:" + TargetObject);
		yaml.AppendLine(" InverseFromTargetEnableStatus:" + InverseFromTargetEnableStatus);
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " TargetObject")
			{
				Put(ref TargetObject);
			}
			if (text == " InverseFromTargetEnableStatus")
			{
				Put(ref InverseFromTargetEnableStatus);
			}
		}
	}
}
