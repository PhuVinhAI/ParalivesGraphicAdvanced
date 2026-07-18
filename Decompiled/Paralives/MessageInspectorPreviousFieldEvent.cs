using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MessageInspectorPreviousFieldEvent : ParaMessageSystem<MessageInspectorPreviousField>
{
	public override void UpdateMessage(MessageInspectorPreviousField message)
	{
		Selectable component = EventSystem.current.currentSelectedGameObject.GetComponent<Selectable>();
		if (!(component == null))
		{
			Selectable selectable = component.FindSelectableOnUp();
			if (!(selectable == null))
			{
				EventSystem.current.SetSelectedGameObject(selectable.gameObject);
			}
		}
	}
}
