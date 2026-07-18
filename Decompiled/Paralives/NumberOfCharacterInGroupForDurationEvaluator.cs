using UnityEngine;

public class NumberOfCharacterInGroupForDurationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(SocialGroupManager.Instance.GetCurrentSocialGroup(CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID)));
		}
		if (socialGroupByGUID == null || (float)socialGroupByGUID.CharactersInGroup.Count != requirement.Value)
		{
			data.TimeSince = ParaTime.TotalMinutes;
			return false;
		}
		float value = ParaTime.TotalMinutes - data.TimeSince;
		Debug.Log(value.ToString());
		return ComparaisonService.Compare(requirement.Rule, value, requirement.MinutesValue);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Being in a group of {requirement.Value} for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.MinutesValue)}";
	}
}
