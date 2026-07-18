using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPrefabEditorHierarchyItem : MonoBehaviour
{
	public RectTransform Container;

	public Image PanelBackground;

	public TextMeshProUGUI LabelName;

	public TMP_InputField InputFieldName;

	public Color ColorDefault;

	public Color ColorHovered;

	public Color ColorSelected;

	public Color ColorSelectedHovered;

	public GameObject ImageHoveredParent;

	public UIPrefabEditorHierarchy UIPrefabEditorHierarchy;

	public UIContainer Buttons;

	private float _lastDownTime;

	private float _lastClickTime;

	public GameObject ItemObject { get; set; }

	public bool InEditNameMode { get; set; }

	public bool IsPressed { get; set; }

	public bool IsBeingDragged { get; set; }

	public bool IsHovered { get; set; }

	public bool IsRoot { get; set; }

	public void OnDown()
	{
		_lastDownTime = Time.unscaledTime;
		IsPressed = true;
	}

	public void OnUp()
	{
		IsPressed = false;
		if (IsBeingDragged)
		{
			IsBeingDragged = false;
			UIPrefabEditorHierarchy.ParentHierarchyItem(this);
		}
	}

	public void PointerIn()
	{
		IsHovered = true;
		if (!IsRoot)
		{
			Buttons.IsVisible = true;
		}
	}

	public void PointerOut()
	{
		IsHovered = false;
		Buttons.IsVisible = false;
		if (IsPressed)
		{
			IsBeingDragged = true;
		}
	}

	public void OnClicked()
	{
		if (ItemManager.Instance.ItemInEdition == ItemObject)
		{
			if (InputManager.ControlOrCommand)
			{
				ItemManager.Instance.ItemInEdition = null;
			}
			else if (Time.unscaledTime - _lastClickTime > 0.4f && Time.unscaledTime - _lastDownTime < 0.4f)
			{
				InputFieldName.text = LabelName.text;
				InEditNameMode = true;
			}
		}
		else
		{
			if (!InputManager.ControlOrCommand)
			{
				ItemManager.Instance.ItemInEdition = null;
			}
			ItemManager.Instance.ItemInEdition = ItemObject;
		}
		_lastClickTime = Time.unscaledTime;
	}

	public void OnEndEditName()
	{
		InEditNameMode = false;
		ItemObject.name = InputFieldName.text;
	}

	public void OnDelete()
	{
		UI.Get<UIPrompt>(0).ShowOkCancel("UIPrompt_DeleteItem", "UIPrompt_DeleteItemWarning", delegate
		{
			SystemManager.Instance.RegisterMessage(new MessageDeletePrefabEditorObject
			{
				PlayerIndex = 0,
				ItemToDelete = ItemObject
			});
		}, defaultIsOK: true, null, 0uL, 0uL);
	}

	public void OnDuplicate()
	{
		SystemManager.Instance.RegisterMessage(new MessageDuplicatePrefabEditorObject
		{
			PlayerIndex = 0,
			ItemToDuplicate = ItemObject
		});
	}
}
