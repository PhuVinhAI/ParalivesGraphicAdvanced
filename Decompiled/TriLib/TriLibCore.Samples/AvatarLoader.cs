using TriLibCore.Extensions;
using TriLibCore.General;
using TriLibCore.Mappers;
using UnityEngine;

namespace TriLibCore.Samples;

public class AvatarLoader : AssetViewerBase
{
	[SerializeField]
	private GameObject _wrapper;

	[SerializeField]
	private HumanoidAvatarMapper _humanoidAvatarMapper;

	public void LoadAvatarFromFile()
	{
		LoadModelFromFile(_wrapper);
	}

	protected override void OnMaterialsLoad(AssetLoaderContext assetLoaderContext)
	{
		base.OnMaterialsLoad(assetLoaderContext);
		if (assetLoaderContext.RootGameObject != null)
		{
			GameObject innerAvatar = AvatarController.Instance.InnerAvatar;
			if (innerAvatar != null)
			{
				Object.Destroy(innerAvatar);
			}
			RuntimeAnimatorController runtimeAnimatorController = AvatarController.Instance.Animator.runtimeAnimatorController;
			Bounds bounds = assetLoaderContext.RootGameObject.CalculateBounds();
			float num = AvatarController.Instance.CharacterController.height / bounds.size.y;
			assetLoaderContext.RootGameObject.transform.localScale = num * Vector3.one;
			AvatarController.Instance.InnerAvatar = assetLoaderContext.RootGameObject;
			assetLoaderContext.RootGameObject.transform.SetParent(AvatarController.Instance.transform, worldPositionStays: false);
			AvatarController.Instance.Animator = assetLoaderContext.RootGameObject.GetComponent<Animator>();
			AvatarController.Instance.Animator.runtimeAnimatorController = runtimeAnimatorController;
		}
	}

	protected override void Start()
	{
		base.Start();
		AssetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		AssetLoaderOptions.AnimationType = AnimationType.Humanoid;
		AssetLoaderOptions.HumanoidAvatarMapper = _humanoidAvatarMapper;
		Bounds bounds = AvatarController.Instance.InnerAvatar.CalculateBounds();
		float num = AvatarController.Instance.CharacterController.height / bounds.size.y;
		AvatarController.Instance.InnerAvatar.transform.localScale = num * Vector3.one;
	}

	private void Update()
	{
		if (GetMouseButtonDown(1))
		{
			Cursor.lockState = ((Cursor.lockState == CursorLockMode.None) ? CursorLockMode.Locked : CursorLockMode.None);
		}
		if (Cursor.lockState == CursorLockMode.Locked)
		{
			UpdateCamera();
		}
	}
}
