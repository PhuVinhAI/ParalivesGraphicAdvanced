using Setting;

public class ChangeItemSkinEvent : ParaMessageSystem<MessageChangeItemSkin>
{
	public override void UpdateMessage(MessageChangeItemSkin message)
	{
		ItemObjectRoot itemSelected = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player.ItemSelected;
		if (!(itemSelected == null) && message.Skin != null)
		{
			ItemManager.Instance.ProcessStateEffectRule(itemSelected, new StateEffectRule
			{
				State = 7851249576455576044uL,
				StateEffect = StateRuleEffect.SetValue,
				Value = 1f
			});
			itemSelected.SetupSkin(message.Skin);
		}
	}
}
