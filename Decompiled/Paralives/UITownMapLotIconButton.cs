using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UITownMapLotIconButton : ParaButton
{
	public UITownMapLotIcon LotIcon;

	public GameObject CharacterListObject;

	public RectTransform ContainerRect;

	public SmallCharacterThumbnailList CharacterList;

	private int _nbCharacters;

	private void Update()
	{
		CharacterListObject.SetActive(base.IsMouseHovered && Settings.Get<TownMap>().EnableDisplayingTowniesInTownMapUI);
		if (!Settings.Get<TownMap>().EnableDisplayingTowniesInTownMapUI || !base.IsMouseHovered)
		{
			return;
		}
		List<AssetCharacter> list = new List<AssetCharacter>();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character != null && character.Data != null && !character.Data.IsDeadOrTakenAway)
			{
				if (character.Data.CurrentTownAutonomyWalkPath.Count == 0 && LotIcon.IsOnLot(character.Data.CurrentTownAutonomyTargetLot))
				{
					list.Add(character);
				}
				else if (character.Data.OnLotPerimeterZone != null && LotIcon.IsOnLot(character.Data.OnLotPerimeterZone.LotGUID))
				{
					list.Add(character);
				}
			}
		}
		CharacterList.UpdateCharacters(list);
		if (list.Count == 0)
		{
			CharacterListObject.SetActive(value: false);
		}
		else if (_nbCharacters != list.Count)
		{
			_nbCharacters = list.Count;
			LayoutRebuilder.ForceRebuildLayoutImmediate(ContainerRect);
		}
	}
}
