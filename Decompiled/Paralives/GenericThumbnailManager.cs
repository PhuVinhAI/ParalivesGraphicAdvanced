using System.Collections;
using Setting;
using UnityEngine;

public class GenericThumbnailManager : RequestManagerBase<GenericThumbnailRequest>
{
	[Header("References")]
	public Camera ThumbnailCamera;

	public Texture ZoneTexture;

	private bool _isSnapping;

	public static GenericThumbnailManager Instance { get; private set; }

	private void Start()
	{
		Instance = this;
	}

	public GenericThumbnailRequest CreateTerrainRequest(ulong terrainPaintGUID, GenericThumbnailRequest.ThumbnailCreated onThumbnailCreated = null)
	{
		GenericThumbnailRequest genericThumbnailRequest = CreateRequest();
		genericThumbnailRequest.InputGUID = terrainPaintGUID;
		genericThumbnailRequest.ThumbnailType = GenericThumbnailType.Terrain;
		genericThumbnailRequest.OnThumbnailCreated += onThumbnailCreated;
		genericThumbnailRequest.OutputFolder = "Terrain/";
		return genericThumbnailRequest;
	}

	public GenericThumbnailRequest CreateMoldingRequest(ulong moldingGUID, GenericThumbnailRequest.ThumbnailCreated onThumbnailCreated = null)
	{
		GenericThumbnailRequest genericThumbnailRequest = CreateRequest();
		genericThumbnailRequest.InputGUID = moldingGUID;
		genericThumbnailRequest.ThumbnailType = GenericThumbnailType.Molding;
		genericThumbnailRequest.OnThumbnailCreated += onThumbnailCreated;
		genericThumbnailRequest.OutputFolder = "Moldings/";
		return genericThumbnailRequest;
	}

	protected override void UpdateRequest(GenericThumbnailRequest request)
	{
		if (request.IsCancelled)
		{
			request.CurrentPhase = GenericThumbnailCreationPhase.Finalize;
		}
		else if (request.CurrentPhase == GenericThumbnailCreationPhase.Setup)
		{
			PlayerManager.Instance.Players[0].ShowUI = false;
			WidgetManager.Instance.ChangeWidgetVisibility(0, show: false);
			ThumbnailCamera.transform.position = PlayerManager.Instance.HybridPlayer1.MainCameraTransform.position;
			ThumbnailCamera.transform.rotation = PlayerManager.Instance.HybridPlayer1.MainCameraTransform.rotation;
			request.CurrentPhase = GenericThumbnailCreationPhase.Wait;
		}
		else if (request.CurrentPhase == GenericThumbnailCreationPhase.Wait)
		{
			request.CurrentPhase = GenericThumbnailCreationPhase.CaptureThumbnailScreenshot;
		}
		else if (request.CurrentPhase == GenericThumbnailCreationPhase.CaptureThumbnailScreenshot)
		{
			if (!request.IsCancelled)
			{
				StartCoroutine(CaptureSurfaceThumbnail(request));
			}
		}
		else
		{
			_ = request.CurrentPhase;
			_ = 3;
		}
	}

	private IEnumerator CaptureSurfaceThumbnail(GenericThumbnailRequest request)
	{
		_isSnapping = true;
		UI.Get<UITooltipGenericSimple>().Hide();
		yield return new WaitForSecondsRealtime(0.2f);
		BuildModeThumbnails buildModeThumbnails = Settings.Get<BuildModeThumbnails>();
		RenderTexture renderTexture = new RenderTexture(buildModeThumbnails.ThumbnailWidth, buildModeThumbnails.ThumbnailHeight, 24);
		ThumbnailCamera.targetTexture = renderTexture;
		ThumbnailCamera.Render();
		Texture2D thumbnailTexture = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, mipChain: false);
		RenderTexture.active = renderTexture;
		yield return new WaitForEndOfFrame();
		thumbnailTexture.ReadPixels(new Rect(Screen.width / 2 - renderTexture.width / 2, Screen.height / 2 - renderTexture.height / 2, renderTexture.width, renderTexture.height), 0, 0);
		thumbnailTexture.Apply();
		Object.Destroy(renderTexture);
		request.ThumbnailTexture = thumbnailTexture;
		ThumbnailManager.Instance.SavePNG(request.ThumbnailTexture, request.InputGUID + ".png", "_GeneratedThumbnails/" + request.OutputFolder);
		request.CurrentPhase = GenericThumbnailCreationPhase.Finalize;
		request.OnThumbnailCreatedCallback();
		StartCoroutine(ReEnableUI());
	}

	private IEnumerator ReEnableUI()
	{
		yield return new WaitForSecondsRealtime(0.5f);
		WidgetManager.Instance.ChangeWidgetVisibility(0, show: true);
		PlayerManager.Instance.Players[0].ShowUI = true;
		_isSnapping = false;
	}

	private void OnGUI()
	{
		if (_isSnapping)
		{
			BuildModeThumbnails buildModeThumbnails = Settings.Get<BuildModeThumbnails>();
			int num = Screen.width / 2 - buildModeThumbnails.ThumbnailWidth / 2 - 2;
			int num2 = Screen.height / 2 - buildModeThumbnails.ThumbnailHeight / 2 - 2;
			int num3 = buildModeThumbnails.ThumbnailWidth + 4;
			int num4 = buildModeThumbnails.ThumbnailHeight + 4;
			GUI.color = Color.red;
			GUI.DrawTexture(new Rect(num, num2, num3, 1f), ZoneTexture);
			GUI.DrawTexture(new Rect(num, num2 + num4, num3, 1f), ZoneTexture);
			GUI.DrawTexture(new Rect(num, num2, 1f, num4), ZoneTexture);
			GUI.DrawTexture(new Rect(num + num3, num2, 1f, num4), ZoneTexture);
		}
	}

	protected override bool IsCompleted(GenericThumbnailRequest request)
	{
		return request.CurrentPhase == GenericThumbnailCreationPhase.Finalize;
	}
}
