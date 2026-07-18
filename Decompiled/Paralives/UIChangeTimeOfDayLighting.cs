using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIChangeTimeOfDayLighting : UIContainer
{
	[Header("References")]
	public Slider SliderTimeOfDay;

	public TextMeshProUGUI LabelCurrentTime;

	public UIList UIListSnapLines;

	private void Update()
	{
		if (base.IsVisible)
		{
			Astronomy astronomy = Settings.Get<Astronomy>();
			float num = (UpdateStarOrbit.DebugTimeOfDay ? UpdateStarOrbit.DebugTimeOfDayInMinutes : ParaTime.MinutesOfDay);
			SliderTimeOfDay.SetValueWithoutNotify(num / 1440f);
			LabelCurrentTime.text = FormatService.GetTimeOfDay(num, Settings.Get<GeneralOptions>().Hour24Mode);
			int num2 = (astronomy.SnapToTimeIntervals ? Mathf.RoundToInt(24f / (astronomy.TimeInterval / 60f)) : 0);
			for (int i = 0; i < num2; i++)
			{
				UIListSnapLines.GetItemAtIndex<UIListItemBase>(i);
			}
			UIListSnapLines.DeactivateAndPoolAllItemsAtIndexAndAfter(num2);
			Player player = PlayerManager.Instance.HybridPlayer1.Player;
			if (player.State == GameStates.LiveMode || player.State == GameStates.CharacterCreator)
			{
				Hide();
			}
		}
	}

	public void OnTimeChanged()
	{
		Astronomy astronomy = Settings.Get<Astronomy>();
		UpdateStarOrbit.DebugTimeOfDay = true;
		float num = SliderTimeOfDay.value;
		if (astronomy.SnapToTimeIntervals && !InputManager.Alt)
		{
			float num2 = 24f / (astronomy.TimeInterval / 60f);
			num = Mathf.Round(num * num2) / num2;
			SliderTimeOfDay.SetValueWithoutNotify(num);
		}
		UpdateStarOrbit.DebugTimeOfDayInMinutes = num * 1440f;
	}
}
