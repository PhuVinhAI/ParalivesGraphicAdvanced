using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MessageInspectorFieldSubmitEvent : ParaMessageSystem<MessageInspectorFieldSubmit>
{
	public override void UpdateMessage(MessageInspectorFieldSubmit message)
	{
		Selectable component = EventSystem.current.currentSelectedGameObject.GetComponent<Selectable>();
		if (!(component == null) && component is ISubmitHandler submitHandler)
		{
			submitHandler.OnSubmit(new BaseEventData(EventSystem.current));
		}
	}
}
