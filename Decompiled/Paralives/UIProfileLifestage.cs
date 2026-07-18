using Setting;
using UnityEngine.UI;

public class UIProfileLifestage : UIListItemBase
{
	public Image Image;

	public TranslatedText Text;

	public void Refresh(AssetCharacter assetCharacter)
	{
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter);
		Image.sprite = AssetManager.Instance.GetSprite(currentLifeStageOfCharacter.Icon);
		Text.Key = currentLifeStageOfCharacter.DisplayName;
	}
}
