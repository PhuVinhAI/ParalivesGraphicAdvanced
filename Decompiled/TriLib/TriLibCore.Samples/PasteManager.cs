using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TriLibCore.Samples;

public class PasteManager : MonoBehaviour
{
	public static PasteManager Instance { get; private set; }

	public static void CheckInstance()
	{
		if (Instance == null)
		{
			Instance = new GameObject("PasteManager").AddComponent<PasteManager>();
		}
	}

	public void Paste(string value)
	{
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (currentSelectedGameObject != null)
		{
			InputField componentInChildren = currentSelectedGameObject.GetComponentInChildren<InputField>();
			if (componentInChildren != null)
			{
				string text = componentInChildren.text.Substring(0, componentInChildren.selectionAnchorPosition) + value + componentInChildren.text.Substring(componentInChildren.selectionFocusPosition);
				componentInChildren.text = text;
			}
		}
	}
}
