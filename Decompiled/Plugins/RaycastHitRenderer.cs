using System;
using UnityEngine;

[Serializable]
public struct RaycastHitRenderer
{
	public Vector3 point;

	public Vector3 normal;

	public Color color;

	public Vector2 uv;

	public Color32 data;

	public bool hit;

	public float height;

	public Renderer renderer;

	public Vector3 from;

	public Vector3 to;

	public float time;

	public Transform root => renderer.transform.root;

	public GameObject rootGameObject => root.gameObject;

	public GameObject gameObject => renderer.gameObject;
}
