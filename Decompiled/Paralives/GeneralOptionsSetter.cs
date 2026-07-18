using System.Collections.Generic;
using Setting;

public class GeneralOptionsSetter : SetterBase
{
	public GeneralOptionsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<GeneralOptions>();
		Type = typeof(GeneralOptions);
	}

	public void SetLanguage(ulong language)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Language", typeof(ulong), -1, 0uL));
		SetFieldValue(language);
	}

	public void SetHour24Mode(bool hour24Mode)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Hour24Mode", typeof(bool), -1, 0uL));
		SetFieldValue(hour24Mode);
	}

	public void SetMeasurementUnit(ulong measurementUnit)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MeasurementUnit", typeof(ulong), -1, 0uL));
		SetFieldValue(measurementUnit);
	}

	public void SetEnableAutoSave(bool enableAutoSave)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableAutoSave", typeof(bool), -1, 0uL));
		SetFieldValue(enableAutoSave);
	}

	public void SetEnableCameraEdgeScrolling(bool enableCameraEdgeScrolling)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableCameraEdgeScrolling", typeof(bool), -1, 0uL));
		SetFieldValue(enableCameraEdgeScrolling);
	}

	public void SetCameraMoveSensitivity(float cameraMoveSensitivity)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CameraMoveSensitivity", typeof(float), -1, 0uL));
		SetFieldValue(cameraMoveSensitivity);
	}

	public void SetCameraZoomSensitivity(float cameraZoomSensitivity)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CameraZoomSensitivity", typeof(float), -1, 0uL));
		SetFieldValue(cameraZoomSensitivity);
	}

	public void SetCameraRotateSensitivity(float cameraRotateSensitivity)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CameraRotateSensitivity", typeof(float), -1, 0uL));
		SetFieldValue(cameraRotateSensitivity);
	}

	public void SetInvertCameraRotateX(bool invertCameraRotateX)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("InvertCameraRotateX", typeof(bool), -1, 0uL));
		SetFieldValue(invertCameraRotateX);
	}

	public void SetInvertCameraRotateY(bool invertCameraRotateY)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("InvertCameraRotateY", typeof(bool), -1, 0uL));
		SetFieldValue(invertCameraRotateY);
	}

	public GeneralOptionsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
