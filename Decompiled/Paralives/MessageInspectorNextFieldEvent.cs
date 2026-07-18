using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MessageInspectorNextFieldEvent : ParaMessageSystem<MessageInspectorNextField>
{
	public override void UpdateMessage(MessageInspectorNextField message)
	{
		Selectable component = EventSystem.current.currentSelectedGameObject.GetComponent<Selectable>();
		if (!(component == null))
		{
			Selectable selectable = component.FindSelectableOnDown();
			if (!(selectable == null))
			{
				EventSystem.current.SetSelectedGameObject(selectable.gameObject);
			}
		}
	}
}
