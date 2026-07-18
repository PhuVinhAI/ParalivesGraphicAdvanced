using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class ParticleEffect
{
	public ParticleEffectMode ParticleEffectMode;

	public VisualEffect VisualEffect;

	public ParticleSystem ParticleSystem;

	public bool ForceHideOnStop;

	private List<string> _systemNames = new List<string>();

	public bool IsNotNull
	{
		get
		{
			if (!(VisualEffect != null))
			{
				return ParticleSystem != null;
			}
			return true;
		}
	}

	public bool IsPlaying
	{
		get
		{
			if (ParticleEffectMode == ParticleEffectMode.VisualEffect)
			{
				_systemNames.Clear();
				VisualEffect.GetSpawnSystemNames(_systemNames);
				if (_systemNames.Count == 0)
				{
					return false;
				}
				return VisualEffect.GetSpawnSystemInfo(_systemNames[0]).playing;
			}
			if (ParticleSystem == null)
			{
				return false;
			}
			return ParticleSystem.isPlaying;
		}
	}

	public bool Loops
	{
		get
		{
			if (ParticleEffectMode == ParticleEffectMode.VisualEffect)
			{
				_systemNames.Clear();
				VisualEffect.GetSpawnSystemNames(_systemNames);
				if (_systemNames == null || _systemNames.Count == 0)
				{
					return false;
				}
				VFXSpawnerState spawnSystemInfo = VisualEffect.GetSpawnSystemInfo(_systemNames[0]);
				if (spawnSystemInfo.loopCount != 0)
				{
					return spawnSystemInfo.loopCount == -1;
				}
				return true;
			}
			return ParticleSystem.main.loop;
		}
	}

	public void Play()
	{
		if (ParticleEffectMode == ParticleEffectMode.VisualEffect)
		{
			VisualEffect.Play();
		}
		else
		{
			ParticleSystem.Play();
		}
	}

	public void Stop()
	{
		if (ParticleEffectMode == ParticleEffectMode.VisualEffect)
		{
			if (ForceHideOnStop)
			{
				VisualEffect.Reinit();
			}
			VisualEffect.Stop();
		}
		else
		{
			if (ForceHideOnStop)
			{
				ParticleSystem.Clear();
			}
			ParticleSystem.Stop();
		}
	}

	public void SetShadowCastingMode(bool isVisible)
	{
		if (ParticleEffectMode == ParticleEffectMode.VisualEffect)
		{
			VisualEffect.enabled = isVisible;
			return;
		}
		ParticleSystemRenderer[] componentsInChildren = ParticleSystem.gameObject.GetComponentsInChildren<ParticleSystemRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = isVisible;
		}
	}
}
