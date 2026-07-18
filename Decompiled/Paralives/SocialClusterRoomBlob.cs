using System;
using UnityEngine;

[Serializable]
public class SocialClusterRoomBlob
{
	public int Id;

	public Vector3 CreationPosition;

	public Bounds Bounds;

	public Vector3[] Polygon;

	public Option<float> DistanceToSocialTarget;
}
