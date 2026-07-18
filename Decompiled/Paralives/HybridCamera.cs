using Setting;
using Unity.Mathematics;
using UnityEngine;

public class HybridCamera : MonoBehaviour
{
	public HybridPlayer HybridPlayer;

	public Camera Camera;

	public Camera UICamera;

	public HybridCameraFree FreeCamera;

	public HybridCameraCharacterCreator CharacterCreatorCamera;

	private void Update()
	{
		Player player = HybridPlayer.Player;
		float fieldOfView = 45f;
		bool orthographic = false;
		float orthographicSize = 5f;
		if (StoryboardManager.Instance.HasCurrentlyPlayingStoryboardWithCameraElements())
		{
			Camera.transform.position = StoryboardManager.Instance.StoryboardCameraPosition;
			Camera.transform.rotation = StoryboardManager.Instance.StoryboardCameraRotation;
			if (StoryboardManager.Instance.CurrentlyPlayingStoryboardCameraFieldOfView != -1f)
			{
				fieldOfView = StoryboardManager.Instance.CurrentlyPlayingStoryboardCameraFieldOfView;
			}
			orthographic = StoryboardManager.Instance.CurrentlyPlayingStoryboardCameraIsOrthographic;
			if (StoryboardManager.Instance.CurrentlyPlayingStoryboardCameraOrthographicSize != -1f)
			{
				orthographicSize = StoryboardManager.Instance.CurrentlyPlayingStoryboardCameraOrthographicSize;
			}
		}
		else if (player.IsUsingFreeCamera)
		{
			FreeCamera freeCamera = Settings.Get<FreeCamera>();
			Camera.transform.position = FreeCamera.CameraTransform.position;
			Camera.transform.rotation = FreeCamera.CameraTransform.rotation;
			fieldOfView = FreeCamera.CurrentFieldOfView;
			orthographic = freeCamera.IsOrthographic;
			orthographicSize = freeCamera.OrthographicSize;
		}
		else if (player.IsUsingCharacterCreatorCamera)
		{
			Camera.transform.position = CharacterCreatorCamera.CameraTransform.position;
			Camera.transform.rotation = CharacterCreatorCamera.CameraTransform.rotation;
			fieldOfView = CharacterCreatorCamera.CurrentFieldOfView;
		}
		Camera.transform.position += Camera.transform.right * player.CurrentCamereShakeX;
		Camera.transform.position += Camera.transform.up * player.CurrentCamereShakeY;
		Camera.fieldOfView = fieldOfView;
		Camera.orthographic = orthographic;
		Camera.orthographicSize = orthographicSize;
	}

	public Texture2D GenerateSavedGameThumbnail()
	{
		Terrain3dMeshesManager.Instance.Render3dMeshes(Camera, FreeCamera.LookTarget.transform.position);
		int2 int5 = new int2(758, 212);
		RenderTexture renderTexture = new RenderTexture(int5.x, int5.y, 24);
		Camera.targetTexture = renderTexture;
		Camera.Render();
		Camera.targetTexture = null;
		Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, mipChain: false);
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		texture2D.Apply();
		Object.Destroy(renderTexture);
		return texture2D;
	}
}
