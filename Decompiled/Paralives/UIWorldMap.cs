using UnityEngine;
using UnityEngine.EventSystems;

public class UIWorldMap : UIWindow
{
	[Header("References")]
	public UIList ItemList;

	public Transform ButtonCreateTown;

	protected override void OnShow()
	{
		ItemList.DeactivateAndPoolAllItems();
		(AssetData[], int) assetsOfTypeInPackage = AssetManager.Instance.GetAssetsOfTypeInPackage<AssetTown>(ModManager.Instance.MySavedGamesMod.GUID);
		for (int i = 0; i < assetsOfTypeInPackage.Item2; i++)
		{
			AssetTown town = (AssetTown)assetsOfTypeInPackage.Item1[i];
			AddItem(town);
		}
		ButtonCreateTown.SetAsLastSibling();
	}

	public void AddItem(AssetTown town)
	{
		ItemList.CreateItem<UIWorldMapItem>().Init(this, town);
	}

	public void LoadTown(ulong townGUID)
	{
		TownManager.Instance.LoadTown(townGUID);
		Hide();
	}

	public void CreateNewTown()
	{
		UI.Get<UIForm>().Show("UIWorldMap_NewTownTitle", new UIFormItemData
		{
			LabelKey = "UIWorldMap_NewTownLabel",
			InputFieldText = TranslationManager.Get("UIWorldMap_NewTownDefaultName"),
			CharacterLimit = 80,
			SetAction = OnNewTownNameSelected
		});
	}

	private void OnNewTownNameSelected(int field, string townName)
	{
		EventSystem.current.SetSelectedGameObject(null);
		TownManager.Instance.CreateNewEmptyTown(townName);
		Hide();
	}

	protected override void OnHide()
	{
		ItemList.DeactivateAndPoolAllItems();
	}

	public override void Back()
	{
		Hide();
	}
}
