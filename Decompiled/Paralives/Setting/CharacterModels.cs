namespace Setting;

public class CharacterModels : SettingBase
{
	public CharacterModel[] Models;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong DefaultModel;

	[Tooltip("Display primitive objects used for raycast on character")]
	public bool DebugDisplayRaycastPrimitive;

	public bool DisableCharacterHighlight = true;

	private bool _initialized;

	public override void Start()
	{
		if (!_initialized)
		{
			_initialized = true;
			CharacterModel[] models = Models;
			for (int i = 0; i < models.Length; i++)
			{
				models[i].AddDeformationsToList();
			}
		}
	}

	public override void OnDestroy()
	{
		CharacterModel[] models = Models;
		for (int i = 0; i < models.Length; i++)
		{
			models[i].DisposeAll();
		}
	}

	public CharacterModel GetModelByGUID(ulong characterModelGUID)
	{
		CharacterModel[] models = Models;
		foreach (CharacterModel characterModel in models)
		{
			if (characterModel.GUID == characterModelGUID)
			{
				return characterModel;
			}
		}
		return null;
	}
}
