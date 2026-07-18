using System;
using System.Globalization;
using System.Text;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class FormatService
{
	public static int RoundNumberToSignificantDigits(float money, int trimRound = 0)
	{
		int num = 0;
		if (trimRound > 0)
		{
			int digitCount = GetDigitCount(money);
			if (trimRound >= digitCount)
			{
				return (int)math.round(money);
			}
			int num2 = (int)math.pow(10f, digitCount - trimRound);
			return (int)(money / (float)num2) * num2;
		}
		return (int)math.round(money);
	}

	public static int GetDigitCount(float m)
	{
		int num = 1;
		if (m >= 100000000f)
		{
			num += 8;
			m /= 100000000f;
		}
		if (m >= 10000f)
		{
			num += 4;
			m /= 10000f;
		}
		if (m >= 100f)
		{
			num += 2;
			m /= 100f;
		}
		if (m >= 10f)
		{
			num++;
		}
		return num;
	}

	public static string GetMoney(int money, bool includePlusSign = false, bool colorMoney = false)
	{
		string text = "";
		if (includePlusSign && money > 0)
		{
			text = "+";
		}
		else if (money < 0)
		{
			text = "-";
		}
		string text2 = "0";
		if (money != 0)
		{
			text2 = Mathf.Abs(money).ToString("N0", CultureInfo.CreateSpecificCulture(TranslationManager.GetCurrentLocale()));
		}
		Color color = Color.white;
		if (colorMoney && money != 0)
		{
			Bills bills = Settings.Get<Bills>();
			color = ((money > 0) ? bills.MoneyColorPositive : bills.MoneyColorNegative);
		}
		string text3 = ColorUtility.ToHtmlStringRGBA(color);
		text2 = text + TranslationManager.Get("UITooltipBuildModeCatalogItem_Price", text2);
		if (money == 0 || !colorMoney)
		{
			return text2;
		}
		if (money > 0)
		{
			return "<color=#" + text3 + ">" + text2 + "</color>";
		}
		return "<color=#" + text3 + ">" + text2 + "</color>";
	}

	public static string GetMoney(float money, bool includePlusSign = false)
	{
		string text = "";
		if (includePlusSign && money > 0f)
		{
			text = "+";
		}
		string text2 = "0";
		if (money != 0f)
		{
			string text3 = ((money % 1f == 0f) ? "N0" : "N2");
			text2 = money.ToString(text3, CultureInfo.CreateSpecificCulture(TranslationManager.GetCurrentLocale()));
		}
		return text + "<sprite name=\"Money\" tint=1>" + text2;
	}

	public static string GetTimeOfDay(double minutes, bool hour24Mode)
	{
		int num = (int)minutes % 60;
		int num2 = (int)(minutes / 60.0) % 24;
		if (hour24Mode)
		{
			return num2.ToString("0") + ":" + num.ToString("00");
		}
		string text = "<size=65%>" + ((num2 < 12) ? " am" : " pm") + "</size>";
		if (num2 > 12)
		{
			num2 -= 12;
		}
		if (num2 == 0)
		{
			num2 = 12;
		}
		return num2.ToString("0") + ":" + num.ToString("00") + text;
	}

	public static string GetTime(float seconds, bool showHoursIfZero = true)
	{
		int num = Mathf.FloorToInt(seconds / 3600f);
		int num2 = Mathf.FloorToInt(seconds / 60f) - num * 60;
		if (num > 0 || showHoursIfZero)
		{
			return num.ToString("0") + "h" + num2.ToString("00") + "m";
		}
		return num2 + "m";
	}

	public static string GetElapsedTime(float elapsedSeconds, FormatTimeUnit minimumTimeUnit = FormatTimeUnit.Minutes)
	{
		if (math.floor(elapsedSeconds) < 1f && minimumTimeUnit <= FormatTimeUnit.Milliseconds)
		{
			return TranslationManager.Get("ElapsedTime_Milliseconds", math.ceil(elapsedSeconds * 1000f).ToString() ?? "");
		}
		if (math.floor(elapsedSeconds) <= 1f && minimumTimeUnit <= FormatTimeUnit.Seconds)
		{
			return TranslationManager.Get("ElapsedTime_Second");
		}
		if (math.ceil(elapsedSeconds) < 60f && minimumTimeUnit <= FormatTimeUnit.Seconds)
		{
			return TranslationManager.Get("ElapsedTime_Seconds", math.floor(elapsedSeconds).ToString() ?? "");
		}
		if (elapsedSeconds < 120f && minimumTimeUnit <= FormatTimeUnit.Minutes)
		{
			return TranslationManager.Get("ElapsedTime_Minute");
		}
		if (elapsedSeconds <= 3600f && minimumTimeUnit <= FormatTimeUnit.Minutes)
		{
			return TranslationManager.Get("ElapsedTime_Minutes", math.floor(elapsedSeconds / 60f).ToString() ?? "");
		}
		if (elapsedSeconds < 7200f && minimumTimeUnit <= FormatTimeUnit.Hours)
		{
			return TranslationManager.Get("ElapsedTime_Hour");
		}
		if (elapsedSeconds <= 86400f && minimumTimeUnit <= FormatTimeUnit.Hours)
		{
			return TranslationManager.Get("ElapsedTime_Hours", math.floor(elapsedSeconds / 3600f).ToString() ?? "");
		}
		if (elapsedSeconds < 172800f && minimumTimeUnit <= FormatTimeUnit.Days)
		{
			return TranslationManager.Get("ElapsedTime_Day");
		}
		if (elapsedSeconds <= 31536000f && minimumTimeUnit <= FormatTimeUnit.Days)
		{
			return TranslationManager.Get("ElapsedTime_Days", math.floor(elapsedSeconds / 86400f).ToString() ?? "");
		}
		if (elapsedSeconds < 63072000f && minimumTimeUnit <= FormatTimeUnit.Years)
		{
			return TranslationManager.Get("ElapsedTime_Year");
		}
		return TranslationManager.Get("ElapsedTime_Years", math.floor(elapsedSeconds / 31536000f).ToString() ?? "");
	}

	public static string GetElapsedTimeFromMinutes(float elapsedMinutes, FormatTimeUnit formatTimeUnit = FormatTimeUnit.Minutes)
	{
		return GetElapsedTime(elapsedMinutes * 60f, formatTimeUnit);
	}

	public static string GetFileSize(float sizeInBytes)
	{
		string text = "0.00";
		if (sizeInBytes > 1.0737418E+09f)
		{
			return (sizeInBytes / 1.0737418E+09f).ToString(text) + "GB";
		}
		if (sizeInBytes > 1048576f)
		{
			return (sizeInBytes / 1048576f).ToString(text) + "MB";
		}
		if (sizeInBytes > 1024f)
		{
			return (sizeInBytes / 1024f).ToString(text) + "KB";
		}
		return sizeInBytes.ToString(text) + "B";
	}

	public static string GetAngle(int angle)
	{
		return angle + "°";
	}

	public static string AddSpacesBetweenUpperCamelCaseWords(string originalString, bool onlyCapitalizeFirstLetter = false)
	{
		StringBuilder stringBuilder = new StringBuilder(originalString.Length + 10);
		bool flag = true;
		foreach (char c in originalString)
		{
			bool num = char.IsUpper(c);
			if (num && !flag)
			{
				stringBuilder.Append(' ');
			}
			if (num && stringBuilder.Length > 0 && onlyCapitalizeFirstLetter)
			{
				stringBuilder.Append(char.ToLower(c));
			}
			else
			{
				stringBuilder.Append(c);
			}
			flag = num;
		}
		return stringBuilder.ToString();
	}

	public static string GetGameVersionForDebugReports(bool showVersionDisplayName, bool showVersionHash, bool displayNumberOfCommitsToPull)
	{
		GameVersion gameVersion = Settings.Get<GameVersion>();
		int gameVersion2 = AssetManager.GameVersion;
		if (gameVersion2 <= 0 || gameVersion == null)
		{
			return "Unknown version";
		}
		string text = "";
		if (Application.isEditor && displayNumberOfCommitsToPull && gameVersion.DisplayNumberOfCommitsToPull && GitService.NumberOfCommitsBehind > 0)
		{
			text += $"<color=\"red\"> {GitService.NumberOfCommitsBehind} commits to pull</color>{Environment.NewLine}";
		}
		text += AssetManager.GetGameVersionNameAndNumericalPrefix();
		text += gameVersion2;
		if (showVersionHash)
		{
			text = text + " (" + AssetManager.GameVersionHash + ")";
		}
		return text;
	}

	public static string MakeStringLineBreaksFileWritingFriendly(string text)
	{
		if (text == null || text.Length == 0)
		{
			return text;
		}
		text = text.Replace("\n", "\\n");
		text = text.Replace("\v", "\\n");
		text = text.Replace(Environment.NewLine, "\\n");
		return text;
	}

	public static string GetDate(float totalMinutes, bool includeDayAndMonth, bool includeYear)
	{
		string text = TranslationManager.Get($"DayOfWeek_{ParaTime.GetDayOfTheWeekIndex(totalMinutes)}");
		if (includeDayAndMonth)
		{
			Timing timing = Settings.Get<Timing>();
			string text2 = TranslationManager.Get("Month_" + timing.Months[ParaTime.GetMonthIndexInCurrentYear((int)totalMinutes)].DisplayName);
			if (includeYear)
			{
				return TranslationManager.Get("FormatServices_MonthAndDayAndYear", text, text2, ParaTime.GetDayOfMonth((int)totalMinutes).ToString(), ParaTime.GetYear(totalMinutes).ToString());
			}
			return TranslationManager.Get("FormatServices_MonthAndDay", text, text2, ParaTime.GetDayOfMonth((int)totalMinutes).ToString());
		}
		return text;
	}

	public static string GetIssueNumber(int number)
	{
		return "#" + number.ToString("D3");
	}

	public static string ArtworkProperNounLocaleFormatting(string name)
	{
		Language currentLanguage = TranslationManager.GetCurrentLanguage();
		if (currentLanguage == null)
		{
			return name;
		}
		if (currentLanguage.NeedsToFormatArtworkNames)
		{
			return "《" + name + "》";
		}
		return name;
	}
}
