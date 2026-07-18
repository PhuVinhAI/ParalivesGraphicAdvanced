using Setting;

public class UIOccupationsTaskItem : UIListItemBase
{
	public TranslatedText Label;

	public ulong WantGUID { get; private set; }

	public void Refresh(AssetCharacterWantData wantData, float TimeToFinish)
	{
		WantGUID = wantData.WantGUID;
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(wantData.WantGUID);
		string elapsedTimeFromMinutes = FormatService.GetElapsedTimeFromMinutes(wantData.Timestamp + TimeToFinish - ParaTime.TotalMinutes);
		Label.SetParameters(WantsManager.Instance.GetWantFullName(wantByGUID, wantData), elapsedTimeFromMinutes);
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(WantGUID, "Want");
	}
}
