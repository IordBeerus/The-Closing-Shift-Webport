using UnityEngine;

public class HS_AchievementHandler : MonoBehaviour
{
	private int BatteryGetNum;

	private int BlindDodomekiNum;

	private bool BandageUsed;

	public static HS_AchievementHandler Instance;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		BatteryGetNum = ES3.Load("BatteryGetNum", 0);
		BlindDodomekiNum = ES3.Load("BlindDodomekiNum", 0);
		BandageUsed = ES3.Load("BandageUsed", defaultValue: false);
	}

	public void DefeatHanako()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_0");
	}

	public void TakeDownAllCocoons()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_1");
	}

	public void Get10Batteries()
	{
		BatteryGetNum++;
		ES3.Save("BatteryGetNum", BatteryGetNum);
		if (BatteryGetNum >= 10)
		{
			AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_2");
		}
	}

	public void BlindDodomeki10X()
	{
		BlindDodomekiNum++;
		ES3.Save("BlindDodomekiNum", BlindDodomekiNum);
		if (BatteryGetNum >= 10)
		{
			AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_3");
		}
	}

	public void Ending1()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_4");
	}

	public void Ending2()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_5");
	}

	public void Ending3()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_6");
	}

	public void DefeatJorogumo()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_7");
	}

	public void DefeatKubinashi()
	{
		AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_8");
	}

	public void CompleteWithoutBandage()
	{
		if (!BandageUsed)
		{
			AchievementManager.Instance.UnlockSteamAchievement("NEW_ACHIEVEMENT_1_9");
		}
	}

	public void UseBandage()
	{
		BandageUsed = true;
		ES3.Save("BandageUsed", BandageUsed);
	}
}
