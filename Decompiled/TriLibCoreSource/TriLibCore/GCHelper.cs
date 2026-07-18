using System;
using System.Collections;
using UnityEngine;

namespace TriLibCore;

public class GCHelper : MonoBehaviour
{
	public float Interval = 0.5f;

	private int _loadingCount;

	private static GCHelper _instance;

	public static GCHelper GetInstance()
	{
		if (!Application.isPlaying)
		{
			return null;
		}
		if (_instance == null)
		{
			_instance = new GameObject("TriLibGCHelper").AddComponent<GCHelper>();
			_instance.hideFlags = HideFlags.DontSave;
		}
		return _instance;
	}

	private void Start()
	{
		StartCoroutine(CollectGC());
	}

	private IEnumerator CollectGC()
	{
		if (!Application.isPlaying)
		{
			UnityEngine.Object.Destroy(_instance.gameObject);
			yield break;
		}
		while (true)
		{
			if (_loadingCount > 0)
			{
				yield return new WaitForSeconds(Interval);
				GC.Collect();
			}
			yield return null;
		}
	}

	private IEnumerator RemoveInstanceInternal(float interval)
	{
		yield return new WaitForSeconds(interval);
		_loadingCount = Mathf.Max(0, _loadingCount - 1);
	}

	public void RegisterLoading()
	{
		_loadingCount++;
	}

	public void UnRegisterLoading(float interval)
	{
		StartCoroutine(RemoveInstanceInternal(interval));
	}
}
