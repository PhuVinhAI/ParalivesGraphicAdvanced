using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UITownMap : UIWindow
{
	[Header("References")]
	public UITownMapLotIcon UITownMapLotIcon;

	public UITownMapCharacterIcon UITownMapCharacterIcon;

	public UITownMapFastTravelButton UITownMapFastTravelButton;

	public GameObject FastTravelPanel;

	private List<ulong> _temporaryCharactersToDisplay = new List<ulong>();

	public ulong LotToPunchscale { get; set; }

	public List<UITownMapLotIcon> TownMapIcons { get; set; } = new List<UITownMapLotIcon>();

	public Dictionary<ulong, UITownMapCharacterIcon> CharacterIcons { get; set; } = new Dictionary<ulong, UITownMapCharacterIcon>();

	public Dictionary<int, UITownMapFastTravelButton> FastTravelIcons { get; set; } = new Dictionary<int, UITownMapFastTravelButton>();

	public Sprite RequestCompletedSprite { get; set; }

	protected override void OnShow()
	{
		RequestCompletedSprite = AssetManager.Instance.GetSprite(Settings.Get<ThoughtBubbles>().GetBubbleByGUID(Settings.Get<Goals>().RequestCompletedThoughtBubble).Sprite);
	}

	protected override void OnHide()
	{
		_temporaryCharactersToDisplay.Clear();
		base.OnHide();
	}

	public UITownMapLotIcon CreateLotIcon(LotPerimeterZoneObject lotPerimeterZone)
	{
		UITownMapLotIcon uITownMapLotIcon = null;
		foreach (UITownMapLotIcon townMapIcon in TownMapIcons)
		{
			if (!townMapIcon.IsVisible)
			{
				uITownMapLotIcon = townMapIcon;
				break;
			}
		}
		if (uITownMapLotIcon == null)
		{
			uITownMapLotIcon = Object.Instantiate(UITownMapLotIcon);
			TownMapIcons.Add(uITownMapLotIcon);
		}
		uITownMapLotIcon.transform.SetParent(Content.transform);
		uITownMapLotIcon.transform.localPosition = Vector3.zero;
		uITownMapLotIcon.Init(this, lotPerimeterZone);
		return uITownMapLotIcon;
	}

	public void UpdateCharacters()
	{
		bool enableDisplayingTowniesInTownMapUI = Settings.Get<TownMap>().EnableDisplayingTowniesInTownMapUI;
		List<ulong> list = new List<ulong>();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.IsDummy || character.DoNotLoadVisual)
			{
				continue;
			}
			bool flag = false;
			if (!character.IsInHousehold && !enableDisplayingTowniesInTownMapUI)
			{
				flag = GoalsManager.Instance.NPCHasRequestToTurnInWithAnyHouseholdCharacter(character.GUID);
				if (!flag && !_temporaryCharactersToDisplay.Contains(character.GUID))
				{
					continue;
				}
			}
			AssetCharacterData data = character.Data;
			bool flag2 = !character.IsInImpostorLot && !data.IsDeadOrTakenAway && !data.IsAtDaycare && character.Data.TownAutonomyDestinationState != TownAutonomyDestinationState.OutOfTown && (data.CurrentOccupationIndex == -1 || !OccupationsManager.Instance.IsOccupationRabbitHole(character, data.CurrentOccupationIndex));
			if (flag2 && character.Data.TownAutonomyDestinationState == TownAutonomyDestinationState.Idle)
			{
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(character.Data.CurrentTownAutonomyTargetLot);
				if (lotByGUID != null && lotByGUID.ImpostorObject != null)
				{
					flag2 = false;
				}
			}
			if (flag2 || _temporaryCharactersToDisplay.Contains(character.GUID))
			{
				list.Add(character.GUID);
				if (!CharacterIcons.ContainsKey(character.GUID))
				{
					UITownMapCharacterIcon uITownMapCharacterIcon = Object.Instantiate(UITownMapCharacterIcon, Content.transform);
					uITownMapCharacterIcon.gameObject.SetActive(value: true);
					uITownMapCharacterIcon.QuestTurnIconImage.sprite = RequestCompletedSprite;
					CharacterIcons.Add(character.GUID, uITownMapCharacterIcon);
					uITownMapCharacterIcon.Init(this, character, _temporaryCharactersToDisplay.Contains(character.GUID), flag);
				}
			}
		}
		List<ulong> list2 = new List<ulong>();
		foreach (KeyValuePair<ulong, UITownMapCharacterIcon> characterIcon in CharacterIcons)
		{
			if (!list.Contains(characterIcon.Key))
			{
				list2.Add(characterIcon.Key);
				Object.Destroy(characterIcon.Value.gameObject);
			}
		}
		foreach (ulong item in list2)
		{
			CharacterIcons.Remove(item);
		}
	}

	public void UpdateFastTravelIcons()
	{
		FastTravelPanel.SetActive(base.PlayerOwner.Player.TownMapForFastTravelMethod != 0);
		FastTravelPanel.transform.SetAsLastSibling();
		List<int> list = new List<int>();
		if (base.PlayerOwner.Player.TownMapForFastTravelMethod != 0L)
		{
			FastTravelMethod fastTravelMethodByGUID = Settings.Get<FastTravelMethods>().GetFastTravelMethodByGUID(base.PlayerOwner.Player.TownMapForFastTravelMethod);
			if (fastTravelMethodByGUID != null && fastTravelMethodByGUID.NeedsMapSelectionBasedOnItem && fastTravelMethodByGUID.CatalogueItems != null && fastTravelMethodByGUID.CatalogueItems.Length != 0)
			{
				foreach (ItemObjectRoot allItem in ItemManager.Instance.AllItems)
				{
					if (!fastTravelMethodByGUID.CatalogueItems.Contains(allItem.CatalogueGUID))
					{
						continue;
					}
					list.Add(allItem.InstanceID);
					if (FastTravelIcons.ContainsKey(allItem.InstanceID))
					{
						continue;
					}
					string iD = "";
					if (fastTravelMethodByGUID.ExtractIDFromTextComponentOnItem)
					{
						List<Object> children = allItem.GetChildren<ItemObjectText>();
						if (children != null && children.Count > 0)
						{
							iD = (children[0] as ItemObjectText).Text;
						}
					}
					UITownMapFastTravelButton uITownMapFastTravelButton = Object.Instantiate(UITownMapFastTravelButton, Content.transform);
					uITownMapFastTravelButton.gameObject.SetActive(value: true);
					FastTravelIcons.Add(allItem.InstanceID, uITownMapFastTravelButton);
					uITownMapFastTravelButton.Init(this, fastTravelMethodByGUID, iD, allItem.CubeTransform.LocalPosition);
				}
			}
		}
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, UITownMapFastTravelButton> fastTravelIcon in FastTravelIcons)
		{
			if (!list.Contains(fastTravelIcon.Key))
			{
				list2.Add(fastTravelIcon.Key);
				Object.Destroy(fastTravelIcon.Value.gameObject);
			}
		}
		foreach (int item in list2)
		{
			FastTravelIcons.Remove(item);
		}
	}

	public void AddTemporaryCharacterToDisplay(ulong character)
	{
		if (!_temporaryCharactersToDisplay.Contains(character))
		{
			_temporaryCharactersToDisplay.Add(character);
		}
	}

	public void UpdateLotsIcons()
	{
		List<UITownMapLotIcon> list = new List<UITownMapLotIcon>();
		foreach (UITownMapLotIcon townMapIcon in TownMapIcons)
		{
			if (!townMapIcon.IsValid)
			{
				list.Add(townMapIcon);
				Object.Destroy(townMapIcon.gameObject);
			}
			else if (LotToPunchscale != 0L && LotToPunchscale == townMapIcon.LotGUID)
			{
				townMapIcon.PulseScale.Play();
				LotToPunchscale = 0uL;
			}
		}
		foreach (UITownMapLotIcon item in list)
		{
			TownMapIcons.Remove(item);
		}
	}

	public void Clear()
	{
		ClearLotIcons();
		ClearCharacterIcons();
		ClearFastTravelIcons();
	}

	private void ClearLotIcons()
	{
		foreach (UITownMapLotIcon townMapIcon in TownMapIcons)
		{
			Object.Destroy(townMapIcon.gameObject);
		}
		TownMapIcons.Clear();
		LotToPunchscale = 0uL;
	}

	private void ClearCharacterIcons()
	{
		foreach (KeyValuePair<ulong, UITownMapCharacterIcon> characterIcon in CharacterIcons)
		{
			Object.Destroy(characterIcon.Value.gameObject);
		}
		CharacterIcons.Clear();
	}

	private void ClearFastTravelIcons()
	{
		foreach (KeyValuePair<int, UITownMapFastTravelButton> fastTravelIcon in FastTravelIcons)
		{
			Object.Destroy(fastTravelIcon.Value.gameObject);
		}
		FastTravelIcons.Clear();
	}

	public void CancelFastTravel()
	{
		base.PlayerOwner.Player.TownMapForFastTravelMethod = 0uL;
		base.PlayerOwner.Player.CharacterForFastTravel = 0uL;
		base.PlayerOwner.HybridCamera.FreeCamera.LookTarget.position = base.PlayerOwner.Player.CachedCameraFastTravelLookTarget;
		base.PlayerOwner.HybridCamera.FreeCamera.TargetDistance = base.PlayerOwner.Player.CachedCameraTownMapZoom;
	}
}
