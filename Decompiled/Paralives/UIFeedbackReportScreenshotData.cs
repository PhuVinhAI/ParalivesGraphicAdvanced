using UnityEngine;

public class UIFeedbackReportScreenshotData
{
	public Texture2D Texture;

	public string Description;

	public Vector3 InGameLocation;

	public UIFeedbackReportScreenshotData(Texture2D texture, Vector3 inGameLocation)
	{
		Texture = texture;
		Description = "";
		InGameLocation = inGameLocation;
	}
}
