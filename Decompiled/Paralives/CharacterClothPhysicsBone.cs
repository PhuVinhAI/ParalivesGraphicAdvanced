using Setting;
using UnityEngine;

internal class CharacterClothPhysicsBone
{
	private Transform _movementReferenceTransform;

	private float _lastCharacterAngle;

	private float _rotationAngleMovementAmplitudeRatio;

	private float _rotationAngleMovementSign;

	private float _rotationTimer;

	private Vector3 _currentRotationOffset;

	public void Init(Transform movementReferenceTransform)
	{
		_movementReferenceTransform = movementReferenceTransform;
	}

	public void UpdateFaked(AnimatedClothBone animatedClothBone, BoneTransform boneTransform)
	{
		Update(animatedClothBone, boneTransform, 100f);
	}

	public void Update(AnimatedClothBone animatedClothBone, BoneTransform boneTransform, float time)
	{
		if (time == 0f)
		{
			return;
		}
		float y = _movementReferenceTransform.eulerAngles.y;
		float num = y;
		float lastCharacterAngle = _lastCharacterAngle;
		_lastCharacterAngle = y;
		if (Mathf.Abs(y - lastCharacterAngle) < 0.01f && _rotationAngleMovementAmplitudeRatio < 0.01f)
		{
			_currentRotationOffset = new Vector3(_currentRotationOffset.x, 0f, _currentRotationOffset.z);
		}
		else
		{
			if (lastCharacterAngle > 180f && lastCharacterAngle < 360f && num <= 90f)
			{
				num += 360f;
			}
			if (lastCharacterAngle < 180f && num >= 270f && num < 360f)
			{
				num -= 360f;
			}
			float num2 = num - lastCharacterAngle;
			float num3 = Mathf.Min(1f, Mathf.Abs(num2 / (animatedClothBone.RotationReferenceAngle * time)));
			if (num3 > _rotationAngleMovementAmplitudeRatio)
			{
				_rotationAngleMovementAmplitudeRatio = num3;
				_rotationAngleMovementSign = Mathf.Sign(num2);
				_rotationTimer = 0f;
			}
			_rotationTimer += time;
			_rotationAngleMovementAmplitudeRatio = Mathf.Lerp(_rotationAngleMovementAmplitudeRatio, 0f, time * animatedClothBone.RotationMoveAttenuationSpeed);
			_currentRotationOffset = new Vector3(_currentRotationOffset.x, Mathf.Cos(_rotationTimer * animatedClothBone.RotationMaxSinSpeed) * animatedClothBone.RotationMaxAngle * _rotationAngleMovementAmplitudeRatio * _rotationAngleMovementSign, _currentRotationOffset.z);
		}
		boneTransform.Transform.localEulerAngles = boneTransform.DefaultLocalEulerAngle + _currentRotationOffset;
	}
}
