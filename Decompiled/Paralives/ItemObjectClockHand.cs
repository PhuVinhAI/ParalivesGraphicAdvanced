using System.Collections.Generic;
using System.Text;

public class ItemObjectClockHand : ItemObjectComponent
{
	[Tooltip("The hours hand if true. The minutes hand if false.")]
	public bool IsHours;

	private void Start()
	{
		ItemManager.Instance.ClockHands.Add(this);
	}

	private void OnDestroy()
	{
		ItemManager.Instance.ClockHands.Remove(this);
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectClockHand:");
		yaml.AppendLine(" IsHours:" + IsHours);
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " IsHours")
			{
				Put(ref IsHours);
			}
		}
	}
}
