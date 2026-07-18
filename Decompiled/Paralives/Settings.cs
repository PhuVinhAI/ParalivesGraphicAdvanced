using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using GameSettings;
using Steamworks;
using UnityEngine;

public class Settings : MonoBehaviour
{
	[SerializeField]
	private CharacterCreatorCameraScriptableObject CharacterCreatorCameraScriptableObject;

	[SerializeField]
	private StatsScriptableObject StatsScriptableObject;

	[SerializeField]
	private UIScriptableObject UIScriptableObject;

	[SerializeField]
	private CharacterAnimationScriptableObject CharacterAnimationScriptableObject;

	private List<Type> _dirtyScriptableObjects = new List<Type>();

	private Type[] _settingTypes;

	public List<Type> ListOfDirtySettingTypesToCompile = new List<Type>();

	public static FreeCameraSetterHARDCODE FreeCameraSetterAPIHARDCODE => new FreeCameraSetterHARDCODE();

	public static ActionsSetter ActionsSetterAPI => new ActionsSetter();

	public static AnimationProceduralConstraintsSetter AnimationProceduralConstraintsSetterAPI => new AnimationProceduralConstraintsSetter();

	public static AnimationsSetter AnimationsSetterAPI => new AnimationsSetter();

	public static AudioSetter AudioSetterAPI => new AudioSetter();

	public static AutonomySetter AutonomySetterAPI => new AutonomySetter();

	public static BodySlidersSetter BodySlidersSetterAPI => new BodySlidersSetter();

	public static BrainLogicSetter BrainLogicSetterAPI => new BrainLogicSetter();

	public static BuildModeCatalogTagsSetter BuildModeCatalogTagsSetterAPI => new BuildModeCatalogTagsSetter();

	public static CharacterBodyLocatorsSetter CharacterBodyLocatorsSetterAPI => new CharacterBodyLocatorsSetter();

	public static CharacterCarryingSetter CharacterCarryingSetterAPI => new CharacterCarryingSetter();

	public static CharacterCreatorTagsSetter CharacterCreatorTagsSetterAPI => new CharacterCreatorTagsSetter();

	public static CharacterNamesSetter CharacterNamesSetterAPI => new CharacterNamesSetter();

	public static CharacterOutfitsSetter CharacterOutfitsSetterAPI => new CharacterOutfitsSetter();

	public static CharacterRequirementsSetter CharacterRequirementsSetterAPI => new CharacterRequirementsSetter();

	public static ControlPanelSetter ControlPanelSetterAPI => new ControlPanelSetter();

	public static CreditsSetter CreditsSetterAPI => new CreditsSetter();

	public static DeformationSlidersSetter DeformationSlidersSetterAPI => new DeformationSlidersSetter();

	public static EquipmentSetter EquipmentSetterAPI => new EquipmentSetter();

	public static FencesSetter FencesSetterAPI => new FencesSetter();

	public static FreeCameraSetter FreeCameraSetterAPI => new FreeCameraSetter();

	public static GameplaySetter GameplaySetterAPI => new GameplaySetter();

	public static GeneralOptionsSetter GeneralOptionsSetterAPI => new GeneralOptionsSetter();

	public static GeneticsSetter GeneticsSetterAPI => new GeneticsSetter();

	public static GoalsSetter GoalsSetterAPI => new GoalsSetter();

	public static InteractionsSetter InteractionsSetterAPI => new InteractionsSetter();

	public static ItemFinderRulesSetter ItemFinderRulesSetterAPI => new ItemFinderRulesSetter();

	public static ItemSpawnerGroupsSetter ItemSpawnerGroupsSetterAPI => new ItemSpawnerGroupsSetter();

	public static ItemsSetter ItemsSetterAPI => new ItemsSetter();

	public static MoldingsSetter MoldingsSetterAPI => new MoldingsSetter();

	public static NewspapersSetter NewspapersSetterAPI => new NewspapersSetter();

	public static NotificationsSetter NotificationsSetterAPI => new NotificationsSetter();

	public static OccupationsSetter OccupationsSetterAPI => new OccupationsSetter();

	public static PagesSetter PagesSetterAPI => new PagesSetter();

	public static PresetSetter PresetSetterAPI => new PresetSetter();

	public static RelationshipLabelsSetter RelationshipLabelsSetterAPI => new RelationshipLabelsSetter();

	public static ScrollingEnvironmentSetter ScrollingEnvironmentSetterAPI => new ScrollingEnvironmentSetter();

	public static SkinsSetter SkinsSetterAPI => new SkinsSetter();

	public static StatusEffectsSetter StatusEffectsSetterAPI => new StatusEffectsSetter();

	public static StoryCardsSetter StoryCardsSetterAPI => new StoryCardsSetter();

	public static StoryboardsSetter StoryboardsSetterAPI => new StoryboardsSetter();

	public static SurfacesSetter SurfacesSetterAPI => new SurfacesSetter();

	public static SwatchesSetter SwatchesSetterAPI => new SwatchesSetter();

	public static Together2Setter Together2SetterAPI => new Together2Setter();

	public static TranslationsSetter TranslationsSetterAPI => new TranslationsSetter();

	public static VideoSetter VideoSetterAPI => new VideoSetter();

	public static WantsSetter WantsSetterAPI => new WantsSetter();

	public CharacterCreatorCamera CharacterCreatorCamera { get; set; }

	public Stats Stats { get; set; }

