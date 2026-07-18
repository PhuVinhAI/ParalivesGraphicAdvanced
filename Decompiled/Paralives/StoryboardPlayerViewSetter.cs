using UnityEngine;

public class StoryboardPlayerViewSetter : SetterAdHoc
{
	public StoryboardPlayerViewSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetCameraPosition(Vector3 cameraPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CameraPosition", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(cameraPosition);
	}

	public void SetCameraRotation(Vector3 cameraRotation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CameraRotation", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(cameraRotation);
	}

	public void SetCameraDistance(float cameraDistance)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CameraDistance", typeof(float), -1, 0uL));
		Setter.SetFieldValue(cameraDistance);
	}

	public void SetCameraXAngleRatio(float cameraXAngleRatio)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CameraXAngleRatio", typeof(float), -1, 0uL));
		Setter.SetFieldValue(cameraXAngleRatio);
	}

	public void SetCurrentSelectedFloorLayer(int currentSelectedFloorLayer)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CurrentSelectedFloorLayer", typeof(int), -1, 0uL));
		Setter.SetFieldValue(currentSelectedFloorLayer);
	}

	public void SetLockCamera(bool lockCamera)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LockCamera", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(lockCamera);
	}
}
