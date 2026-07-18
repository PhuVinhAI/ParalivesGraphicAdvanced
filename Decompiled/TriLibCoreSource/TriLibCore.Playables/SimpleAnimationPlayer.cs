using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace TriLibCore.Playables;

public class SimpleAnimationPlayer : MonoBehaviour
{
	public IList<AnimationClip> AnimationClips;

	private PlayableGraph _playableGraph;

	private AnimationPlayableOutput _playableOutput;

	private AnimationClipPlayable _clipPlayable;

	private Animator _animator;

	private void Awake()
	{
		_animator = GetComponent<Animator>();
	}

	private void OnDestroy()
	{
		if (_playableGraph.IsValid())
		{
			_playableGraph.Destroy();
		}
	}

	public void PlayAnimation(int index)
	{
		if (!(_animator == null) && AnimationClips != null && index >= 0 && index < AnimationClips.Count)
		{
			AnimationClip clip = AnimationClips[index];
			if (_clipPlayable.IsValid())
			{
				_clipPlayable.Destroy();
			}
			_clipPlayable = AnimationPlayableUtilities.PlayClip(_animator, clip, out _playableGraph);
			_clipPlayable.SetApplyFootIK(value: false);
			_clipPlayable.SetApplyPlayableIK(value: false);
		}
	}

	public void PlayAnimation(string name)
	{
		if (_animator == null || AnimationClips == null)
		{
			return;
		}
		for (int i = 0; i < AnimationClips.Count; i++)
		{
			if (AnimationClips[i].name == name)
			{
				PlayAnimation(i);
			}
		}
	}
}
