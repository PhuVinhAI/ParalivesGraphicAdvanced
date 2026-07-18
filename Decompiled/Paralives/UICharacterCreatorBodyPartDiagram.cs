using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterCreatorBodyPartDiagram : UIWindow
{
	[Header("References")]
	public UIList ClassicSlidersList;

	public UIList HandlesList;

	public Image DiagramImage;

	public RectTransform ContentRectTransform;

	public RectTransform DiagramImageRectTransform;

	public RectTransform DiagramRectTransform;

	public RectTransform HandlesRectTransform;

	public TMP_Dropdown DropdownList;

	public BodyPartDiagram BodyPartDiagram;

	private ulong _currentCharacterGUID;

	private AssetCharacter _character;

	private int _lastDropdownValue;

	private ulong _lastTagHash;

	private void Update()
	{
		BodySliders bodySliders = Settings.Get<BodySliders>();
		Player player = base.PlayerOwner.Player;
		bool flag = player.State == GameStates.CharacterCreator;
		ulong currentCharacterCreatorTagsHash = player.GetCurrentCharacterCreatorTagsHash();
		if (flag)
		{
			if (_currentCharacterGUID != player.GetSelectedCharacterGUID())
			{
				_currentCharacterGUID = player.GetSelectedCharacterGUID();
				if (_currentCharacterGUID == 0L)
				{
					return;
				}
				_character = AssetManager.Instance.GetCharacter(_currentCharacterGUID);
			}
			if (currentCharacterCreatorTagsHash != _lastTagHash && player.CharacterCreatorCurrentTagGUIDs != null)
			{
				_lastTagHash = currentCharacterCreatorTagsHash;
				BodyPartDiagram = null;
				ulong[] characterCreatorCurrentTagGUIDs = player.CharacterCreatorCurrentTagGUIDs;
				foreach (ulong tagGuid in characterCreatorCurrentTagGUIDs)
				{
					BodyPartDiagram = bodySliders.GetBodyPartDiagramByTag(tagGuid);
					if (BodyPartDiagram != null)
					{
						break;
					}
				}
				if (BodyPartDiagram != null)
				{
					int num = BodyPartDiagram.DefaultSelectedIndexInDropdown + 1;
					if (BodyPartDiagram.Handles != null && num < BodyPartDiagram.Handles.Length && num >= 0)
					{
						DropdownList.SetValueWithoutNotify(num);
					}
					else
					{
						DropdownList.SetValueWithoutNotify(0);
					}
					_lastDropdownValue = DropdownList.value;
				}
			}
		}
		UICharacterCreator uICharacterCreator = UI.Get<UICharacterCreator>(player.PlayerIndex);
		bool flag2 = uICharacterCreator.UICharacterName.IsVisible || uICharacterCreator.UIAdvancedPersonality.IsVisible;
		UIEscapeMenu orNull = UI.GetOrNull<UIEscapeMenu>(player.PlayerIndex);
		bool flag3 = !(UI.Get<UICreateCharacterFromGenetics>(player.PlayerIndex) == null) && UI.Get<UICreateCharacterFromGenetics>(player.PlayerIndex).IsVisible;
		base.IsVisible = player.ShowUI && flag && BodyPartDiagram != null && (orNull == null || !orNull.IsVisible) && !flag2 && !flag3;
		if (!base.IsVisible)
		{
			return;
		}
		bool flag4 = true;
		if (HandlesList != null)
		{
			foreach (UIListItemBase currentItem in HandlesList.CurrentItems)
			{
				if ((currentItem as UICharacterCreatorDiagramHandleItem).IsSelected)
				{
					flag4 = false;
					break;
				}
			}
		}
		if (flag4)
		{
			RefreshDiagram();
			RefreshDropdownList();
			RefreshSlidersList();
			RefreshHandlesList();
		}
	}

	private void RefreshDiagram()
	{
		DiagramImage.sprite = AssetManager.Instance.GetSprite(BodyPartDiagram.DiagramTexture);
		float y = (float)DiagramImage.sprite.texture.height * DiagramImageRectTransform.sizeDelta.x / (float)DiagramImage.sprite.texture.width;
		DiagramImageRectTransform.sizeDelta = new Vector2(DiagramImageRectTransform.sizeDelta.x, y);
		DiagramRectTransform.sizeDelta = new Vector2(DiagramImageRectTransform.sizeDelta.x, y);
		HandlesRectTransform.sizeDelta = new Vector2(DiagramImageRectTransform.sizeDelta.x, y);
	}

	private void RefreshDropdownList()
	{
		DropdownList.ClearOptions();
		List<string> list = new List<string>();
		list.Add(TranslationManager.Get("OutfitType_All"));
		BodySliders bodySliders = Settings.Get<BodySliders>();
		DiagramHandle[] handles = BodyPartDiagram.Handles;
		foreach (DiagramHandle diagramHandle in handles)
		{
			BodySlider bodySliderByGUID = bodySliders.GetBodySliderByGUID(diagramHandle.BodySlider);
			list.Add(TranslationManager.Get(bodySliderByGUID.TranslationKey));
		}
		DropdownList.AddOptions(list);
		int num = BodyPartDiagram.DefaultSelectedIndexInDropdown + 1;
		if (_lastDropdownValue >= 0 && _lastDropdownValue < DropdownList.options.Count)
		{
			DropdownList.SetValueWithoutNotify(_lastDropdownValue);
		}
		else if (BodyPartDiagram.Handles != null && num < BodyPartDiagram.Handles.Length && num >= 0)
		{
			DropdownList.SetValueWithoutNotify(num);
		}
		else
		{
			DropdownList.SetValueWithoutNotify(0);
		}
	}

	public void OnDropdownValueChange()
	{
		_lastDropdownValue = DropdownList.value;
		RefreshSlidersList();
	}

	public void RefreshHandlesList()
	{
		for (int i = 0; i < BodyPartDiagram.Handles.Length; i++)
		{
			HandlesList.GetItemAtIndex<UICharacterCreatorDiagramHandleItem>(i).Init(BodyPartDiagram.Handles[i], _character, this, i);
		}
		HandlesList.DeactivateAndPoolAllItemsAtIndexAndAfter(BodyPartDiagram.Handles.Length);
	}

	public void RefreshSlidersList()
	{
		int num = 0;
		for (int i = 0; i < BodyPartDiagram.Handles.Length; i++)
		{
			if (DropdownList.value != 0 && DropdownList.value - 1 != i)
			{
				continue;
			}
			ulong bodySlider = BodyPartDiagram.Handles[i].BodySlider;
			BodySlider bodySliderByGUID = Settings.Get<BodySliders>().GetBodySliderByGUID(bodySlider);
			UlongAndGuid[] xAxis;
			if (bodySliderByGUID.XAxis != null)
			{
				xAxis = bodySliderByGUID.XAxis;
				foreach (UlongAndGuid ulongAndGuid in xAxis)
				{
					DeformationSlider deformationSliderByGUID = Settings.Get<DeformationSliders>().GetDeformationSliderByGUID(ulongAndGuid);
					if (deformationSliderByGUID != null && (deformationSliderByGUID.OnlyApplyIfDeformationIsActive == 0L || CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(_character, deformationSliderByGUID.OnlyApplyIfDeformationIsActive) == 1f))
					{
						ClassicSlidersList.GetItemAtIndex<UIClassicSliderItem>(num).Init(deformationSliderByGUID, _currentCharacterGUID, bodySliderByGUID);
						num++;
					}
				}
			}
			if (bodySliderByGUID.YAxis == null)
			{
				continue;
			}
			xAxis = bodySliderByGUID.YAxis;
			foreach (UlongAndGuid ulongAndGuid2 in xAxis)
			{
				DeformationSlider deformationSliderByGUID2 = Settings.Get<DeformationSliders>().GetDeformationSliderByGUID(ulongAndGuid2);
				if (deformationSliderByGUID2 != null && (deformationSliderByGUID2.OnlyApplyIfDeformationIsActive == 0L || CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(_character, deformationSliderByGUID2.OnlyApplyIfDeformationIsActive) == 1f))
				{
					ClassicSlidersList.GetItemAtIndex<UIClassicSliderItem>(num).Init(deformationSliderByGUID2, _currentCharacterGUID, bodySliderByGUID);
					num++;
				}
			}
		}
		ClassicSlidersList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		LayoutRebuilder.ForceRebuildLayoutImmediate(ContentRectTransform);
	}

	public void UpdateHandleVisibility(bool isPointerDown, int indexOfSelectedHandle)
	{
		foreach (UIListItemBase currentItem in HandlesList.CurrentItems)
		{
			UICharacterCreatorDiagramHandleItem obj = currentItem as UICharacterCreatorDiagramHandleItem;
			bool flag = obj.HandleIndex == indexOfSelectedHandle || !isPointerDown;
			obj.HandleButton.enabled = flag;
			obj.HandleIcon.enabled = flag;
		}
	}

	public void ForceChangeDropdownValue(int value)
	{
		DropdownList.SetValueWithoutNotify(value);
		_lastDropdownValue = value;
		RefreshSlidersList();
	}

	protected override void OnHide()
	{
		_currentCharacterGUID = 0uL;
		_character = null;
		_lastDropdownValue = 0;
		_lastTagHash = 0uL;
		ClassicSlidersList.DeactivateAndPoolAllItems();
		HandlesList.DeactivateAndPoolAllItems();
	}
}
