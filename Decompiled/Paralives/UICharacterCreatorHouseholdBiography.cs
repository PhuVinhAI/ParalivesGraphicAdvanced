using TMPro;

public class UICharacterCreatorHouseholdBiography : UIContainer
{
	public TMP_InputField BiographyInputField;

	private void Update()
	{
		_ = base.IsVisible;
	}

	public void SetBiographyToInputText()
	{
		string biography = HouseholdManager.Instance.CurrentHousehold.Data.Biography;
		if (biography != null && biography.StartsWith("HouseholdBio_"))
		{
			BiographyInputField.text = TranslationManager.Get(biography);
		}
		else
		{
			BiographyInputField.text = biography;
		}
	}

	public void OnValidateBiography()
	{
		HouseholdManager.Instance.CurrentHousehold.Data.Biography = BiographyInputField.text;
		HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
		Hide();
	}
}
