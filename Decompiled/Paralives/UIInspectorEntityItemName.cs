using TMPro;
using UnityEngine;

public class UIInspectorEntityItemName : MonoBehaviour
{
	public UIInspector UIInspector;

	public TMP_InputField InputName;

	public void OnEndEdit()
	{
		if (!(UIInspector.SelectedObject == null))
		{
			UIInspector.SelectedObject.name = InputName.text;
		}
	}
}
