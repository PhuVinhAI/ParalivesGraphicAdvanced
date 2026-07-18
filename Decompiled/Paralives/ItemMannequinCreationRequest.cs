using System.Collections.Generic;
using UnityEngine;

public class ItemMannequinCreationRequest : RequestBase
{
	public delegate void CreationFinished(Material material, Mesh mesh);

	public ItemMannequinCreationPhase CurrentPhase;

	public ulong OutfitGUID;

	public ulong DummyCharacterGUID;

	public List<ulong> TagFilters = new List<ulong>();

	public float TimeToWait;

	public Material Material;

	public Mesh Mesh;

	public GameObject Rig;

	public bool IsCancelled { get; set; }

	public event CreationFinished OnCreationFinished;

	public void OnItemMannequinCreatedCallback()
	{
		this.OnCreationFinished?.Invoke(Material, Mesh);
	}
}
