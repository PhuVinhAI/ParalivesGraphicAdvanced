using Setting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class MirrorManagerItem
{
	private RenderTexture _renderTexture;

	public Camera Camera { get; set; }

	public UniversalAdditionalCameraData UniversalAdditionalCameraData { get; set; }

	public int CreationIndex { get; set; }

	public int FrameCountWithoutUpdates { get; set; }

	public float Distance { get; set; }

	public int PriorityIndex { get; set; }

	public void UpdateRender(Camera playerCamera, Material material, Vector3 itemPosition, Vector3 itemForwardDirection)
	{
		FrameCountWithoutUpdates = 0;
		Mirrors mirrorsSettings = MirrorManager.Instance.MirrorsSettings;
		Distance = Vector3.Distance(itemPosition, playerCamera.transform.position);
		int num = -1;
		for (int i = 0; i < mirrorsSettings.RenderTiers.Length; i++)
		{
			MirrorRenderTier mirrorRenderTier = mirrorsSettings.RenderTiers[i];
			if (Distance < mirrorRenderTier.MaxEligibleDistance)
			{
				num = i;
				break;
			}
		}
		float maxEligibleDistance = mirrorsSettings.RenderTiers[mirrorsSettings.RenderTiers.Length - 1].MaxEligibleDistance;
		float value = Mathf.InverseLerp(maxEligibleDistance - mirrorsSettings.FadeOutDistance, maxEligibleDistance, Distance);
		material.SetFloat("_OverlayStrength", value);
		if (num == -1)
		{
			return;
		}
		MirrorRenderTier mirrorRenderTier2 = mirrorsSettings.RenderTiers[num];
		if (Time.frameCount % mirrorRenderTier2.RenderFrameInterval == CreationIndex % mirrorRenderTier2.RenderFrameInterval)
		{
			int renderTextureSize = mirrorsSettings.RenderTextureSize;
			int renderTextureSize2 = mirrorsSettings.RenderTextureSize;
			if (_renderTexture != null && (_renderTexture.width != renderTextureSize || _renderTexture.height != renderTextureSize2))
			{
				DestroyRenderTexture();
			}
			if (_renderTexture == null)
			{
				_renderTexture = new RenderTexture(renderTextureSize, renderTextureSize2, 24);
				_renderTexture.autoGenerateMips = false;
				_renderTexture.wrapMode = TextureWrapMode.Clamp;
				material.mainTexture = _renderTexture;
			}
			Transform transform = Camera.transform;
			transform.position = itemPosition;
			transform.forward = itemForwardDirection;
			Vector3 normal = itemForwardDirection;
			Vector3 pos = itemPosition;
			Matrix4x4 reflectionMatrix = default(Matrix4x4);
			float num2 = 0.07f;
			Vector4 plane = new Vector4(w: 0f - Vector3.Dot(normal, pos) - num2, x: normal.x, y: normal.y, z: normal.z);
			CalculateReflectionMatrix(ref reflectionMatrix, ref plane);
			Vector3 position = transform.position;
			Vector3 position2 = reflectionMatrix.MultiplyPoint(position);
			Matrix4x4 worldToCameraMatrix = playerCamera.worldToCameraMatrix;
			worldToCameraMatrix *= reflectionMatrix;
			Camera.worldToCameraMatrix = worldToCameraMatrix;
			Vector4 clipPlane = CameraSpacePlane(ref worldToCameraMatrix, ref pos, ref normal, 1f, num2);
			Camera.projectionMatrix = playerCamera.CalculateObliqueMatrix(clipPlane);
			transform.transform.position = position2;
			Camera.targetTexture = _renderTexture;
			UniversalAdditionalCameraData.renderShadows = mirrorRenderTier2.RenderShadows;
			GL.invertCulling = true;
			RenderSettings.fog = false;
			Camera.Render();
			GL.invertCulling = false;
			RenderSettings.fog = true;
		}
	}

	private Vector4 CameraSpacePlane(ref Matrix4x4 worldToCameraMatrix, ref Vector3 pos, ref Vector3 normal, float sideSign, float clipPlaneOffset)
	{
		Vector3 point = pos + normal * clipPlaneOffset;
		Vector3 lhs = worldToCameraMatrix.MultiplyPoint(point);
		Vector3 rhs = worldToCameraMatrix.MultiplyVector(normal).normalized * sideSign;
		return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
	}

	private void CalculateReflectionMatrix(ref Matrix4x4 reflectionMatrix, ref Vector4 plane)
	{
		reflectionMatrix.m00 = 1f - 2f * plane[0] * plane[0];
		reflectionMatrix.m01 = -2f * plane[0] * plane[1];
		reflectionMatrix.m02 = -2f * plane[0] * plane[2];
		reflectionMatrix.m03 = -2f * plane[3] * plane[0];
		reflectionMatrix.m10 = -2f * plane[1] * plane[0];
		reflectionMatrix.m11 = 1f - 2f * plane[1] * plane[1];
		reflectionMatrix.m12 = -2f * plane[1] * plane[2];
		reflectionMatrix.m13 = -2f * plane[3] * plane[1];
		reflectionMatrix.m20 = -2f * plane[2] * plane[0];
		reflectionMatrix.m21 = -2f * plane[2] * plane[1];
		reflectionMatrix.m22 = 1f - 2f * plane[2] * plane[2];
		reflectionMatrix.m23 = -2f * plane[3] * plane[2];
		reflectionMatrix.m30 = 0f;
		reflectionMatrix.m31 = 0f;
		reflectionMatrix.m32 = 0f;
		reflectionMatrix.m33 = 1f;
	}

	public void DestroyRenderTexture()
	{
		Object.Destroy(_renderTexture);
		_renderTexture = null;
	}
}
