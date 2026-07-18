using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIFieldGameObject : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[Header("References")]
	public RectTransform RectTransform;

	public RectTransform ContentRectTransform;

	public TooltipOpenerSimple TooltipOpener;

	public GameObject ImageHighlighted;

	public GameObject ImageInDrag;

	[Header("Label")]
	public TranslatedText LabelFieldName;

	[Header("User Input Fields")]
	public TMP_InputField InputField1;

	public TMP_InputField InputField2;

	public TMP_InputField InputField3;

	public TMP_InputField InputField4;

	public ParaButton ButtonAction;

	public TextMeshProUGUI ButtonActionLabel;

	public Slider Slider;

	public Toggle Toggle1;

	public Toggle Toggle2;

	public Toggle Toggle3;

	public Toggle Toggle4;

	public ParaToggle ParaToggle1ForPlayersVersion;

	public WidgetAnimationCurveGraphView WidgetAnimationCurveGraphView;

	[Header("Search")]
	public GameObject ButtonSearch;

	public GameObject PanelSearch;

	[Header("Unfold")]
	public ParaButton ButtonUnfold;

	public Image ImageButtonUnfold;

	public Sprite SpriteFolded;

	public Sprite SpriteUnfolded;

	[Header("Delete")]
	public ParaButton ButtonDelete;

	[Header("Add/Remove")]
	public ParaButton ButtonAdd;

	public ParaButton ButtonRemove;

	public GameObject GameObject;

	public bool GameObjectActive = true;

	public UIField UIField { get; set; }

	public void OnButtonUnfoldPressed()
	{
		UIField.OnButtonUnfoldPressed();
	}

	public void OnSetUnfoldPressed(bool isUnfolded)
	{
		UIField.OnSetUnfoldPressed(isUnfolded);
	}

	public void OnButtonDeletePressed()
	{
		UIField.OnButtonDeletePressed();
	}

	public void OnEndEdit()
	{
		UIField.OnEndEdit();
	}

	public void OnSliderValueChanged()
	{
		UIField.OnSliderValueChanged();
	}

	public void OnActionButtonClicked()
	{
		UIField.OnActionButtonClicked();
	}

	public void OnButtonPressedAtIndex(int index)
	{
		UIField.OnButtonPressedAtIndex(index);
	}

	public void OnSearchTextChanged()
	{
		UIField.OnSearchTextChanged();
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && ModManager.Instance.IsMainModBeingEdited)
		{
			UIField.OnDragStarted(eventData.position);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && ModManager.Instance.IsMainModBeingEdited)
		{
			UIField.OnDragging(eventData.position);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && ModManager.Instance.IsMainModBeingEdited)
		{
			UIField.OnDragEnded(eventData.position);
		}
	}
}
