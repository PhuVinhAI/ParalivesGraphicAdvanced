using System.Collections.Generic;
using Setting;

public class AudioSetter : SetterBase
{
	public AudioSpatializationSetter DefaultAudioSpatialization
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultAudioSpatialization", typeof(AudioSpatialization), -1, 0uL));
			return new AudioSpatializationSetter
			{
				Setter = this
			};
		}
	}

	public AudioSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Audio>();
		Type = typeof(Audio);
	}

	public AudioUnitSetter AudioContainers_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioContainers", typeof(AudioUnit[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioContainers", typeof(AudioUnit), index, guid));
		return new AudioUnitSetter
		{
			Setter = this
		};
	}

	public void AudioContainers_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioContainers", typeof(AudioUnit[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AudioContainers_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioContainers", typeof(AudioUnit[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultAudioMaterial(ulong defaultAudioMaterial)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultAudioMaterial", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultAudioMaterial);
	}

	public AudioMaterialSetter AudioMaterials_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioMaterials", typeof(AudioMaterial[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioMaterials", typeof(AudioMaterial), index, guid));
		return new AudioMaterialSetter
		{
			Setter = this
		};
	}

	public void AudioMaterials_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioMaterials", typeof(AudioMaterial[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AudioMaterials_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioMaterials", typeof(AudioMaterial[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public AudioEquipmentSetter AudioEquipments_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioEquipments", typeof(AudioEquipment[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioEquipments", typeof(AudioEquipment), index, guid));
		return new AudioEquipmentSetter
		{
			Setter = this
		};
	}

	public void AudioEquipments_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioEquipments", typeof(AudioEquipment[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AudioEquipments_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioEquipments", typeof(AudioEquipment[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public AudioChannelSetter AudioChannels_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioChannels", typeof(AudioChannel[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioChannels", typeof(AudioChannel), index, guid));
		return new AudioChannelSetter
		{
			Setter = this
		};
	}

	public void AudioChannels_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioChannels", typeof(AudioChannel[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AudioChannels_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioChannels", typeof(AudioChannel[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public AudioSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
