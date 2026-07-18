using System.Collections.Generic;
using Setting;
using UnityEngine;

public class HybridCameraCharacterCreator : MonoBehaviour
{
	public Transform RotatorContainerTransform;

	public Transform CameraTransform;

	public Transform LookTarget;

	public CharacterCreatorHeightChart HeightChart;

	public Camera EquipmentThumbnailCamera;

	public float TargetDistanceSpeed;

	private double _elapsedTime;

	public float CurrentDistance { get; set; }

	public float TargetDistance { get; set; }

	public bool IsChangingHeightSlider { get; set; }

	public float StartingHeightSliderHeight { get; set; }

	public bool IsMouseDraggingView { get; set; }

	public List<TimedRotation> TimedRotations { get; set; }

	public bool IsDizzy { get; set; }

	public float CurrentFieldOfView { get; set; }

	private void Update()
	{
		_elapsedTime += Time.unscaledDeltaTime;
	}

	public void AddRotation(float rotation)
	{
		if (TimedRotations == null)
		{
			TimedRotations = new List<TimedRotation>();
		}
		TimedRotations.Add(new TimedRotation
		{
			ElapsedTime = _elapsedTime,
			Rotation = rotation
		});
	}

	public void UpdateTimedRotations()
	{
		CharacterCreatorCamera characterCreatorCamera = Settings.Get<CharacterCreatorCamera>();
		float num = Mathf.Max(characterCreatorCamera.TimeTriggeringDizziness, characterCreatorCamera.TimeTriggeringSpin);
		int num2 = 0;
		for (int i = 0; i < TimedRotations.Count && TimedRotations[i].ElapsedTime < _elapsedTime - (double)num; i++)
		{
			num2++;
		}
		TimedRotations.RemoveRange(0, num2);
	}

	public float GetTotalRotation(float secondsToCheck)
	{
		float num = 0f;
		if (TimedRotations != null)
		{
			foreach (TimedRotation timedRotation in TimedRotations)
			{
				if (timedRotation.ElapsedTime >= _elapsedTime - (double)secondsToCheck)
				{
					num += timedRotation.Rotation;
				}
			}
		}
		return num;
	}
}
