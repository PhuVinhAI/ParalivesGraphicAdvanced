using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class CharacterBodyLocators : SettingBase
{
	[GenerateDuplicationAPI("")]
	public CharacterBodyLocator[] BodyLocators;

	[Header("References")]
	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	public ulong LocatorToHoldCharacters;

	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	public ulong LocatorToBeHeldBy;

	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	public ulong LocatorRoot;

	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	public ulong LocatorHips;

	[InspectorColor("#6CBDBD")]
	[Header("Debug")]
	public bool ViewAllLocators;

	public bool ViewAllDeformatorLocator;

	[InspectorColor("#6CBDBD")]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong CatalogueItemToTest;

	private Dictionary<ulong, CharacterBodyLocator> _locatorDictionary = new Dictionary<ulong, CharacterBodyLocator>();

	public override void Start()
	{
		RefreshDictionary();
		SetupTestAction();
	}

	public override void UpdateWhenDirty()
	{
		RefreshDictionary();
		SetupTestAction();
	}

	private void SetupTestAction()
	{
		CharacterBodyLocator[] bodyLocators = BodyLocators;
		foreach (CharacterBodyLocator locator in bodyLocators)
		{
			locator.SpawnItemAtLocator = delegate
			{
				CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID());
				GameObject gameObject = AssetManager.Instance.GetPrefab(Settings.Get<Items>().GetItemByGUID(CatalogueItemToTest).Prefab).Load(forEdition: false, isNestedPrefab: false, 0uL);
				gameObject.GetComponent<ItemObjectRoot>().CharacterHoldingGUID = loadedCharacterVisual.CharacterGUID;
				Object.Destroy(GameObject.Find("TestLocatorItem"));
				gameObject.name = "TestLocatorItem";
				gameObject.transform.SetParent(loadedCharacterVisual.BoneTransformByName[locator.BoneName].Transform);
				gameObject.transform.localEulerAngles = locator.RotationOffset;
				gameObject.GetComponent<ItemCubeTransform>().LocalPosition = locator.PositionOffset;
			};
		}
	}

	private void RefreshDictionary()
	{
		_locatorDictionary.Clear();
		CharacterBodyLocator[] bodyLocators = BodyLocators;
		foreach (CharacterBodyLocator locator in bodyLocators)
		{
			if (!_locatorDictionary.ContainsKey(locator.GUID))
			{
				_locatorDictionary.Add(locator.GUID, locator);
			}
			locator.ActionDuplicate = delegate
			{
				CharacterBodyLocatorDuplicator.Duplicate(locator);
				UIInspector[] array = Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
			};
		}
	}

	public CharacterBodyLocator GetLocatorByGUID(ulong GUID)
	{
		if (_locatorDictionary.ContainsKey(GUID))
		{
			return _locatorDictionary[GUID];
		}
		return null;
	}
}
