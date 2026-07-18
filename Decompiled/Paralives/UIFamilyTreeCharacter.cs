using System.Collections.Generic;
using UnityEngine;

public class UIFamilyTreeCharacter : UIWindow
{
	public RectTransform FamilyTreePanel;

	public UIList UIListCharacterItems;

	public UIList UIListLines;

	public float MinHorizontalSpaceBetweenCharacters;

	private float _characterItemWidth;

	private float _characterItemHeight;

	private float _rowHeight;

	private DescendantFamilyTreeStructure _familyTree;

	private ulong _selectedCharacter;

	public void Init()
	{
		Update();
	}

	private void Update()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[0].GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			Hide();
		}
		else if (_selectedCharacter != selectedCharacterGUID)
		{
			_selectedCharacter = selectedCharacterGUID;
			UIListCharacterItems.DeactivateAndPoolAllItems();
			UIListLines.DeactivateAndPoolAllItems();
			List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
			_familyTree = new DescendantFamilyTreeStructure();
			_familyTree.InitializeTree(selectedCharacterGUID, characters.ToArray());
			UIRelationshipsCharacter uIRelationshipsCharacter = UIListCharacterItems.CreateItem<UIRelationshipsCharacter>();
			RectTransform component = uIRelationshipsCharacter.GetComponent<RectTransform>();
			_characterItemWidth = component.rect.width;
			_characterItemHeight = component.rect.height;
			_rowHeight = FamilyTreePanel.rect.height / (float)_familyTree.RowCount;
			float x = FamilyTreePanel.rect.width / 2f;
			float y = 0f - ((float)_familyTree.RowOfCenteredCharacter * _rowHeight + _rowHeight / 2f);
			AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
			uIRelationshipsCharacter.Init(character);
			component.anchoredPosition = new Vector2(x, y);
			uIRelationshipsCharacter.gameObject.SetActive(value: true);
			(ulong, Vector2)[] parents = new(ulong, Vector2)[1] { (selectedCharacterGUID, new Vector2(x, y)) };
			DrawLineOfChildren(parents);
		}
	}

	public void DrawLineOfChildren((ulong parentGUID, Vector2 position)[] parents, int currentRow = 1)
	{
		List<FamilyTreeSiblingGroup> list = new List<FamilyTreeSiblingGroup>();
		for (int i = 0; i < parents.Length; i++)
		{
			(ulong, Vector2) tuple = parents[i];
			List<ulong> list2 = new List<ulong>();
			foreach (var verticalLink in _familyTree.VerticalLinks)
			{
				if (verticalLink.from == tuple.Item1)
				{
					list2.Add(verticalLink.to);
				}
			}
			if (list2.Count != 0)
			{
				list.Add(new FamilyTreeSiblingGroup
				{
					CenterX = tuple.Item2.x,
					ParentPosition = tuple.Item2,
					Children = list2.ToArray(),
					MinWidth = (float)list2.Count * _characterItemWidth + (float)(list2.Count - 1) * MinHorizontalSpaceBetweenCharacters
				});
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		List<(ulong, Vector2)> list3 = new List<(ulong, Vector2)>();
		foreach (FamilyTreeSiblingGroup item in list)
		{
			for (int j = 0; j < item.Children.Length; j++)
			{
				ulong num = item.Children[j];
				float y = 0f - ((float)currentRow * _rowHeight + _rowHeight / 2f);
				float x = item.CenterX - item.MinWidth / 2f + (float)j * (MinHorizontalSpaceBetweenCharacters + _characterItemWidth) + _characterItemWidth / 2f;
				UIRelationshipsCharacter uIRelationshipsCharacter = UIListCharacterItems.CreateItem<UIRelationshipsCharacter>();
				AssetCharacter character = AssetManager.Instance.GetCharacter(num);
				uIRelationshipsCharacter.Init(character);
				uIRelationshipsCharacter.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
				uIRelationshipsCharacter.gameObject.SetActive(value: true);
				list3.Add((num, new Vector2(x, y)));
				DrawLineFromParents(new Vector2(x, y), item);
			}
		}
		DrawLineOfChildren(list3.ToArray(), currentRow + 1);
	}

	private void DrawLineFromParents(Vector2 childPosition, FamilyTreeSiblingGroup siblingGroup)
	{
		Vector2 parentPosition = siblingGroup.ParentPosition;
		float num = Mathf.Abs(childPosition.y - parentPosition.y) - _characterItemWidth;
		float num2 = Mathf.Abs(childPosition.x - parentPosition.x);
		float num3 = 57.29578f * Mathf.Asin(num2 / num);
		num3 = ((parentPosition.x < childPosition.x) ? (0f - num3) : num3);
		UIFamilyTreeLineItem uIFamilyTreeLineItem = UIListLines.CreateItem<UIFamilyTreeLineItem>();
		Vector2 a = new Vector2(parentPosition.x, parentPosition.y - _characterItemHeight / 2f);
		Vector2 b = new Vector2(childPosition.x, childPosition.y + _characterItemHeight / 2f);
		float x = Vector2.Distance(a, b);
		float x2 = parentPosition.x + (parentPosition.x - childPosition.x) / 2f;
		float y = parentPosition.y - (parentPosition.y - childPosition.y) / 2f;
		RectTransform component = uIFamilyTreeLineItem.GetComponent<RectTransform>();
		component.anchoredPosition = new Vector3(x2, y);
		component.rotation = Quaternion.Euler(new Vector3(0f, 0f, 90f + num3));
		component.sizeDelta = new Vector2(x, component.sizeDelta.y);
		uIFamilyTreeLineItem.gameObject.SetActive(value: true);
	}

	public override void Hide()
	{
		base.Hide();
	}

	public override void Back()
	{
		Hide();
	}
}
