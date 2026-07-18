using UnityEngine;

namespace TriLibCore.General;

public struct TransformBackup(Transform transform)
{
	private readonly Vector3 _localPosition = transform.localPosition;

	private readonly Quaternion _localRotation = transform.localRotation;

	private readonly Vector3 _localScale = transform.localScale;

	public void Restore(Transform transform)
	{
		transform.localPosition = _localPosition;
		transform.localRotation = _localRotation;
		transform.localScale = _localScale;
	}
}
