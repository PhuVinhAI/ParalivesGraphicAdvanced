using Setting;
using UnityEngine;

public class PremadeLotThumbnailManager : RequestManagerBase<PremadeLotThumbnailCreationRequest>
{
	[Header("References")]
	public Camera ThumbnailCamera;

	public Light DirectionalLight;

	private bool _meshCreated;

	private bool _textureApplied;

	public Texture2D CurrentThumbnail { get; set; }

	public static PremadeLotThumbnailManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public PremadeLotThumbnailCreationRequest CreateRequest(ulong lotGUID, PremadeLotThumbnailCreationRequest.ThumbnailCreated onThumbnailCreated = null, bool writeOnDisk = true)
	{
		BuildModeThumbnails buildModeThumbnails = Settings.Get<BuildModeThumbnails>();
		DirectionalLight.transform.localEulerAngles = buildModeThumbnails.LotThumbnailSettings.DirectionalLightAngle;
		DirectionalLight.color = buildModeThumbnails.LotDirectionalLightColor;
		DirectionalLight.intensity = buildModeThumbnails.LotThumbnailSettings.DirectionalLightIntensity;
		ThumbnailCamera.fieldOfView = buildModeThumbnails.LotThumbnailSettings.CameraFieldOfView;
		PremadeLotThumbnailCreationRequest premadeLotThumbnailCreationRequest = CreateRequest();
		premadeLotThumbnailCreationRequest.LotAssetGUID = lotGUID;
		premadeLotThumbnailCreationRequest.OnThumbnailCreated += onThumbnailCreated;
		premadeLotThumbnailCreationRequest.WriteOnDisk = writeOnDisk;
		return premadeLotThumbnailCreationRequest;
	}

	protected override void UpdateRequest(PremadeLotThumbnailCreationRequest request)
	{
		if (request.IsCancelled)
		{
			request.CurrentPhase = LotThumbnailCreationPhase.Finalize;
		}
		else if (request.CurrentPhase == LotThumbnailCreationPhase.MoveCamera)
		{
			if (request.TimeToWait > 0f)
			{
				request.TimeToWait -= Time.deltaTime;
				return;
			}
			PremadeLotThumbnailCameraSettings lotThumbnailSettings = Settings.Get<BuildModeThumbnails>().LotThumbnailSettings;
			Transform transform = ThumbnailCamera.transform;
			Vector3 zero = Vector3.zero;
			Quaternion rotation = Quaternion.identity;
			Vector3 vector = Vector3.zero;
			LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(request.LotAssetGUID);
			if (lotPerimeterZoneObjectByGUID != null && lotPerimeterZoneObjectByGUID.CameraPositionForThumbnail != Vector3.zero && lotPerimeterZoneObjectByGUID.CameraRotationForThumbnail != Quaternion.identity)
			{
				zero = lotPerimeterZoneObjectByGUID.CameraPositionForThumbnail;
				rotation = lotPerimeterZoneObjectByGUID.CameraRotationForThumbnail;
			}
			else
			{
				LotPerimeterZoneObject lotPerimeterZoneObjectByGUID2 = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(request.LotAssetGUID);
				if (lotPerimeterZoneObjectByGUID2 == null)
				{
					request.CurrentPhase = LotThumbnailCreationPhase.Finalize;
					return;
				}
				int index = ((lotPerimeterZoneObjectByGUID2.FrontSegmentIndex != -1) ? lotPerimeterZoneObjectByGUID2.FrontSegmentIndex : 0);
				SegmentObject segment = lotPerimeterZoneObjectByGUID2.Segments[index].Segment;
				Vector3 vector2 = (segment.NodeA.Position + segment.NodeB.Position) / 2f;
				Vector3 vector3 = Vector3.Normalize(lotPerimeterZoneObjectByGUID2.AveragePosition - vector2);
				zero = vector2 + vector3 * lotThumbnailSettings.CameraPosition.x;
				vector = lotPerimeterZoneObjectByGUID2.AveragePosition;
				zero.y = TerrainManager.Instance.GetHeightAtWorldPosition(vector2) + lotThumbnailSettings.CameraPosition.y;
				vector.y = TerrainManager.Instance.GetHeightAtWorldPosition(vector);
			}
			transform.position = zero;
			if (vector != Vector3.zero)
			{
				transform.LookAt(vector);
			}
			else
			{
				transform.rotation = rotation;
			}
			request.CurrentPhase = LotThumbnailCreationPhase.GenerateThumbnail;
		}
		else if (request.CurrentPhase == LotThumbnailCreationPhase.GenerateThumbnail)
		{
			ulong townMapPostProcessingPresetGUID = Settings.Get<TownMap>().TownMapPostProcessingPresetGUID;
			bool num = PostProcessingManager.Instance.HasFilter(townMapPostProcessingPresetGUID);
			Color ambientLight = RenderSettings.ambientLight;
			AstronomyManager.Instance.gameObject.SetActive(value: false);
			RenderSettings.ambientLight = Settings.Get<BuildModeThumbnails>().LotAmbientLightColor;
			DirectionalLight.enabled = true;
			PostProcessingManager.Instance.RemoveFilter(townMapPostProcessingPresetGUID);
			CaptureThumbnail(request);
			DirectionalLight.enabled = false;
			AstronomyManager.Instance.gameObject.SetActive(value: true);
			RenderSettings.ambientLight = ambientLight;
			if (num)
			{
				PostProcessingManager.Instance.AddFilter(townMapPostProcessingPresetGUID);
			}
			request.CurrentPhase = LotThumbnailCreationPhase.Finalize;
		}
		else
		{
			_ = request.CurrentPhase;
			_ = 2;
		}
	}

	protected override bool IsCompleted(PremadeLotThumbnailCreationRequest request)
	{
		return request.CurrentPhase == LotThumbnailCreationPhase.Finalize;
	}

	private void CaptureThumbnail(PremadeLotThumbnailCreationRequest request)
	{
		BuildModeThumbnails buildModeThumbnails = Settings.Get<BuildModeThumbnails>();
		RenderTexture renderTexture = new RenderTexture(buildModeThumbnails.LotThumbnailWidth, buildModeThumbnails.LotThumbnailHeight, 24);
		ThumbnailCamera.targetTexture = renderTexture;
		ThumbnailCamera.Render();
		Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, mipChain: false);
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		renderTexture.Release();
		Object.Destroy(renderTexture);
		request.ThumbnailTexture = texture2D;
		CurrentThumbnail = texture2D;
		request.OnThumbnailCreatedCallback();
	}
}