	public GameSettings.UI UI { get; set; }

	public CharacterAnimation CharacterAnimation { get; set; }

	public static Settings Instance { get; private set; }

	public Dictionary<Type, object> SettingObjects { get; private set; } = new Dictionary<Type, object>();

	public bool IsSettingsCompilationDirty { get; set; }

	public bool IsTranslationDirty { get; set; }

	public static T Get<T>()
	{
		if (Instance == null)
		{
			return default(T);
		}
		if (Instance.SettingObjects.Count == 0)
		{
			Instance.CompileSettingObjects();
		}
		if (!Exists(typeof(T)))
		{
			UnityEngine.Debug.LogError("Failed to find setting class.");
			return default(T);
		}
		return (T)Convert.ChangeType(Instance.SettingObjects[typeof(T)], typeof(T));
	}

	public static SettingBase Get(Type type)
	{
		return (SettingBase)Instance.SettingObjects[type];
	}

	public static object GetByClassName(string className)
	{
		foreach (KeyValuePair<Type, object> settingObject in Instance.SettingObjects)
		{
			if (settingObject.Key.ToString() == className)
			{
				return settingObject.Value;
			}
		}
		return null;
	}

	public static bool Exists(Type type)
	{
		return Instance.SettingObjects.ContainsKey(type);
	}

	private void Awake()
	{
		Instance = this;
		Physics.autoSimulation = false;
		Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
		AggregateSettingsFromMods();
		Application.wantsToQuit += Quit;
	}

	private bool Quit()
	{
		SteamClient.Shutdown();
		Process[] processesByName = Process.GetProcessesByName("UnityCrashHandler64");
		for (int i = 0; i < processesByName.Length; i++)
		{
			processesByName[i].Kill();
		}
		Process.GetCurrentProcess().Kill();
		return false;
	}

	private void Update()
	{
		CompileSettingObjects();
	}

	private void CompileSettingObjects()
	{
		if (!IsSettingsCompilationDirty)
		{
			return;
		}
		IsSettingsCompilationDirty = false;
		int stopwatchIndex = StopwatchManager.Start(StopwatchSubject.CompileAllSettings);
		if (_settingTypes == null)
		{
			_settingTypes = (from TheType in Assembly.GetAssembly(typeof(SettingBase)).GetTypes()
				where TheType.IsClass && !TheType.IsAbstract && TheType.IsSubclassOf(typeof(SettingBase))
				select TheType).ToArray();
		}
		Type[] settingTypes = _settingTypes;
		foreach (Type type in settingTypes)
		{
			if (ListOfDirtySettingTypesToCompile.Count <= 0 || ListOfDirtySettingTypesToCompile.Contains(type))
			{
				if (Instance.SettingObjects.ContainsKey(type))
				{
					((SettingBase)SettingObjects[type]).OnDestroy();
				}
				List<AssetSetting> orderedTypeSettings = AssetManager.Instance.GetOrderedTypeSettings(type);
				if (orderedTypeSettings.Count == 0)
				{
					SettingObjects[type] = Activator.CreateInstance(type);
					continue;
				}
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				SettingBase settingBase = SettingCompilationUtils.Compile(orderedTypeSettings.ToArray()) as SettingBase;
				settingBase.OnCompiled();
				SettingObjects[type] = settingBase;
				_ = Time.realtimeSinceStartup;
			}
		}
		settingTypes = _settingTypes;
		foreach (Type type2 in settingTypes)
		{
			if (ListOfDirtySettingTypesToCompile.Count <= 0 || ListOfDirtySettingTypesToCompile.Contains(type2))
			{
				((SettingBase)SettingObjects[type2]).Start();
			}
		}
		ListOfDirtySettingTypesToCompile.Clear();
		StopwatchManager.Stop(stopwatchIndex);
		if (IsTranslationDirty)
		{
			TranslatedText[] array = UnityEngine.Object.FindObjectsOfType<TranslatedText>();
			for (int num = 0; num < array.Length; num++)
			{
				array[num].Refresh();
			}
			UIEscapeMenu.IsLayoutDirty = true;
			IsTranslationDirty = false;
		}
	}

	private void AggregateSettingsFromMods()
	{
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.PropertyType.Namespace == "GameSettings")
			{
				object value = propertyInfo.GetValue(this);
				object value2 = AgregateSettings(value, propertyInfo.PropertyType);
				propertyInfo.SetValue(this, value2);
			}
		}
	}

	private object AgregateSettings(object settingsProperty, Type settingsPropertyType)
	{
		string a = settingsPropertyType.ToString() + "ScriptableObject";
		FieldInfo[] fields = GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!a.CustomEndsWith(fieldInfo.Name))
			{
				continue;
			}
			object value = fieldInfo.GetValue(this);
			FieldInfo[] fields2 = fieldInfo.FieldType.GetFields();
			foreach (FieldInfo fieldInfo2 in fields2)
			{
				if (fieldInfo2.FieldType == settingsPropertyType)
				{
					settingsProperty = fieldInfo2.GetValue(value);
				}
			}
		}
		return settingsProperty;
	}

	public void SetScriptableObjectIsEditorDirty<T>()
	{
	}

	private void OnDestroy()
	{
		Type[] settingTypes = _settingTypes;
		for (int i = 0; i < settingTypes.Length; i++)
		{
			Get(settingTypes[i]).OnDestroy();
		}
	}
}
