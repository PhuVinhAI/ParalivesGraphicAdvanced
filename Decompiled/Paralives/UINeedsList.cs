using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UINeedsList : MonoBehaviour
{
	public UIList NeedList;

	private int _previousNbNeeds = -1;

	public void UpdateNeeds(bool vertical = false)
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharactersGUID[0]);
		if (character == null || character.Data == null)
		{
			return;
		}
		Needs needs = Settings.Get<Needs>();
		NeedManager instance = NeedManager.Instance;
		int num = 0;
		Need[] allNeeds = needs.AllNeeds;
		foreach (Need need in allNeeds)
		{
			if (!need.Enabled || need.ShowVertically != vertical || (need.ShowOnlyWhenCritical && !instance.IsNeedCritical(need.GUID, character)) || (need.ShowWhenNotFull && instance.GetNeedValue(need.GUID, character) >= (float)need.MaxCap))
			{
				continue;
			}
			var (value, flag, statusEffectMaskingTypes, greyedOutByStatusEffectGUID) = instance.GetNeedValueForUI(need.GUID, character);
			if ((flag && statusEffectMaskingTypes == StatusEffectMaskingTypes.DisableAndHide) || !instance.IsNeedActive(need, character))
			{
				continue;
			}
			float needCap = instance.GetNeedCap(need.GUID, character);
			bool isRelieving = instance.IsRelieving(need.GUID, character);
			List<StatusEffectReturnValues> statusEffectLogicsAndDurationsByEffectType = StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.NeedCapChange, need.GUID, character);
			List<AssetCharacterOfferedWant> list = new List<AssetCharacterOfferedWant>();
			foreach (AssetCharacterOfferedWant offeredWant in character.Data.OfferedWants)
			{
				if (offeredWant.NeedGUID == need.GUID)
				{
					list.Add(offeredWant);
				}
			}
			NeedList.GetOrReplaceItemAtIndex<UINeedsItem>(num).InitializeNeed(character, need, value, needCap, isRelieving, needs, greyedOutByStatusEffectGUID, statusEffectLogicsAndDurationsByEffectType, list);
			num++;
		}
		NeedList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		if (_previousNbNeeds != num)
		{
			_previousNbNeeds = num;
			RectTransform[] componentsInChildren = UI.Get<UIThoughts>(0).GetComponentsInChildren<RectTransform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i]);
			}
		}
	}
}
