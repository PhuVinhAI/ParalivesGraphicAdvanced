using System.Collections;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CharacterHeightManager : MonoBehaviour
{
	private List<ulong> _waitingCharacters = new List<ulong>();

	private Dictionary<ulong, float> _heights = new Dictionary<ulong, float>();

	private ulong _poseAnimation;

	public static CharacterHeightManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		_poseAnimation = Settings.Get<CharacterCreatorThumbnails>().GetRuleByGUID(4143331232736033325uL).PoseAnimation;
	}

	public bool IsWaiting(ulong characterGUID)
	{
		return _waitingCharacters.Contains(characterGUID);
	}

	public float GetHeight(ulong characterGUID)
	{
		if (!_heights.ContainsKey(characterGUID))
		{
			return 0f;
		}
		return _heights[characterGUID];
	}

	public void StartGettingHeight(ulong characterGUID)
	{
		if (!_heights.ContainsKey(characterGUID))
		{
			_heights.Add(characterGUID, 0f);
		}
		else
		{
			_heights[characterGUID] = 0f;
		}
		StartCoroutine(CoroutineGetHeight(characterGUID));
	}

	public void ResetHeight(ulong characterVisualGUID)
	{
		AssetManager.Instance.GetAssetOfType<AssetCharacterVisual>(characterVisualGUID).Data.CharacterHeight = -1f;
	}

	public void ClearHeight(ulong characterGUID)
	{
		_heights.Remove(characterGUID);
	}

	private IEnumerator CoroutineGetHeight(ulong characterGUID)
	{
		CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(characterGUID);
		if (!(loadedCharacterVisual == null) && !(loadedCharacterVisual.Mesh == null))
		{
			_waitingCharacters.Add(characterGUID);
			CharacterCreatorCamera characterCreatorCamera = Settings.Get<CharacterCreatorCamera>();
			CharacterVisual newVisual = Object.Instantiate(CharacterManager.Instance.CharacterPrefab);
			newVisual.transform.SetParent(base.transform);
			newVisual.transform.localPosition = new Vector3(0f, 1000f, 0f);
			newVisual.CharacterGUID = characterGUID;
			newVisual.SetMesh(loadedCharacterVisual.Mesh);
			newVisual.IsFakePhotoModeModel = true;
			newVisual.CharacterAnimator.PlayAnimation(_poseAnimation);
			Transform parent = newVisual.BoneTransformByName["Head"].Transform;
			Transform heightBone = new GameObject("Height").transform;
			heightBone.parent = parent;
			heightBone.localPosition = new Vector3(0f, characterCreatorCamera.HeightBoneOffsetFromHead, 0f);
			yield return new WaitForEndOfFrame();
			float value = heightBone.transform.position.y - 1000f;
			Object.Destroy(newVisual.gameObject);
			_heights[characterGUID] = value;
			_waitingCharacters.Remove(characterGUID);
		}
	}

	public void SetHeight(ulong characterGUID, float height)
	{
		if (!_heights.ContainsKey(characterGUID))
		{
			_heights.Add(characterGUID, height);
		}
	}
}
