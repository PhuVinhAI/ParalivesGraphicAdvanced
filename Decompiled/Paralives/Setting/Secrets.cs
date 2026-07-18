namespace Setting;

public class Secrets : SettingBase
{
	[ClassGUID("GUID", "DisplayName", "")]
	public class Secret
	{
		public ulong GUID;

		public string DisplayName;
	}

	public Secret[] AllSecrets;

	public Secret GetSecretByGUID(ulong GUID)
	{
		Secret[] allSecrets = AllSecrets;
		foreach (Secret secret in allSecrets)
		{
			if (secret.GUID == GUID)
			{
				return secret;
			}
		}
		return null;
	}
}
