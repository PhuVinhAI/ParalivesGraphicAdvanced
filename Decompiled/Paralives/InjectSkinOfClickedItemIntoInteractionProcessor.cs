using Setting;

public class InjectSkinOfClickedItemIntoInteractionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ulong num = GetItemRoot(outcome, data).CurrentSkinGUID;
		if (outcome.InjectSkinnedSkin)
		{
			Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(num);
			if (skinByGUID != null)
			{
				SkinProperty property = skinByGUID.GetProperty(outcome.SkinPropertyTagToGrabSkinFrom);
				if (property != null)
				{
					num = property.SkinReference;
				}
			}
		}
		data.Interaction.OriginalSkinGUID = num;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.InjectSkinnedSkin)
		{
			if (outcome.SkinPropertyTagToGrabSkinFrom == 0L)
			{
				return "Inject skinned skin [not set] of clicked item into interaction";
			}
			SkinPropertyTag skinPropertyTagByGUID = Settings.Get<Skins>().GetSkinPropertyTagByGUID(outcome.SkinPropertyTagToGrabSkinFrom);
			if (skinPropertyTagByGUID == null)
			{
				return "Inject skinned skin [null] of clicked item into interaction";
			}
			return "Inject skinned skin " + skinPropertyTagByGUID.DisplayName + " of clicked item into interaction";
		}
		return "Inject skin of clicked item into interaction";
	}
}
