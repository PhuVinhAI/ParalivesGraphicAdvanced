using System.Collections.Generic;
using UnityEngine;

public class AssetRig : AssetData
{
	private GameObject _rig;

	public Dictionary<string, int> BoneNamesToIndex = new Dictionary<string, int>();

	public bool AsyncLoad { get; set; }

	public override AssetType AssetType => AssetType.Rig;

	public string[] BoneNames { get; set; }

	public Matrix4x4[] BindPoses { get; set; }

	protected override bool AlwaysLoadAtStart => true;

	public Avatar Avatar { get; set; }

	public GameObject Rig
	{
		get
		{
			if (!base.IsLoaded && !base.IsLoading)
			{
				if (base.IsResourceAsset)
				{
					GameObjectRigLoadingManager.Instance.CreateRequest(this, isAddressable: false, AsyncLoad);
				}
				else if (base.IsAddressableAsset)
				{
					GameObjectRigLoadingManager.Instance.CreateRequest(this, isAddressable: true, AsyncLoad);
				}
				else
				{
					FBXOBJLoadingManagerBase<RigLoadingManager>.Instance.CreateRequest(this, AsyncLoad);
				}
				base.IsLoading = true;
			}
			return _rig;
		}
		set
		{
			_rig = value;
			base.IsLoaded = true;
			base.IsLoading = false;
		}
	}

	public override void TriggerLoadProcess()
	{
		AsyncLoad = true;
		_ = Rig;
	}

	public override void Unload()
	{
		base.Unload();
		if (_rig != null)
		{
			FBXOBJLoadingManagerBase<RigLoadingManager>.Instance.DestroyRig(GUID);
			_rig = null;
		}
	}
}
