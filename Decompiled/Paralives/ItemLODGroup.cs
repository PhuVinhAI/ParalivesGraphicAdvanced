using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ItemLODGroup : ItemObjectComponent
{
	public bool ActivateLOD = true;

	[VisibilityBasedOnBoolField("ActivateLOD", true)]
	public List<LODGroupLevel> LODGroupLevel = new List<LODGroupLevel>();

	public LODGroup LodGroup { get; set; }

	public bool Inited { get; set; }

	private void Awake()
	{
		if (ActivateLOD)
		{
			LodGroup = base.gameObject.AddComponent<LODGroup>();
			LodGroup.fadeMode = LODFadeMode.None;
			LodGroup.animateCrossFading = false;
		}
	}

	private void Start()
	{
		if (PlayerManager.Instance.HybridPlayer1.Player.State != GameStates.PrefabEditor)
		{
			ItemManager.Instance.DirtyItemLODGroups.Add(this);
		}
	}

	private void OnDestroy()
	{
	}

	private void OnEnable()
	{
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemLODGroup:");
		if (!ActivateLOD)
		{
			yaml.AppendLine($" ActivateLOD: {ActivateLOD}");
		}
		if (LODGroupLevel.Count <= 0)
		{
			return;
		}
		foreach (LODGroupLevel item in LODGroupLevel)
		{
			yaml.AppendLine(" LODGroupLevel:");
			AppendPrimitiveList(yaml, item.ItemMeshReferences, "ItemMeshReferences", "MeshReference", 2);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		LODGroupLevel lODGroupLevel = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			switch (text)
			{
			case " ActivateLOD":
				Put(ref ActivateLOD);
				break;
			case " LODGroupLevel":
				lODGroupLevel = new LODGroupLevel();
				LODGroupLevel.Add(lODGroupLevel);
				break;
			case "  ItemMeshReferences":
				if (lODGroupLevel == null)
				{
					Debug.LogError("ItemMeshReferences found before any LODGroupLevel, skipping");
				}
				else
				{
					PutPrimitiveList(lines, lODGroupLevel.ItemMeshReferences, ref i, "   MeshReference");
				}
				break;
			}
		}
	}
}
