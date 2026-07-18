using UnityEngine;

public class UpdateTrainCharacterCreatorWall : ParaSystemBase
{
	private bool _playerInCharacterCreator;

	private GameObject SecondWagonTrainWall;

	private GameObject SecondWagonEndRail;

	private int _trainWallInstanceID = 1345;

	private int _trainRailInstanceID = 5501;

	public override void Update()
	{
		if (!PlayerManager.Instance.Players[0].IsInIntro)
		{
			return;
		}
		if (SecondWagonTrainWall == null)
		{
			SecondWagonTrainWall = ItemManager.Instance.GetItemByInstanceID(_trainWallInstanceID).gameObject;
		}
		if (SecondWagonEndRail == null)
		{
			SecondWagonEndRail = ItemManager.Instance.GetItemByInstanceID(_trainRailInstanceID).gameObject;
		}
		if (SecondWagonTrainWall != null && SecondWagonEndRail != null)
		{
			bool flag = PlayerManager.Instance.Players[0].State == GameStates.CharacterCreator;
			if (flag != _playerInCharacterCreator)
			{
				_playerInCharacterCreator = flag;
				SecondWagonTrainWall.SetActive(!_playerInCharacterCreator);
				SecondWagonEndRail.SetActive(!_playerInCharacterCreator);
			}
		}
	}
}
