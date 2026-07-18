using System.Collections.Generic;
using System.Text;

public class ItemObjectPicture : ItemObjectComponent
{
	[AssetInspector(AssetType.Texture)]
	public ulong AssetPicture;

	public bool IsFitted;

	public bool CannotFit;

	public bool IsMaterialInitialized { get; set; }

	public ulong HoveredPreviewPicture { get; set; }

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectPicture:");
		if (CannotFit)
		{
			yaml.AppendLine(" CannotFit:" + CannotFit);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		base.Item.IgnoresMaterialRefreshes = true;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " CannotFit")
			{
				Put(ref CannotFit);
			}
		}
	}
}
