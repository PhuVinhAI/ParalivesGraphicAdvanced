using Setting;
using Unity.Mathematics;
using UnityEngine;

public class FencePostObject : MonoBehaviour
{
	private MeshRenderer _fenceMeshRenderer;

	private MeshFilter _fenceMeshFilter;

	private ulong _fenceGUID;

	private Mesh _fencePostMesh;

	private float _height;

	public ulong GetFenceGUID()
	{
		return _fenceGUID;
	}

	public void Init(NodeWallObject node)
	{
		base.transform.SetParent(node.transform);
		base.transform.localPosition = Vector3.zero;
	}

	public MeshFilter GetFenceMeshFilter()
	{
		if (_fenceMeshFilter == null)
		{
			_fenceMeshFilter = base.gameObject.AddComponent<MeshFilter>();
		}
		return _fenceMeshFilter;
	}

	public void TogglePostMesh(bool hasAtLeastOneFence, ulong fenceGUID, float height)
	{
		if (_fenceGUID != fenceGUID || _height != height)
		{
			_fenceGUID = fenceGUID;
			_height = height;
			FenceData fenceByGUID = Settings.Get<Fences>().GetFenceByGUID(fenceGUID);
			if (fenceByGUID != null)
			{
				if (fenceByGUID.FencePostUsesHeight)
				{
					_fencePostMesh = MeshResizeManager.ResizeMesh(AssetManager.Instance.GetAsset(fenceByGUID.ExtremityMesh) as AssetMesh, new Vector3(1f, height, 1f), new bool3(x: false, y: true, z: false), new Vector3(0.5f, 0f, 0.5f));
				}
				else
				{
					_fencePostMesh = AssetManager.Instance.GetMesh(fenceByGUID.ExtremityMesh);
				}
			}
		}
		if (_fenceMeshFilter == null)
		{
			if (!hasAtLeastOneFence)
			{
				return;
			}
			GetFenceMeshFilter();
		}
		_fenceMeshFilter.mesh = (hasAtLeastOneFence ? _fencePostMesh : null);
	}

	public MeshRenderer GetFenceMeshRenderer()
	{
		if (base.transform == null)
		{
			return null;
		}
		if (_fenceMeshRenderer == null)
		{
			_fenceMeshRenderer = base.gameObject.AddComponent<MeshRenderer>();
		}
		return _fenceMeshRenderer;
	}
}
