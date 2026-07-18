using System;
using System.Collections.Generic;
using System.Text;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class AssetPrefabUtils
{
	public static Dictionary<ulong, GameObject> CurrentlyDeserializedGameObjects = new Dictionary<ulong, GameObject>();

	private static Dictionary<string, bool[]> _bools = new Dictionary<string, bool[]>();

	private static Dictionary<string, float[]> _floats = new Dictionary<string, float[]>();

	public static (string, GameObject) Create(Transform parent)
	{
		bool num = parent == null;
		string name = (num ? "Root" : "Child");
		float num2 = (num ? 0f : 0.5f);
		float num3 = (num ? 0f : 0.5f);
		GameObject gameObject = new GameObject();
		if (num)
		{
			gameObject.AddComponent<ItemObjectRoot>();
		}
		else
		{
			gameObject.transform.SetParent(parent);
		}
		ItemObject itemObject = gameObject.AddComponent<ItemObject>();
		if (!num)
		{
			itemObject.Root = gameObject.GetComponentInParent<ItemObjectRoot>();
		}
		itemObject.GUID = AssetManager.GetNewGUID();
		ItemCubeTransform itemCubeTransform = gameObject.AddComponent<ItemCubeTransform>();
		itemCubeTransform.Item = itemObject;
		itemCubeTransform.MinAnchor = new Vector3(num2, num2, num2);
		itemCubeTransform.MaxAnchor = new Vector3(num3, num3, num3);
		itemCubeTransform.Size = Vector3.one;
		itemCubeTransform.Pivot = Vector3.one * 0.5f;
		itemCubeTransform.LocalScale = Vector3.one;
		gameObject.name = name;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		return (Serialize(gameObject), gameObject);
	}

	public static string CreateNewDefaultAndDestroy()
	{
		(string, GameObject) tuple = Create(null);
		UnityEngine.Object.Destroy(tuple.Item2);
		return tuple.Item1;
	}

	public static string Serialize(GameObject toSave)
	{
		return Serialize(new List<GameObject> { toSave });
	}

	public static string Serialize(List<GameObject> toSave)
	{
		toSave.Sort((GameObject a, GameObject b) => a.GetComponent<ItemObject>().GUID.CompareTo(b.GetComponent<ItemObject>().GUID));
		StringBuilder stringBuilder = new StringBuilder();
		for (int num = 0; num < toSave.Count; num++)
		{
			GameObject gameObject = toSave[num];
			gameObject.GetComponent<ItemObject>().SerializeComponentData(stringBuilder);
			Component[] components = gameObject.GetComponents(typeof(ItemObjectComponent));
			for (int num2 = 0; num2 < components.Length; num2++)
			{
				if (components[num2].GetType() != typeof(ItemObject))
				{
					((ItemObjectComponent)components[num2]).SerializeComponentData(stringBuilder);
				}
			}
			stringBuilder.AppendLine("---");
		}
		return stringBuilder.ToString();
	}

	public static GameObject Deserialize((string, string)[] splitLines, bool forEdition, bool isNestedPrefab, ulong catalogueGUID)
	{
		CurrentlyDeserializedGameObjects = new Dictionary<ulong, GameObject>();
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		ItemObject item = null;
		List<(string, string)> list = new List<(string, string)>();
		for (int i = 0; i < splitLines.Length; i++)
		{
			(string, string) tuple = splitLines[i];
			if (tuple.Item1 == "ItemObject")
			{
				ulong.TryParse(tuple.Item2, out var result);
				CurrentlyDeserializedGameObjects.Add(result, new GameObject());
			}
		}
		for (int j = 0; j < splitLines.Length; j++)
		{
			(string, string) tuple2 = splitLines[j];
			if (tuple2.Item1.Length == 0)
			{
				continue;
			}
			if (tuple2.Item1 == "ItemObject")
			{
				ulong.TryParse(tuple2.Item2, out var result2);
				gameObject2 = CurrentlyDeserializedGameObjects[result2];
			}
			if (tuple2.Item1 == "---" || tuple2.Item1[0] == ' ')
			{
				continue;
			}
			var (text, _) = tuple2;
			if (text == "ItemObjectRoot")
			{
				gameObject = gameObject2;
			}
			Component component = gameObject2.AddComponent(Type.GetType(text + ", Paralives"));
			if (text == "ItemObject")
			{
				item = (ItemObject)component;
			}
			list.Clear();
			for (int k = j; k < splitLines.Length; k++)
			{
				if (k > j && splitLines[k].Item1[0] != ' ')
				{
					j = k - 1;
					k = splitLines.Length;
				}
				else
				{
					list.Add((splitLines[k].Item1, splitLines[k].Item2));
				}
			}
			((ItemObjectComponent)component).Item = item;
			((ItemObjectComponent)component).DeserializeComponentData(list);
		}
		if (!isNestedPrefab)
		{
			FinishDeserializingObject(gameObject, forEdition, catalogueGUID);
		}
		return gameObject;
	}

	public static T Parse<T>(string toParse)
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle == typeof(Vector3))
		{
			float[] floatArray = GetFloatArray(toParse);
			return (T)(object)new Vector3(floatArray[0], floatArray[1], floatArray[2]);
		}
		if (typeFromHandle == typeof(Vector2))
		{
			float[] floatArray2 = GetFloatArray(toParse);
			return (T)(object)new Vector2(floatArray2[0], floatArray2[1]);
		}
		if (typeFromHandle == typeof(Color))
		{
			float[] floatArray3 = GetFloatArray(toParse);
			return (T)(object)new Color(floatArray3[0], floatArray3[1], floatArray3[2], floatArray3[3]);
		}
		if (typeFromHandle == typeof(bool3))
		{
			bool[] boolArray = GetBoolArray(toParse);
			return (T)(object)new bool3(boolArray[0], boolArray[1], boolArray[2]);
		}
		if (typeFromHandle == typeof(quaternion))
		{
			float[] floatArray4 = GetFloatArray(toParse);
			return (T)(object)new quaternion(floatArray4[0], floatArray4[1], floatArray4[2], floatArray4[3]);
		}
		return (T)Convert.ChangeType(toParse, typeFromHandle);
	}

	private static bool[] GetBoolArray(string toConvert)
	{
		if (_bools.ContainsKey(toConvert))
		{
			return _bools[toConvert];
		}
		string[] array = GetArray(toConvert);
		bool[] array2 = new bool[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = array[i].Contains("True");
		}
		_bools.Add(toConvert, array2);
		return array2;
	}

	private static float[] GetFloatArray(string toConvert)
	{
		if (_floats.ContainsKey(toConvert))
		{
			return _floats[toConvert];
		}
		string[] array = GetArray(toConvert);
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			float.TryParse(array[i].Replace("f", ""), out var result);
			array2[i] = result;
		}
		_floats.Add(toConvert, array2);
		return array2;
	}

	private static string[] GetArray(string toConvert)
	{
		toConvert = toConvert.Split('(')[1];
		toConvert = toConvert.Split(')')[0];
		return toConvert.Split(',');
	}

	private static void FinishDeserializingObject(GameObject rootObject, bool forEdition, ulong catalogueGUID)
	{
		ItemObjectRoot component = rootObject.GetComponent<ItemObjectRoot>();
		component.CubeTransform = component.GetComponent<ItemCubeTransform>();
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(catalogueGUID);
		ItemManager instance = ItemManager.Instance;
		if (!forEdition)
		{
			itemByGUID?.SpawnNestedPrefabs(component);
			ItemNestedPrefabSpawner[] componentsInChildren = rootObject.GetComponentsInChildren<ItemNestedPrefabSpawner>();
			foreach (ItemNestedPrefabSpawner itemNestedPrefabSpawner in componentsInChildren)
			{
				ItemManager.Instance.SetupNestedGameObject(component, itemNestedPrefabSpawner.transform, itemNestedPrefabSpawner.Prefab);
			}
		}
		foreach (ItemObject child in component.GetChildren<ItemObject>())
		{
			child.Root = component;
			child.CubeTransform = child.GetComponent<ItemCubeTransform>();
		}
		foreach (ItemMeshReference child2 in component.GetChildren<ItemMeshReference>())
		{
			child2.SetMesh(component.MeshReferences[child2.Item.GUID].AssetMesh);
			child2.DefaultPadding = component.MeshReferences[child2.Item.GUID].CurrentPadding;
			child2.AddRaycastTarget(forEdition);
			child2.SetShadowCastingMode();
			instance.DirtyMeshes.Add(child2);
			if (child2.GetComponent<ItemObjectMirror>() == null && child2.GetComponent<ItemObjectPicture>() == null)
			{
				instance.DirtyMaterials.Add(child2);
			}
		}
		foreach (ItemObjectPicture child3 in component.GetChildren<ItemObjectPicture>())
		{
			child3.AssetPicture = component.ItemPictures[child3.Item.GUID].AssetPicture;
			child3.IsFitted = component.ItemPictures[child3.Item.GUID].IsFitted;
			instance.DirtyPictures.Add(child3);
		}
		foreach (ItemObjectText child4 in component.GetChildren<ItemObjectText>())
		{
			child4.SetText(component.ItemTexts[child4.Item.GUID].Value);
			instance.DirtyTexts.Add(child4);
		}
		foreach (ItemCubeTransform child5 in component.GetChildren<ItemCubeTransform>())
		{
			instance.DirtyCubeTransforms.Add(child5);
			instance.DirtySizes.Add(child5);
		}
		foreach (ItemObjectLight child6 in component.GetChildren<ItemObjectLight>())
		{
			child6.Refresh();
		}
		instance.DirtyVisibilities.Add(component);
		foreach (ItemStateValue defaultStateValue in component.DefaultStateValues)
		{
			component.StateValues.Add(defaultStateValue.State, defaultStateValue.DefaultValue);
		}
		if (forEdition)
		{
			foreach (ulong key in component.StateValues.Keys)
			{
				instance.DirtyStates.AddUnique((component, key, ItemStateEvent.OnEnter, 0f, true, true));
			}
			instance.ItemInEditionDirtyFrames = 2;
			instance.ItemInEditionRoot = component;
			instance.ItemInEdition = rootObject;
			component.InstanceID = 1;
			if (itemByGUID != null)
			{
				instance.ItemInEditionRoot.DefaultSwatchGroup = itemByGUID.SwatchGroup;
				instance.ItemInEditionRoot.DefaultSwatchGUID = itemByGUID.DefaultSwatch;
				instance.ItemInEditionRoot.Colors = SwatchManager.Instance.GetColorsForObject(itemByGUID.SwatchGroup, itemByGUID.DefaultSwatch);
			}
		}
		if (itemByGUID != null)
		{
			component.CannotBatch = itemByGUID.CannotBatch;
		}
	}

	public static void FinishItemCreation(GameObject rootObject, ulong itemGUID)
	{
		ItemObjectRoot component = rootObject.GetComponent<ItemObjectRoot>();
		ItemManager instance = ItemManager.Instance;
		foreach (ItemObject child in component.GetChildren<ItemObject>())
		{
			child.CubeTransform = child.GetComponent<ItemCubeTransform>();
			ItemMeshReference component2 = child.GetComponent<ItemMeshReference>();
			ItemObjectText component3 = child.GetComponent<ItemObjectText>();
			ItemObjectPicture component4 = child.GetComponent<ItemObjectPicture>();
			ItemObjectLight component5 = child.GetComponent<ItemObjectLight>();
			if (component5 != null)
			{
				component5.Refresh();
			}
			if (component3 != null)
			{
				component3.SetText(component.ItemTexts[child.GUID].Value);
				component3.RefreshAutoSize();
				component3.RefreshSize();
			}
			if (component2 != null)
			{
				component2.SetMesh(component.MeshReferences[child.GUID].AssetMesh);
				component2.DefaultPadding = component.MeshReferences[child.GUID].CurrentPadding;
			}
			if (component4 != null)
			{
				component4.AssetPicture = component.ItemPictures[child.GUID].AssetPicture;
				component4.IsFitted = component.ItemPictures[child.GUID].IsFitted;
			}
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemGUID);
		ulong swatchGroup = component.DefaultSwatchGroup;
		if (itemByGUID != null)
		{
			rootObject.name = itemByGUID.DisplayName;
			if (itemByGUID.AlwaysVisibleOnWalls)
			{
				component.AlwaysVisibleOnWalls = true;
			}
			if (itemByGUID.RenderAsWall)
			{
				component.RenderAsWall = true;
				instance.ItemsRenderingAsWalls.Add(component);
			}
			if (itemByGUID.SwatchGroup != 0L)
			{
				swatchGroup = itemByGUID.SwatchGroup;
			}
			if (component.Colors == null)
			{
				Swatch swatchForObject = SwatchManager.Instance.GetSwatchForObject(swatchGroup, itemByGUID.DefaultSwatch);
				if (swatchForObject != null)
				{
					component.Colors = swatchForObject.GetColors();
				}
			}
			component.OverrideInteractionsOnImpostor = itemByGUID.OverrideImpostorInteractions;
		}
		foreach (ItemObjectLight child2 in component.GetChildren<ItemObjectLight>())
		{
			if (child2.LightColorMethod == LightColorMethod.BySwatch)
			{
				if (component.Colors == null || component.Colors.Length == 0)
				{
					child2.Light.color = Color.cyan;
				}
				else
				{
					child2.Light.color = component.Colors[component.Colors.Length - 1];
				}
			}
		}
		instance.AllItems.Add(component);
	}
}
