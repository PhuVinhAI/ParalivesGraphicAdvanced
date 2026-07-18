using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class AssetAnimation : AssetData
{
	private AnimationClip _animation;

	public bool AsyncLoad { get; set; }

	public bool Loop { get; set; }

	public override AssetType AssetType => AssetType.Animation;

	public AnimationClip Animation
	{
		get
		{
			if (!base.IsLoaded && !base.IsLoading)
			{
				if (base.IsResourceAsset)
				{
					Animation = Resources.Load<AnimationClip>(base.FilePathNoExtension);
				}
				else if (base.IsAddressableAsset)
				{
					Animation = Addressables.LoadAssetAsync<AnimationClip>(base.FileNameNoExtension).WaitForCompletion();
				}
				else
				{
					FBXOBJLoadingManagerBase<AnimationLoadingManager>.Instance.CreateRequest(this, AsyncLoad);
					base.IsLoading = true;
				}
			}
			return _animation;
		}
		set
		{
			_animation = value;
			_animation.wrapMode = (Loop ? WrapMode.Loop : WrapMode.ClampForever);
			base.IsLoaded = true;
			base.IsLoading = false;
		}
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (Loop)
		{
			textWriter.WriteLine("Loop:{0}", Loop.ToString(CultureInfo.InvariantCulture));
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		if (key != null && key == "Loop")
		{
			Loop = bool.Parse(value.Trim());
		}
	}

	public override void TriggerLoadProcess()
	{
		AsyncLoad = true;
		_ = Animation;
	}
}
