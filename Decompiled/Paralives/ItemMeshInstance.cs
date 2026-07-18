using UnityEngine;

public struct ItemMeshInstance
{
	public ulong GUID;

	public int MeshIndex;

	public ulong MeshAssetGUID;

	public bool HasPadding;

	public Vector3 PaddingMin;

	public Vector3 PaddingMax;

	public Vector3 CurrentPadding;

	public bool CanUnlock;
}
