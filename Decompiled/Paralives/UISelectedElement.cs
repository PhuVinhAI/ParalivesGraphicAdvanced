using UnityEngine;

public class UISelectedElement
{
	public UISelectedElementType ElementType;

	public ulong ButtonSpriteGUID;

	public RectTransform ButtonRect;

	public string TooltipTranslationKey;

	public string ButtonText;

	public virtual bool HasDelegate()
	{
		return false;
	}

	public virtual void ElementInteraction(int playerIndex)
	{
	}

	public virtual void ElementInteraction(int playerIndex, int index)
	{
	}
}
