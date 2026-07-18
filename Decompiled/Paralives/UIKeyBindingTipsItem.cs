using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIKeyBindingTipsItem : UIListItemBase
{
	public TranslatedText LabelActionName;

	public TextMeshProUGUI LabelKeybinding;

	public RectTransform[] ContentSizeFittersToRefresh;

	public void Init(UIKeyBindingTips uiKeyBindingTips, BindingTipItemData data)
	{
		RectTransform[] contentSizeFittersToRefresh = ContentSizeFittersToRefresh;
		for (int i = 0; i < contentSizeFittersToRefresh.Length; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(contentSizeFittersToRefresh[i]);
		}
		if (LabelActionName.Key == data.TranslationKey)
		{
			return;
		}
		LabelActionName.Key = data.TranslationKey;
		string inputActionNameOrSpriteName = data.InputActionNameOrSpriteName;
		InputAction inputAction = PlayerManager.Instance.GetHybridPlayer(uiKeyBindingTips.PlayerOwnerIndex).PlayerInput.actions.FindAction(data.InputActionNameOrSpriteName);
		string text = "";
		if (inputAction != null)
		{
			int num = -1;
			int num2 = 0;
			bool flag = true;
			do
			{
				int bindingIndex = KeyRebindingManager.GetBindingIndex(inputAction, isGamepad: false, num2, showError: false);
				num2++;
				if (bindingIndex == -1)
				{
					flag = false;
				}
				else
				{
					num = bindingIndex;
				}
			}
			while (flag);
			if (num != -1 && inputAction != null)
			{
				if (inputAction.bindings[num].path == "OneModifier" || inputAction.bindings[num].path == "TwoModifiers")
				{
					for (int j = 1; j < inputAction.bindings.Count; j++)
					{
						InputBinding inputBinding = inputAction.bindings[j];
						string text2 = ((inputBinding.overridePath != null && inputBinding.overridePath.Length > 0) ? inputBinding.overridePath : inputBinding.path);
						if (!text2.Contains("Modifier"))
						{
							text2 = CleanPath(text2);
							text = ((text2.Contains("alt") || text2.Contains("shift") || text2.Contains("ctrl")) ? (AddSpriteText(text2) + text) : (text + AddSpriteText(text2)));
						}
					}
				}
				else
				{
					InputBinding inputBinding2 = inputAction.bindings[num];
					inputActionNameOrSpriteName = ((inputBinding2.overridePath == null || inputBinding2.overridePath.Length <= 0) ? inputBinding2.path : inputBinding2.overridePath);
					inputActionNameOrSpriteName = CleanPath(inputActionNameOrSpriteName);
					text = AddSpriteText(inputActionNameOrSpriteName);
				}
			}
		}
		else
		{
			text = AddSpriteText(inputActionNameOrSpriteName);
		}
		LabelKeybinding.text = text;
	}

	private string AddSpriteText(string path)
	{
		if (HybridReferences.Instance.KeybindingSpriteAtlas.GetSpriteIndexFromName(path) == -1)
		{
			return "<size=55%>[" + path + "]</size>";
		}
		return "<sprite=\"KeyboardAndMouseSprites\" name=\"" + path + "\">";
	}

	private string CleanPath(string path)
	{
		path = path.Replace("<Keyboard>", "");
		path = path.Replace("/", "");
		path = path.Replace("#", "");
		path = path.Replace("(", "");
		path = path.Replace(")", "");
		path = path.ToLower();
		return path;
	}
}
