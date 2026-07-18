using Setting;

public class AudioUnitSetter : SetterAdHoc
{
	public SwitchContainerTransitionSetter SwitchTransition
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchTransition", typeof(SwitchContainerTransition), -1, 0uL));
			return new SwitchContainerTransitionSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioEffectRandomVolumeSetter RandomVolume
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomVolume", typeof(AudioEffectRandomVolume), -1, 0uL));
			return new AudioEffectRandomVolumeSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioEffectRandomPitchSetter RandomPitch
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomPitch", typeof(AudioEffectRandomPitch), -1, 0uL));
			return new AudioEffectRandomPitchSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioEffectLoopSetter Loop
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Loop", typeof(AudioEffectLoop), -1, 0uL));
			return new AudioEffectLoopSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioEffectRestrictionSetter PlayRestriction
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PlayRestriction", typeof(AudioEffectRestriction), -1, 0uL));
			return new AudioEffectRestrictionSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioEffectLowAndHighPassFiltersSetter LowAndHighPassFilters
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LowAndHighPassFilters", typeof(AudioEffectLowAndHighPassFilters), -1, 0uL));
			return new AudioEffectLowAndHighPassFiltersSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioEffectStartDelaySetter StartDelay
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartDelay", typeof(AudioEffectStartDelay), -1, 0uL));
			return new AudioEffectStartDelaySetter
			{
				Setter = Setter
			};
		}
	}

	public AudioEffectRandomStartTimeSetter RandomStartTime
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomStartTime", typeof(AudioEffectRandomStartTime), -1, 0uL));
			return new AudioEffectRandomStartTimeSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioEffectCopyEffectsFromOtherAudioUnitSetter CopyEffects
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CopyEffects", typeof(AudioEffectCopyEffectsFromOtherAudioUnit), -1, 0uL));
			return new AudioEffectCopyEffectsFromOtherAudioUnitSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioEffectStopConditionsSetter StopConditions
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StopConditions", typeof(AudioEffectStopConditions), -1, 0uL));
			return new AudioEffectStopConditionsSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioUnitSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetType(AudioUnitType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(AudioUnitType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetAudioAsset(ulong audioAsset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioAsset", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(audioAsset);
	}

	public AudioUnitSetter Container_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Container", typeof(AudioUnit[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Container", typeof(AudioUnit), index, guid));
		return new AudioUnitSetter
		{
			Setter = Setter
		};
	}

	public void Container_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Container", typeof(AudioUnit[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Container_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Container", typeof(AudioUnit[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetSwitchCondition(AudioVariableTypes switchCondition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchCondition", typeof(AudioVariableTypes), -1, 0uL));
		Setter.SetFieldValue(switchCondition);
	}

	public FloatAndGuidSetter SwitchRanges_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchRanges", typeof(FloatAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchRanges", typeof(FloatAndGuid), index, guid));
		return new FloatAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void SwitchRanges_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchRanges", typeof(FloatAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SwitchRanges_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchRanges", typeof(FloatAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public AudioSystemGameModeSetter SwitchConditionGameModes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionGameModes", typeof(EnumAndGuid<AudioSystemGameMode>[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionGameModes", typeof(EnumAndGuid<AudioSystemGameMode>), index, guid));
		return new AudioSystemGameModeSetter
		{
			Setter = Setter
		};
	}

	public void SwitchConditionGameModes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionGameModes", typeof(EnumAndGuid<AudioSystemGameMode>[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SwitchConditionGameModes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionGameModes", typeof(EnumAndGuid<AudioSystemGameMode>[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter SwitchConditionAudioMaterials_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionAudioMaterials", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionAudioMaterials", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void SwitchConditionAudioMaterials_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionAudioMaterials", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SwitchConditionAudioMaterials_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionAudioMaterials", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter SwitchConditionAudioEquipments_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionAudioEquipments", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionAudioEquipments", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void SwitchConditionAudioEquipments_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionAudioEquipments", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SwitchConditionAudioEquipments_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwitchConditionAudioEquipments", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public ContextRequirementSetter ContextRequirement_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirement", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirement", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void ContextRequirement_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirement", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ContextRequirement_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirement", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetRandomMode(RandomContainerMode randomMode)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomMode", typeof(RandomContainerMode), -1, 0uL));
		Setter.SetFieldValue(randomMode);
	}

	public void SetMinimumIntervalBeforeRepetition(int minimumIntervalBeforeRepetition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinimumIntervalBeforeRepetition", typeof(int), -1, 0uL));
		Setter.SetFieldValue(minimumIntervalBeforeRepetition);
	}

	public void SetAnimationName(string animationName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(animationName);
	}

	public void SetVolume(float volume)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Volume", typeof(float), -1, 0uL));
		Setter.SetFieldValue(volume);
	}

	public void SetPitch(float pitch)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Pitch", typeof(float), -1, 0uL));
		Setter.SetFieldValue(pitch);
	}

	public void SetEffects(AudioEffects effects)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Effects", typeof(AudioEffects), -1, 0uL));
		Setter.SetFieldValue(effects);
	}

	public AudioEffectRealTimeParameterControlSetter RealTimeParameterControls_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RealTimeParameterControls", typeof(AudioEffectRealTimeParameterControl[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RealTimeParameterControls", typeof(AudioEffectRealTimeParameterControl), index, guid));
		return new AudioEffectRealTimeParameterControlSetter
		{
			Setter = Setter
		};
	}

	public void RealTimeParameterControls_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RealTimeParameterControls", typeof(AudioEffectRealTimeParameterControl[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RealTimeParameterControls_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RealTimeParameterControls", typeof(AudioEffectRealTimeParameterControl[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCanPlayIfTooFar(CanPlayIfTooFar canPlayIfTooFar)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanPlayIfTooFar", typeof(CanPlayIfTooFar), -1, 0uL));
		Setter.SetFieldValue(canPlayIfTooFar);
	}

	public AudioEffectDuckChannelSetter ChannelsToDuck_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChannelsToDuck", typeof(AudioEffectDuckChannel[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChannelsToDuck", typeof(AudioEffectDuckChannel), index, guid));
		return new AudioEffectDuckChannelSetter
		{
			Setter = Setter
		};
	}

	public void ChannelsToDuck_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChannelsToDuck", typeof(AudioEffectDuckChannel[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ChannelsToDuck_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChannelsToDuck", typeof(AudioEffectDuckChannel[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
