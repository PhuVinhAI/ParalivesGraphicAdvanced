using System;
using UnityEngine;

public class UIFlyingRewards : UIWindow
{
	[Header("References")]
	public UIList UIList;

	private void Update()
	{
		base.IsVisible = UIList.CurrentItems.Count > 0;
	}

	public void Spawn(Vector3 spawnPosition, Vector3 destinationPosition, int numberOfItemsToSpawn, Action callback, float minProjectionAngle = 0f, float maxProjectionAngle = 360f, float projectionAngleOffset = 0f, float minRandomIconAngle = 0f, float maxRandomIconAngle = 0f)
	{
		for (int i = 0; i < numberOfItemsToSpawn; i++)
		{
			UIList.CreateItem<UIFlyingRewardItem>().Init(this, spawnPosition, destinationPosition, callback, minProjectionAngle, maxProjectionAngle, projectionAngleOffset, minRandomIconAngle, maxRandomIconAngle);
		}
	}

	public void SpawnWantReward(Vector3 spawnPosition)
	{
		UICharacterSubMenuBar uICharacterSubMenuBar = UI.Get<UICharacterSubMenuBar>(0);
		Vector3 position = uICharacterSubMenuBar.ButtonProfile.transform.position;
		uICharacterSubMenuBar.PersonalityLevelWidget.gameObject.SetActive(value: true);
		uICharacterSubMenuBar.PersonalityLevelWidget.StartAnimation();
		Spawn(spawnPosition, position, 5, OnWantRewardFinishedAnimating, 0f, 220f, 250f, -25f, 25f);
	}

	private void OnWantRewardFinishedAnimating()
	{
		UICharacterSubMenuBar uICharacterSubMenuBar = UI.Get<UICharacterSubMenuBar>(0);
		uICharacterSubMenuBar.PersonalityLevelWidget.AnimationTick(5f);
		uICharacterSubMenuBar.AnimationWantRewardReachedProfileTab.Play();
	}
}
