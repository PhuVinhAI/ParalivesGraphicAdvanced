using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class MirrorManager : MonoBehaviour
{
	public Camera Camera;

	public UniversalAdditionalCameraData UniversalAdditionalCameraData;

	private Dictionary<int2, MirrorManagerItem> _cameraItems = new Dictionary<int2, MirrorManagerItem>();

	private int _mirrorItemsCreatedCount;

	public static MirrorManager Instance { get; set; }

	public Mirrors MirrorsSettings { get; set; }

	private void Awake()
	{
		Instance = this;
		Camera.enabled = false;
	}

	private void Start()
	{
		MirrorsSettings = Settings.Get<Mirrors>();
	}

	private void Update()
	{
		UpdateMirrorRegistration();
	}

	private void UpdateMirrorRegistration()
	{
		int2 key = int2.zero;
		foreach (KeyValuePair<int2, MirrorManagerItem> cameraItem in _cameraItems)
		{
			if (++cameraItem.Value.FrameCountWithoutUpdates > 3)
			{
				key = cameraItem.Key;
			}
		}
		if (key.x != 0)
		{
			UnregisterMirror(key);
		}
	}

	private void RegisterMirror(int2 key)
	{
		if (_cameraItems.ContainsKey(key))
		{
			Debug.Log("MirrorManager already contains this item.");
			return;
		}
		MirrorManagerItem mirrorManagerItem = new MirrorManagerItem
		{
			Camera = Camera,
			UniversalAdditionalCameraData = UniversalAdditionalCameraData
		};
		mirrorManagerItem.CreationIndex = ++_mirrorItemsCreatedCount;
		_cameraItems.Add(key, mirrorManagerItem);
	}

	private void UnregisterMirror(int2 key)
	{
		if (_cameraItems.ContainsKey(key))
		{
			_cameraItems[key].DestroyRenderTexture();
			_cameraItems.Remove(key);
		}
	}

	public void UpdateMirrorRender(int itemInstanceID, int playerIndex, Material material, Vector3 itemPosition, Vector3 itemForwardDirection)
	{
		Camera camera = PlayerManager.Instance.GetHybridPlayer(playerIndex).HybridCamera.Camera;
		if (!(Vector3.Dot(itemForwardDirection, camera.transform.position - itemPosition) <= 0f))
		{
			int2 key = new int2(itemInstanceID, playerIndex);
			if (!_cameraItems.ContainsKey(key))
			{
				RegisterMirror(key);
			}
			_cameraItems[key].UpdateRender(camera, material, itemPosition, itemForwardDirection);
		}
	}
}
