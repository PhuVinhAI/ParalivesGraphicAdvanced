using System;
using UnityEngine;
using UnityEngine.UI;

public class UIInspectorPopup : UIWindow
{
	public enum UIInspectorPopupPosition
	{
		Center,
		TopRight
	}

	[Header("References")]
	public UIInspector UIInspector;

	public TranslatedText LabelTitle;

	public RectTransform Panel;

	public Image BlockingPanel;

	private object _objectToInspect;

	private Action _actionOnFieldChanged;

	private Action _actionOnHide;

	private Action _actionOnOk;

	private bool _fieldHasChangedSinceOpened;

	public void Show(object objectToInspect, string popupTitle, Action actionOnFieldChanged = null, Action actionOnHide = null, Action actionOnOk = null, UIInspectorPopupPosition position = UIInspectorPopupPosition.Center, bool hideOnOutsideClick = true, bool doesNotNeedToChangeField = false)
	{
		_objectToInspect = objectToInspect;
		_actionOnFieldChanged = actionOnFieldChanged;
		_actionOnHide = actionOnHide;
		_actionOnOk = actionOnOk;
		_fieldHasChangedSinceOpened = doesNotNeedToChangeField;
		UIInspector.ClearAllComponentVisual();
		UIInspector.ActionUserChangedAField = OnFieldChanged;
		LabelTitle.Key = popupTitle;
		if (position == UIInspectorPopupPosition.Center)
		{
			RectTransform panel = Panel;
			RectTransform panel2 = Panel;
			Vector2 vector = (Panel.pivot = Vector2.one * 0.5f);
			Vector2 anchorMax = (panel2.anchorMin = vector);
			panel.anchorMax = anchorMax;
			Panel.anchoredPosition = Vector2.zero;
		}
		if (position == UIInspectorPopupPosition.TopRight)
		{
			RectTransform panel3 = Panel;
			RectTransform panel4 = Panel;
			Vector2 vector = (Panel.pivot = Vector2.one);
			Vector2 anchorMax = (panel4.anchorMin = vector);
			panel3.anchorMax = anchorMax;
			Panel.anchoredPosition = new Vector2(-25f, -25f);
		}
		BlockingPanel.raycastTarget = hideOnOutsideClick;
		Show();
	}

	private void Update()
	{
		if (base.IsVisible && _objectToInspect != null)
		{
			UIInspector.CreateOrUpdateComponentVisualFromObject(_objectToInspect);
		}
	}

	public void OnOkButtonClicked()
	{
		if (_fieldHasChangedSinceOpened)
		{
			_actionOnHide = null;
			_actionOnOk?.Invoke();
		}
		Hide();
	}

	protected override void OnHidden()
	{
		if (_fieldHasChangedSinceOpened)
		{
			_actionOnHide?.Invoke();
		}
		base.OnHidden();
		_objectToInspect = null;
		_actionOnFieldChanged = null;
		_actionOnHide = null;
		_actionOnOk = null;
		_fieldHasChangedSinceOpened = false;
	}

	private void OnFieldChanged()
	{
		_actionOnFieldChanged?.Invoke();
		_fieldHasChangedSinceOpened = true;
	}
}
