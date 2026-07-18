using Setting;
using UnityEngine;

public class StarVisual : MonoBehaviour
{
	[Header("References")]
	public MeshFilter MeshFilter;

	public MeshRenderer MeshRenderer;

	public Transform Transform;

	public Light Light;

	public Transform LightTransform;

	public Star StarData;

	public float AngleWithEarth { get; set; }

	public bool IsRising { get; set; }

	public float LastIsRisingPositionY { get; set; }
}
