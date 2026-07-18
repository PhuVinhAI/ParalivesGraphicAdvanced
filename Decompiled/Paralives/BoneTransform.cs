using UnityEngine;

public class BoneTransform
{
	public Transform Transform;

	public Vector3 DefaultLocalPosition;

	public Vector3 DefaultLocalEulerAngle;

	public Vector3 DefaultLocalScale;

	public Vector3 DefaultWorldPosition;

	public bool HasCachedLocalPositionTransformation;

	public Vector3 CachedLocalPosition;

	public bool CachedLocalPositionIsAdditive;

	public bool HasCachedLocalRotationTransformation;

	public Quaternion CachedLocalRotation;

	public Vector3 CachedLocalEulerAngle;

	public bool CachedLocalRotationIsAdditive;

	public bool HasCachedLocalScaleTransformation;

	public Vector3 CachedLocalScale;

	public bool CachedLocalScaleIsAdditive;
}
