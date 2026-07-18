using System.Runtime.CompilerServices;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
	public int CurrentTransaction;

	public static bool LogMoneyChanges;

	public static MoneyManager Instance { get; private set; }

	public int Money => HouseholdManager.Instance.CurrentHousehold.Data.Money;

	private void Awake()
	{
		Instance = this;
	}

	public void FinishTransaction()
	{
		if (CurrentTransaction != 0)
		{
			ChangeMoney(CurrentTransaction, 0, "FinishTransaction", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MoneyManager.cs", 24);
			CurrentTransaction = 0;
		}
	}

	public bool CanPurchase(int cost)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		return HouseholdManager.Instance.CurrentHousehold.Data.Money >= cost;
	}

	private void LoseMoney(int amount, int playerIndex = 0, bool showUI = true)
	{
		if (amount != 0)
		{
			amount = math.abs(amount);
			HouseholdManager.Instance.CurrentHousehold.Data.Money -= amount;
			HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
			Settings.Get<Audio>().General.AudioMoneySpend.Play();
			if (Settings.Get<FloatingText>().ShowMoneyChangeText && showUI)
			{
				UIGameBar uIGameBar = UI.Get<UIGameBar>(playerIndex);
				UI.Get<UIFloatingText>(playerIndex).ShowAtScreenPosition(screenPosition: PlayerManager.Instance.HybridPlayer1.HybridCamera.UICamera.WorldToScreenPoint(uIGameBar.LabelMoney.rectTransform.position), profileID: Settings.Get<FloatingText>().ProfileLoseMoney, text: FormatService.GetMoney(-amount));
			}
		}
	}

	private void GainMoney(int amount, int playerIndex = 0, bool showUI = true)
	{
		if (amount != 0 && HouseholdManager.Instance.HasCurrentHousehold)
		{
			amount = math.abs(amount);
			HouseholdManager.Instance.CurrentHousehold.Data.Money += amount;
			HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
			Settings.Get<Audio>().General.AudioMoneyObtain.Play();
			if (Settings.Get<FloatingText>().ShowMoneyChangeText && showUI)
			{
				UIGameBar uIGameBar = UI.Get<UIGameBar>(playerIndex);
				UI.Get<UIFloatingText>(playerIndex).ShowAtScreenPosition(screenPosition: PlayerManager.Instance.HybridPlayer1.HybridCamera.UICamera.WorldToScreenPoint(uIGameBar.LabelMoney.rectTransform.position), profileID: Settings.Get<FloatingText>().ProfileGainMoney, text: FormatService.GetMoney(amount, includePlusSign: true));
			}
		}
	}

	public void ChangeMoney(int amount, int playerIndex = 0, [CallerMemberName] string callerMethodName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0, bool showUI = true)
	{
		if (LogMoneyChanges)
		{
			Debug.Log($"{callerMethodName} increased {amount}$ at {sourceFilePath} : {sourceLineNumber}");
		}
		if (amount >= 0)
		{
			GainMoney(amount, playerIndex, showUI);
		}
		else
		{
			LoseMoney(amount, playerIndex, showUI);
		}
	}

	public static int GetLotTerrainCost(float surfaceArea)
	{
		Prices prices = Settings.Get<Prices>();
		return FormatService.RoundNumberToSignificantDigits(surfaceArea * prices.LotTerrainCostPerSquareMeter, 3);
	}

	public static int GetWallSectionCost(SegmentWallSectionObject wallSection)
	{
		Prices prices = Settings.Get<Prices>();
		float length = wallSection.Wall.GetLength();
		float num = 0f;
		num = ((!wallSection.IsFence) ? (prices.WallCostPerSquareMeter * (float)(wallSection.EndHeight - wallSection.StartHeight) * length) : ((float)GetFenceCost(wallSection.FenceGUID, length)));
		return FormatService.RoundNumberToSignificantDigits(num, 3);
	}

	public static int GetFenceCost(ulong fenceGUID, float length)
	{
		return FormatService.RoundNumberToSignificantDigits((float)Settings.Get<Fences>().GetFenceByGUID(fenceGUID).CostPerMeter * length, 3);
	}

	public static int GetWallCostFromWall(SegmentWallObject wall)
	{
		int num = 0;
		foreach (SegmentWallSectionObject wallSection in wall.WallSections)
		{
			if (wallSection != null && wallSection.gameObject != null && wallSection.gameObject.activeInHierarchy && !wallSection.DisabledButVisible)
			{
				num += GetWallSectionCost(wallSection);
			}
		}
		return FormatService.RoundNumberToSignificantDigits(num, 3);
	}

	public static int GetWallCost(int height, float length)
	{
		return FormatService.RoundNumberToSignificantDigits(Settings.Get<Prices>().WallCostPerSquareMeter * (float)height * length, 3);
	}

	public static int GetPlatformCost(float surfaceArea)
	{
		Prices prices = Settings.Get<Prices>();
		return FormatService.RoundNumberToSignificantDigits(surfaceArea * prices.PlatformCostPerSquareMeter, 3);
	}
}
