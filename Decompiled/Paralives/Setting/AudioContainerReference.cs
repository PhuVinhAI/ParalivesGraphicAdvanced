using System;
using System.Reflection;

namespace Setting;

[Serializable]
public class AudioContainerReference
{
	public string AudioContainer = string.Empty;

	public ulong Override;

	public ulong GetAudioContainerGUID()
	{
		if (Override != 0)
		{
			return Override;
		}
		if (AudioContainer == string.Empty || AudioContainer.Length == 0 || !AudioContainer.Contains("/"))
		{
			return 0uL;
		}
		string[] array = AudioContainer.Split('/');
		string text = array[0];
		string text2 = array[1];
		Audio obj = Settings.Get<Audio>();
		FieldInfo[] fields = typeof(Audio).GetFields();
		ulong result = 0uL;
		FieldInfo[] array2 = fields;
		foreach (FieldInfo fieldInfo in array2)
		{
			if (!(fieldInfo.Name == text))
			{
				continue;
			}
			object value = fieldInfo.GetValue(obj);
			FieldInfo[] fields2 = fieldInfo.FieldType.GetFields();
			foreach (FieldInfo fieldInfo2 in fields2)
			{
				if (fieldInfo2.Name == text2)
				{
					result = (ulong)fieldInfo2.GetValue(value);
					break;
				}
			}
			break;
		}
		return result;
	}

	public void PlayAudioContainer()
	{
		ulong audioContainerGUID = GetAudioContainerGUID();
		if (audioContainerGUID != 0)
		{
			audioContainerGUID.Play();
		}
	}
}
